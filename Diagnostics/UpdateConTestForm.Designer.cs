namespace Diagnostics
{
    partial class UpdateConTestForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(UpdateConTestForm));
            dgvResults = new DataGridView();
            CommentTextBox = new TextBox();
            label3 = new Label();
            DateOfPassDateTimePicker = new DateTimePicker();
            label2 = new Label();
            label = new Label();
            label1 = new Label();
            lblTestName = new Label();
            lblClassName = new Label();
            dgvFinalResults = new DataGridView();
            chart = new LiveChartsCore.SkiaSharpView.WinForms.CartesianChart();
            pieChart = new LiveChartsCore.SkiaSharpView.WinForms.PieChart();
            ViewCartButton = new Button();
            ViewPieButton = new Button();
            GenerateReportWordButton = new Button();
            ExselButton = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvResults).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvFinalResults).BeginInit();
            SuspendLayout();
            // 
            // dgvResults
            // 
            dgvResults.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvResults.Location = new Point(358, 82);
            dgvResults.Name = "dgvResults";
            dgvResults.RowHeadersWidth = 51;
            dgvResults.Size = new Size(519, 546);
            dgvResults.TabIndex = 40;
            // 
            // CommentTextBox
            // 
            CommentTextBox.Location = new Point(36, 341);
            CommentTextBox.Multiline = true;
            CommentTextBox.Name = "CommentTextBox";
            CommentTextBox.Size = new Size(297, 287);
            CommentTextBox.TabIndex = 39;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(36, 316);
            label3.Name = "label3";
            label3.Size = new Size(107, 20);
            label3.TabIndex = 38;
            label3.Text = "Комментарий";
            // 
            // DateOfPassDateTimePicker
            // 
            DateOfPassDateTimePicker.Location = new Point(36, 271);
            DateOfPassDateTimePicker.Name = "DateOfPassDateTimePicker";
            DateOfPassDateTimePicker.Size = new Size(297, 27);
            DateOfPassDateTimePicker.TabIndex = 37;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(36, 247);
            label2.Name = "label2";
            label2.Size = new Size(130, 20);
            label2.TabIndex = 36;
            label2.Text = "Дата проведения";
            // 
            // label
            // 
            label.AutoSize = true;
            label.Location = new Point(36, 209);
            label.Name = "label";
            label.Size = new Size(51, 20);
            label.TabIndex = 34;
            label.Text = "Класс:";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(36, 82);
            label1.Name = "label1";
            label1.Size = new Size(41, 20);
            label1.TabIndex = 32;
            label1.Text = "Тест:";
            // 
            // lblTestName
            // 
            lblTestName.AutoSize = true;
            lblTestName.Location = new Point(93, 82);
            lblTestName.Name = "lblTestName";
            lblTestName.Size = new Size(50, 20);
            lblTestName.TabIndex = 42;
            lblTestName.Text = "label4";
            // 
            // lblClassName
            // 
            lblClassName.AutoSize = true;
            lblClassName.Location = new Point(103, 209);
            lblClassName.Name = "lblClassName";
            lblClassName.Size = new Size(50, 20);
            lblClassName.TabIndex = 43;
            lblClassName.Text = "label4";
            // 
            // dgvFinalResults
            // 
            dgvFinalResults.BackgroundColor = Color.FromArgb(241, 241, 241);
            dgvFinalResults.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvFinalResults.Location = new Point(883, 82);
            dgvFinalResults.Name = "dgvFinalResults";
            dgvFinalResults.RowHeadersWidth = 51;
            dgvFinalResults.Size = new Size(149, 546);
            dgvFinalResults.TabIndex = 44;
            // 
            // chart
            // 
            chart.Location = new Point(1064, 162);
            chart.MatchAxesScreenDataRatio = false;
            chart.Name = "chart";
            chart.Size = new Size(493, 466);
            chart.TabIndex = 45;
            // 
            // pieChart
            // 
            pieChart.InitialRotation = 0D;
            pieChart.IsClockwise = true;
            pieChart.Location = new Point(1064, 162);
            pieChart.MaxAngle = 360D;
            pieChart.MaxValue = double.NaN;
            pieChart.MinValue = 0D;
            pieChart.Name = "pieChart";
            pieChart.Size = new Size(493, 466);
            pieChart.TabIndex = 46;
            // 
            // ViewCartButton
            // 
            ViewCartButton.BackColor = Color.FromArgb(0, 223, 130);
            ViewCartButton.Image = Properties.Resources.bar_chart;
            ViewCartButton.Location = new Point(1064, 84);
            ViewCartButton.Name = "ViewCartButton";
            ViewCartButton.Size = new Size(242, 59);
            ViewCartButton.TabIndex = 47;
            ViewCartButton.UseVisualStyleBackColor = false;
            ViewCartButton.Click += ViewCartButton_Click;
            // 
            // ViewPieButton
            // 
            ViewPieButton.BackColor = Color.FromArgb(0, 223, 130);
            ViewPieButton.Image = Properties.Resources.pie_chart;
            ViewPieButton.Location = new Point(1315, 84);
            ViewPieButton.Name = "ViewPieButton";
            ViewPieButton.Size = new Size(242, 59);
            ViewPieButton.TabIndex = 48;
            ViewPieButton.UseVisualStyleBackColor = false;
            ViewPieButton.Click += ViewPieButton_Click;
            // 
            // GenerateReportWordButton
            // 
            GenerateReportWordButton.BackColor = Color.FromArgb(66, 163, 239);
            GenerateReportWordButton.Image = Properties.Resources.microsoft_word;
            GenerateReportWordButton.Location = new Point(1064, 646);
            GenerateReportWordButton.Name = "GenerateReportWordButton";
            GenerateReportWordButton.Size = new Size(242, 54);
            GenerateReportWordButton.TabIndex = 49;
            GenerateReportWordButton.UseVisualStyleBackColor = false;
            GenerateReportWordButton.Click += GenerateReportWordButton_Click;
            // 
            // ExselButton
            // 
            ExselButton.BackColor = Color.FromArgb(51, 196, 129);
            ExselButton.Image = Properties.Resources.microsoft_excel;
            ExselButton.Location = new Point(1312, 646);
            ExselButton.Name = "ExselButton";
            ExselButton.Size = new Size(245, 54);
            ExselButton.TabIndex = 50;
            ExselButton.UseVisualStyleBackColor = false;
            ExselButton.Click += ExselButton_Click;
            // 
            // UpdateConTestForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(241, 247, 247);
            ClientSize = new Size(1596, 723);
            Controls.Add(ExselButton);
            Controls.Add(GenerateReportWordButton);
            Controls.Add(ViewPieButton);
            Controls.Add(ViewCartButton);
            Controls.Add(pieChart);
            Controls.Add(chart);
            Controls.Add(dgvFinalResults);
            Controls.Add(lblClassName);
            Controls.Add(lblTestName);
            Controls.Add(dgvResults);
            Controls.Add(CommentTextBox);
            Controls.Add(label3);
            Controls.Add(DateOfPassDateTimePicker);
            Controls.Add(label2);
            Controls.Add(label);
            Controls.Add(label1);
            Icon = (Icon)resources.GetObject("$this.Icon");
            Name = "UpdateConTestForm";
            Text = "Редактирование проведённого теста";
            Load += UpdateConTestForm_Load;
            ((System.ComponentModel.ISupportInitialize)dgvResults).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvFinalResults).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private DataGridView dgvResults;
        private TextBox CommentTextBox;
        private Label label3;
        private DateTimePicker DateOfPassDateTimePicker;
        private Label label2;
        private Label label;
        private Label label1;
        private Label lblTestName;
        private Label lblClassName;
        private DataGridView dgvFinalResults;
        private LiveChartsCore.SkiaSharpView.WinForms.CartesianChart chart;
        private LiveChartsCore.SkiaSharpView.WinForms.PieChart pieChart;
        private Button ViewCartButton;
        private Button ViewPieButton;
        private Button GenerateReportWordButton;
        private Button ExselButton;
    }
}