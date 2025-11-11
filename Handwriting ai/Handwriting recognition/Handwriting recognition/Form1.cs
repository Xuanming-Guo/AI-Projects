using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using System.Threading.Tasks;
using Handwriting_recognition;

namespace Handwriting_Recognition_AI {
    public partial class Form1 : Form {
        private bool isDrawing = false;
        private Point lastPoint = Point.Empty;
        private Bitmap drawingBitmap;
        private Graphics g;
        private NeuralNetwork nn;

        // local path
        public string networkFilePath = "network.txt";

        private const int targetWidth = 28;
        private const int targetHeight = 28;

        // initialise all graphics
        public Form1() {
            InitializeComponent();
            this.DoubleBuffered = true;

            drawingBitmap = new Bitmap(DrawingPad.Width, DrawingPad.Height);
            DrawingPad.Image = drawingBitmap;
            g = Graphics.FromImage(drawingBitmap);
            g.Clear(Color.White);
            g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;

            DrawingPad.MouseDown += DrawingPadMouseDown;
            DrawingPad.MouseMove += DrawingPadMouseMove;
            DrawingPad.MouseUp += DrawingPadMouseUp;

            int inputSize = targetWidth * targetHeight;
            nn = new NeuralNetwork(inputSize, 90, 10);

            btnSaveNetwork.Click += BtnSaveNetwork_Click;
            btnLoadNetwork.Click += BtnLoadNetwork_Click;
            btnLoadData.Click += BtnLoadData_Click;
            btnFeedback.Click += BtnFeedback_Click;

            ProcessDrawingAndDisplayPredictions();
        }

        #region Drawing Pad Event Handlers

        private void DrawingPadMouseDown(object sender, MouseEventArgs e) {
            if (e.Button == MouseButtons.Left) {
                isDrawing = true;
                lastPoint = e.Location;
            }
        }

        private void DrawingPadMouseMove(object sender, MouseEventArgs e) {
            if (isDrawing && lastPoint != Point.Empty) {
                float thickness = Math.Max(DrawingPad.Width, DrawingPad.Height) / 20f;
                using (Pen pen = new Pen(Color.Black, thickness)) {
                    pen.StartCap = System.Drawing.Drawing2D.LineCap.Round;
                    pen.EndCap = System.Drawing.Drawing2D.LineCap.Round;
                    g.DrawLine(pen, lastPoint, e.Location);
                }
                lastPoint = e.Location;
                DrawingPad.Invalidate();

                ProcessDrawingAndDisplayPredictions();
            }
        }

        private void DrawingPadMouseUp(object sender, MouseEventArgs e) {
            if (e.Button == MouseButtons.Left) {
                isDrawing = false;
                lastPoint = Point.Empty;
                ProcessDrawingAndDisplayPredictions();
            }
        }

        #endregion

        #region Image Processing Methods

        private Bitmap GetScaledBitmap(Bitmap original, int width, int height) {
            Bitmap scaled = new Bitmap(width, height);

            using (Graphics gScaled = Graphics.FromImage(scaled)) {
                gScaled.Clear(Color.White);
                gScaled.CompositingMode = System.Drawing.Drawing2D.CompositingMode.SourceOver;
                gScaled.InterpolationMode = System.Drawing.Drawing2D.InterpolationMode.NearestNeighbor;
                gScaled.DrawImage(original, new Rectangle(0, 0, width, height));
            }

            return scaled;
        }


        private double[,] GetNormalisedPixelData() {
            Bitmap scaledBitmap = GetScaledBitmap(drawingBitmap, targetWidth, targetHeight);
            double[,] pixelData = new double[targetWidth, targetHeight];

            for (int x = 0; x < targetWidth; x++) {
                for (int y = 0; y < targetHeight; y++) {
                    Color pixel = scaledBitmap.GetPixel(x, y);

                    double grayscale = (pixel.R * 0.3 + pixel.G * 0.59 + pixel.B * 0.11) / 255.0;

                    pixelData[x, y] = 1.0 - grayscale;
                }
            }

            return pixelData;
        }

        private double[] FlattenPixelData(double[,] pixelData) {
            double[] flat = new double[targetWidth * targetHeight];
            for (int y = 0; y < targetHeight; y++) {
                for (int x = 0; x < targetWidth; x++) {
                    flat[y * targetWidth + x] = pixelData[x, y];
                }
            }
            return flat;
        }

        #endregion

        #region Neural Network Integration

