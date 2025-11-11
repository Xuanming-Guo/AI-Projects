using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using Handwriting_recognition;
using MathNet.Numerics.LinearAlgebra;
using MathNet.Numerics.LinearAlgebra.Double;

namespace Handwriting_Recognition_AI {
    public class NeuralNetwork {
        public Layer[] layers;

        // initialise all the layers
        // the neural network follows the conventional neural network, with input, hidden and output layers of neurones
        public NeuralNetwork(params int[] layerSizes) {
            layers = new Layer[layerSizes.Length - 1];
            for (int i = 0; i < layers.Length; i++) {
                layers[i] = new Layer(layerSizes[i], layerSizes[i + 1]);
            }
        }

        // passes through softmax function to calculate probibility
        public double[] CalculateOutputs(double[] inputs) {
            double[] activation = inputs;
            for (int i = 0; i < layers.Length - 1; i++) {
                activation = layers[i].CalculateOutputs(activation);
            }
            return layers[layers.Length - 1].CalculateOutputsSoftmax(activation);
        }

        // calculates loss value for one data point
        public double Cost(DataPoint dataPoint) {
            double[] outputs = CalculateOutputs(dataPoint.inputs);
            double cost = 0;
            for (int i = 0; i < outputs.Length; i++) {
                cost += dataPoint.expectedOutputs[i] * Math.Log(outputs[i] + 1e-9);
            }
            return -cost;
        }

        // main training loop with epochs and mini batches
        public void Train(List<DataPoint> trainingData, int epochs, int miniBatchSize, double learningRate, string path) {
            Random rnd = new Random();
            for (int epoch = 0; epoch < epochs; epoch++) {
                trainingData = trainingData.OrderBy(x => rnd.Next()).ToList();

                for (int k = 0; k < trainingData.Count; k += miniBatchSize) {
                    var miniBatch = trainingData.Skip(k).Take(miniBatchSize).ToList();
                    UpdateMiniBatch(miniBatch, learningRate);
                }
                double avgCost = trainingData.Average(dp => Cost(dp));
                Save(path); // save after each epoch
            }
        }

        // updates weights and biases using gradient descent
        private void UpdateMiniBatch(List<DataPoint> miniBatch, double learningRate) {
            var nabla_b = new List<Vector<double>>();
            var nabla_w = new List<Matrix<double>>();
            for (int l = 0; l < layers.Length; l++) {
                nabla_b.Add(DenseVector.Create(layers[l].numNeuronesOut, 0));
                nabla_w.Add(DenseMatrix.Create(layers[l].numNeuronesIn, layers[l].numNeuronesOut, 0));
            }

            foreach (var dataPoint in miniBatch) {
                var (delta_nabla_b, delta_nabla_w) = Backpropagate(dataPoint.inputs, dataPoint.expectedOutputs);
                for (int l = 0; l < layers.Length; l++) {
                    nabla_b[l] += delta_nabla_b[l];
                    nabla_w[l] += delta_nabla_w[l];
                }
            }

            int batchSize = miniBatch.Count;
            for (int l = 0; l < layers.Length; l++) {
                layers[l].biases -= (learningRate / batchSize) * nabla_b[l];
                layers[l].weights -= (learningRate / batchSize) * nabla_w[l];
            }
        }

        // does backpropagation to calculate gradients
        private (List<Vector<double>>, List<Matrix<double>>) Backpropagate(double[] input, double[] expected) {
            var nabla_b = new List<Vector<double>>();
            var nabla_w = new List<Matrix<double>>();
            for (int l = 0; l < layers.Length; l++) {
                nabla_b.Add(DenseVector.Create(layers[l].numNeuronesOut, 0));
                nabla_w.Add(DenseMatrix.Create(layers[l].numNeuronesIn, layers[l].numNeuronesOut, 0));
            }

            // forward pass
            Vector<double> a = DenseVector.OfArray(input);
            var activations = new List<Vector<double>> { a };
            var zs = new List<Vector<double>>();
            for (int l = 0; l < layers.Length; l++) {
                var z = layers[l].weights.TransposeThisAndMultiply(a) + layers[l].biases;
                zs.Add(z);
                if (l == layers.Length - 1)
                    a = Softmax(z);
                else
                    a = z.Map(ReLU);
                activations.Add(a);
            }

            // backward pass
            int L = layers.Length;
            Vector<double> delta = activations.Last() - DenseVector.OfArray(expected);
            nabla_b[L - 1] = delta;
            nabla_w[L - 1] = activations[L - 1].ToColumnMatrix() * delta.ToRowMatrix();

            for (int l = L - 2; l >= 0; l--) {
                delta = (layers[l + 1].weights * delta).PointwiseMultiply(zs[l].Map(ReLUDerivative));
                nabla_b[l] = delta;
                nabla_w[l] = activations[l].ToColumnMatrix() * delta.ToRowMatrix();
            }
            return (nabla_b, nabla_w);
        }

        // activation functions
        public static double Sigmoid(double z) => 1.0 / (1.0 + Math.Exp(-z));
        public static double SigmoidDerivative(double z) => Sigmoid(z) * (1 - Sigmoid(z));

        public static double ReLU(double z) => Math.Max(0, z);
        public static double ReLUDerivative(double z) => z > 0 ? 1 : 0;

        public static Vector<double> Softmax(Vector<double> z) {
            double max = z.Maximum();
            var exp = z.Map(x => Math.Exp(x - max));
            double sum = exp.Sum();
            return exp / sum;
        }

