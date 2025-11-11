using System;
using System.Linq;
using MathNet.Numerics.LinearAlgebra;
using MathNet.Numerics.LinearAlgebra.Double;


namespace Handwriting_Recognition_AI {
    public class Layer {
        public int numNeuronesIn;
        public int numNeuronesOut;
        public Matrix<double> weights;
        public Vector<double> biases;

        public Layer(int numNeuronesIn, int numNeuronesOut) {
            this.numNeuronesIn = numNeuronesIn;
            this.numNeuronesOut = numNeuronesOut;
            var rnd = new Random();
            double heScale = Math.Sqrt(2.0 / numNeuronesIn);
            weights = DenseMatrix.Create(numNeuronesIn, numNeuronesOut, (i, j) => (rnd.NextDouble() * 2 - 1) * heScale);
            biases = DenseVector.Create(numNeuronesOut, 0.0);
        }
        public double[] CalculateOutputs(double[] inputs) {
            var inputVec = DenseVector.OfArray(inputs);
            var z = weights.TransposeThisAndMultiply(inputVec) + biases;
            var activated = z.Map(NeuralNetwork.ReLU);
            return activated.ToArray();
        }

        public double[] CalculateOutputsSoftmax(double[] inputs) {
            var inputVec = DenseVector.OfArray(inputs);
            var z = weights.TransposeThisAndMultiply(inputVec) + biases;
            var activated = NeuralNetwork.Softmax(z);
            return activated.ToArray();
        }
    }
}