        private void ProcessDrawingAndDisplayPredictions() {
            double[,] pixelData = GetNormalisedPixelData();
            double[] input = FlattenPixelData(pixelData);
            double[] outputs = nn.CalculateOutputs(input);

            PredictionsBox.Items.Clear();

            var predictions = outputs.Select((value, index) => new { Digit = index, Probability = value })
                                     .OrderByDescending(x => x.Probability);

            foreach (var pred in predictions) {
                PredictionsBox.Items.Add($"{pred.Digit} - {pred.Probability * 100:F2}%");
            }
        }

        #endregion

        #region Button Click Event Handlers

        private void BtnSaveNetwork_Click(object sender, EventArgs e) {
            try {
                nn.Save(networkFilePath);
                MessageBox.Show("Neural network saved successfully");
            } catch (Exception ex) {
                MessageBox.Show("Error saving network: " + ex.Message);
            }
        }

        private void BtnLoadNetwork_Click(object sender, EventArgs e) {
            try {
                nn.Load(networkFilePath);
                MessageBox.Show("Neural network loaded successfully");
                ProcessDrawingAndDisplayPredictions();
            } catch (Exception ex) {
                MessageBox.Show("Error loading network: " + ex.Message);
            }
        }

        private async void BtnLoadData_Click(object sender, EventArgs e) {
            List<DataPoint> trainingData;
            string trainingDataFile = "trainingData.txt";

            if (File.Exists(trainingDataFile)) {
                trainingData = NeuralNetwork.LoadDataSetFromTxt(trainingDataFile);
            } else {
                using (FolderBrowserDialog fbd = new FolderBrowserDialog()) {
                    fbd.Description = "Select the root folder of the training dataset (contains folders 0 to 9)";
                    if (fbd.ShowDialog() == DialogResult.OK) {
                        try {
                            trainingData = await Task.Run(() => NeuralNetwork.LoadDataSetFromFolders(fbd.SelectedPath));
                            NeuralNetwork.SaveDataSetToTxt(trainingData, trainingDataFile);
                        } catch (Exception ex) {
                            MessageBox.Show("Error: " + ex.Message);
                            return;
                        }
                    } else {
                        return;
                    }
                }
            }

            await TrainNetworkAsync(trainingData, totalEpochs: 1000, miniBatchSize: 32, learningRate: 0.05);
            MessageBox.Show("Training complete");
            ProcessDrawingAndDisplayPredictions();
        }






        private void BtnFeedback_Click(object sender, EventArgs e) {
            if (int.TryParse(txtExpectedLabel.Text, out int expectedLabel) &&
                expectedLabel >= 0 && expectedLabel <= 9) {
                double[,] pixelData = GetNormalisedPixelData();
                double[] input = FlattenPixelData(pixelData);

                double[] expected = new double[10];
                expected[expectedLabel] = 1.0;
                DataPoint dp = new DataPoint(input, expected);

                nn.Train(new List<DataPoint> { dp }, epochs: 1, miniBatchSize: 1, learningRate: 0.1, networkFilePath);
                MessageBox.Show("complete");
                ProcessDrawingAndDisplayPredictions();
            } else {
                MessageBox.Show("error");
            }
        }

        #endregion

        // clears the drawing pad
        private void BtnClear_Click(object sender, EventArgs e) {
            g.Clear(Color.White);
            DrawingPad.Invalidate();
            PredictionsBox.Items.Clear();
        }

        // trains the network based on the provided dataset
        private async Task TrainNetworkAsync(List<DataPoint> trainingData, int totalEpochs, int miniBatchSize, double learningRate) {
            chartTraining.Series["Cost"].Points.Clear();
            chartTraining.ChartAreas[0].AxisY.Minimum = 0;
            chartTraining.ChartAreas[0].AxisY.Maximum = 3;

            for (int epoch = 1; epoch <= totalEpochs; epoch++) {
                await Task.Run(() => nn.Train(trainingData, 1, miniBatchSize, learningRate, networkFilePath));

                double avgCost = trainingData.Average(dp => nn.Cost(dp));
                chartTraining.Series["Cost"].Points.AddXY(epoch, avgCost);
                chartTraining.Invalidate();

                File.AppendAllText("training_log_cost.txt", $"Epoch {epoch}: {avgCost:F4}\n");
                await Task.Delay(50);
            }
        }

        private void btnFeedback_Click_1(object sender, EventArgs e) {

        }

        private void PredictionsBox_SelectedIndexChanged(object sender, EventArgs e) {

        }
    }
}