        // saves the network biases + weights to file
        public void Save(string filePath) {
            using (StreamWriter sw = new StreamWriter(filePath)) {
                sw.WriteLine(layers.Length);
                foreach (var layer in layers) {
                    sw.WriteLine($"{layer.numNeuronesIn} {layer.numNeuronesOut}");
                    for (int i = 0; i < layer.numNeuronesIn; i++) {
                        for (int j = 0; j < layer.numNeuronesOut; j++) {
                            sw.Write(layer.weights[i, j] + " ");
                        }
                        sw.WriteLine();
                    }
                    for (int j = 0; j < layer.numNeuronesOut; j++) {
                        sw.Write(layer.biases[j] + " ");
                    }
                    sw.WriteLine();
                }
            }
        }

        // load network biases + weights from file
        public void Load(string filePath) {
            using (StreamReader sr = new StreamReader(filePath)) {
                int numLayers = int.Parse(sr.ReadLine());
                layers = new Layer[numLayers];
                for (int l = 0; l < numLayers; l++) {
                    string[] dims = sr.ReadLine().Split();
                    int inSize = int.Parse(dims[0]);
                    int outSize = int.Parse(dims[1]);
                    layers[l] = new Layer(inSize, outSize);
                    for (int i = 0; i < inSize; i++) {
                        string[] weightLine = sr.ReadLine().Split();
                        for (int j = 0; j < outSize; j++) {
                            layers[l].weights[i, j] = double.Parse(weightLine[j]);
                        }
                    }
                    string[] biasLine = sr.ReadLine().Split();
                    for (int j = 0; j < outSize; j++) {
                        layers[l].biases[j] = double.Parse(biasLine[j]);
                    }
                }
            }
        }

        // loads dataset from csv file
        public static List<DataPoint> LoadDataSet(string filePath) {
            List<DataPoint> dataPoints = new List<DataPoint>();
            foreach (string line in File.ReadLines(filePath)) {
                string[] parts = line.Split(',');
                int label = int.Parse(parts[0]);
                double[] inputs = parts.Skip(1).Select(p => double.Parse(p) / 255.0).ToArray();
                double[] expected = new double[10];
                expected[label] = 1.0;
                dataPoints.Add(new DataPoint(inputs, expected));
            }
            return dataPoints;
        }

        // load images from folers and convert to training data
        public static List<DataPoint> LoadDataSetFromFolders(string rootFolder) {
            List<DataPoint> dataPoints = new List<DataPoint>();

            for (int digit = 0; digit < 10; digit++) {
                string digitFolder = Path.Combine(rootFolder, digit.ToString());
                if (!Directory.Exists(digitFolder))
                    continue;

                string subFolder = Path.Combine(digitFolder, digit.ToString());
                if (!Directory.Exists(subFolder))
                    continue;

                string[] files = Directory.GetFiles(subFolder, "*.png");
                foreach (string file in files) {
                    using (Bitmap bmp = new Bitmap(file)) {
                        Bitmap scaled = new Bitmap(28, 28);
                        using (Graphics g = Graphics.FromImage(scaled)) {
                            g.Clear(Color.White);
                            g.CompositingMode = System.Drawing.Drawing2D.CompositingMode.SourceOver;
                            g.InterpolationMode = System.Drawing.Drawing2D.InterpolationMode.NearestNeighbor;
                            g.DrawImage(bmp, new Rectangle(0, 0, 28, 28));
                        }

                        double[] inputs = new double[28 * 28];
                        for (int y = 0; y < 28; y++) {
                            for (int x = 0; x < 28; x++) {
                                Color pixel = scaled.GetPixel(x, y);
                                double grayscale = (pixel.R * 0.3 + pixel.G * 0.59 + pixel.B * 0.11) / 255.0;
                                inputs[y * 28 + x] = 1.0 - grayscale;
                            }
                        }

                        double[] expected = new double[10];
                        expected[digit] = 1.0;
                        dataPoints.Add(new DataPoint(inputs, expected));

                        scaled.Dispose();
                    }
                }
            }
            return dataPoints;
        }

        // save dataset as csv
        public static void SaveDataSetToCSV(List<DataPoint> dataPoints, string filePath) {
            using (StreamWriter sw = new StreamWriter(filePath)) {
                foreach (var dp in dataPoints) {
                    int label = Array.IndexOf(dp.expectedOutputs, 1.0);
                    string pixelValues = string.Join(",", dp.inputs.Select(x => (x * 255).ToString("F0")));
                    sw.WriteLine($"{label},{pixelValues}");
                }
            }
        }

        // save dataset to txt
        public static void SaveDataSetToTxt(List<DataPoint> dataPoints, string filePath) {
            using (StreamWriter sw = new StreamWriter(filePath)) {
                foreach (var dp in dataPoints) {
                    int label = Array.IndexOf(dp.expectedOutputs, 1.0);
                    string pixelValues = string.Join(",", dp.inputs.Select(x => (x * 255).ToString("F0")));
                    sw.WriteLine($"{label},{pixelValues}");
                }
            }
        }

        // load dataset from txt
        public static List<DataPoint> LoadDataSetFromTxt(string filePath) {
            List<DataPoint> dataPoints = new List<DataPoint>();
            foreach (string line in File.ReadLines(filePath)) {
                string[] parts = line.Split(',');
                int label = int.Parse(parts[0]);
                double[] inputs = parts.Skip(1).Select(p => double.Parse(p) / 255.0).ToArray();
                double[] expected = new double[10];
                expected[label] = 1.0;
                dataPoints.Add(new DataPoint(inputs, expected));
            }
            return dataPoints;
        }



    }
}
