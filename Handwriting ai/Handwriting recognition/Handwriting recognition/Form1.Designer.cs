namespace Handwriting_Recognition_AI {
    partial class Form1 {

        private System.ComponentModel.IContainer components = null;

        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing) {
            if (disposing && (components != null)) {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent() {
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea1 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend legend1 = new System.Windows.Forms.DataVisualization.Charting.Legend();
            System.Windows.Forms.DataVisualization.Charting.Series series1 = new System.Windows.Forms.DataVisualization.Charting.Series();
            this.DrawingPad = new System.Windows.Forms.PictureBox();
            this.PredictionsBox = new System.Windows.Forms.ListBox();
            this.btnSaveNetwork = new System.Windows.Forms.Button();
            this.btnLoadData = new System.Windows.Forms.Button();
            this.btnLoadNetwork = new System.Windows.Forms.Button();
            this.btnFeedback = new System.Windows.Forms.Button();
            this.txtExpectedLabel = new System.Windows.Forms.Label();
            this.BtnClear = new System.Windows.Forms.Button();
            this.chartTraining = new System.Windows.Forms.DataVisualization.Charting.Chart();
            ((System.ComponentModel.ISupportInitialize)(this.DrawingPad)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.chartTraining)).BeginInit();
            this.SuspendLayout();
            // 
            // DrawingPad
            // 
            this.DrawingPad.Location = new System.Drawing.Point(12, 192);
            this.DrawingPad.Name = "DrawingPad";
            this.DrawingPad.Size = new System.Drawing.Size(425, 425);
            this.DrawingPad.TabIndex = 0;
            this.DrawingPad.TabStop = false;
            // 
            // PredictionsBox
            // 
            this.PredictionsBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 18F);
            this.PredictionsBox.FormattingEnabled = true;
            this.PredictionsBox.ItemHeight = 36;
            this.PredictionsBox.Location = new System.Drawing.Point(959, 159);
            this.PredictionsBox.Name = "PredictionsBox";
            this.PredictionsBox.Size = new System.Drawing.Size(190, 400);
            this.PredictionsBox.TabIndex = 1;
            this.PredictionsBox.SelectedIndexChanged += new System.EventHandler(this.PredictionsBox_SelectedIndexChanged);
            // 
            // btnSaveNetwork
            // 
            this.btnSaveNetwork.Location = new System.Drawing.Point(166, 22);
            this.btnSaveNetwork.Name = "btnSaveNetwork";
            this.btnSaveNetwork.Size = new System.Drawing.Size(135, 51);
            this.btnSaveNetwork.TabIndex = 2;
            this.btnSaveNetwork.Text = "btnSaveNetwork";
            this.btnSaveNetwork.UseVisualStyleBackColor = true;
            // 
            // btnLoadData
            // 
            this.btnLoadData.Location = new System.Drawing.Point(12, 22);
            this.btnLoadData.Name = "btnLoadData";
            this.btnLoadData.Size = new System.Drawing.Size(135, 50);
            this.btnLoadData.TabIndex = 3;
            this.btnLoadData.Text = "btnLoadData";
            this.btnLoadData.UseVisualStyleBackColor = true;
            // 
            // btnLoadNetwork
            // 
            this.btnLoadNetwork.Location = new System.Drawing.Point(12, 106);
            this.btnLoadNetwork.Name = "btnLoadNetwork";
            this.btnLoadNetwork.Size = new System.Drawing.Size(135, 48);
            this.btnLoadNetwork.TabIndex = 4;
            this.btnLoadNetwork.Text = "btnLoadNetwork";
            this.btnLoadNetwork.UseVisualStyleBackColor = true;
            // 
            // btnFeedback
            // 
            this.btnFeedback.Location = new System.Drawing.Point(843, 512);
            this.btnFeedback.Name = "btnFeedback";
            this.btnFeedback.Size = new System.Drawing.Size(110, 47);
            this.btnFeedback.TabIndex = 5;
            this.btnFeedback.Text = "btnFeedback";
            this.btnFeedback.UseVisualStyleBackColor = true;
            this.btnFeedback.Click += new System.EventHandler(this.btnFeedback_Click_1);
            // 
            // txtExpectedLabel
            // 
            this.txtExpectedLabel.AutoSize = true;
            this.txtExpectedLabel.Location = new System.Drawing.Point(840, 477);
            this.txtExpectedLabel.Name = "txtExpectedLabel";
            this.txtExpectedLabel.Size = new System.Drawing.Size(19, 16);
            this.txtExpectedLabel.TabIndex = 6;
            this.txtExpectedLabel.Text = "txt";
            // 
            // BtnClear
            // 
            this.BtnClear.Location = new System.Drawing.Point(166, 106);
            this.BtnClear.Name = "BtnClear";
            this.BtnClear.Size = new System.Drawing.Size(135, 47);
            this.BtnClear.TabIndex = 7;
            this.BtnClear.Text = "Clear";
            this.BtnClear.UseVisualStyleBackColor = true;
            this.BtnClear.Click += new System.EventHandler(this.BtnClear_Click);
            // 
            // chartTraining
            // 
            chartArea1.Name = "ChartArea1";
            this.chartTraining.ChartAreas.Add(chartArea1);
            legend1.Name = "Legend1";
            this.chartTraining.Legends.Add(legend1);
            this.chartTraining.Location = new System.Drawing.Point(443, 22);
            this.chartTraining.Name = "chartTraining";
            series1.ChartArea = "ChartArea1";
            series1.ChartType = System.Windows.Forms.DataVisualization.Charting.SeriesChartType.Line;
            series1.Legend = "Legend1";
            series1.Name = "Cost";
            this.chartTraining.Series.Add(series1);
            this.chartTraining.Size = new System.Drawing.Size(500, 284);
            this.chartTraining.TabIndex = 8;
            this.chartTraining.Text = "chart1";
            // 
            // Form1
            // 
            this.ClientSize = new System.Drawing.Size(1182, 629);
            this.Controls.Add(this.chartTraining);
            this.Controls.Add(this.BtnClear);
            this.Controls.Add(this.txtExpectedLabel);
            this.Controls.Add(this.btnFeedback);
            this.Controls.Add(this.btnLoadNetwork);
            this.Controls.Add(this.btnLoadData);
            this.Controls.Add(this.btnSaveNetwork);
            this.Controls.Add(this.PredictionsBox);
            this.Controls.Add(this.DrawingPad);
            this.Name = "Form1";
            ((System.ComponentModel.ISupportInitialize)(this.DrawingPad)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.chartTraining)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button test;
        private System.Windows.Forms.PictureBox DrawingPad;
        private System.Windows.Forms.ListBox PredictionsBox;
        private System.Windows.Forms.Button btnSaveNetwork;
        private System.Windows.Forms.Button btnLoadData;
        private System.Windows.Forms.Button btnLoadNetwork;
        private System.Windows.Forms.Button btnFeedback;
        private System.Windows.Forms.Label txtExpectedLabel;
        private System.Windows.Forms.Button btnClear_Click;
        private System.Windows.Forms.Button BtnClear;
        private System.Windows.Forms.DataVisualization.Charting.Chart chartTraining;
    }
}

