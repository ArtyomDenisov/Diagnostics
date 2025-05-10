namespace Diagnostics
{
    partial class AddConTestForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(AddConTestForm));
            label1 = new Label();
            TestComboBox = new ComboBox();
            ClassComboBox = new ComboBox();
            label = new Label();
            label2 = new Label();
            DateOfPassDateTimePicker = new DateTimePicker();
            CommentTextBox = new TextBox();
            label3 = new Label();
            dgvStudents = new DataGridView();
            AddNewConTestButton = new Button();
            dgvFinalResults = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)dgvStudents).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvFinalResults).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(31, 80);
            label1.Name = "label1";
            label1.Size = new Size(38, 20);
            label1.TabIndex = 22;
            label1.Text = "Тест";
            // 
            // TestComboBox
            // 
            TestComboBox.FormattingEnabled = true;
            TestComboBox.Location = new Point(31, 103);
            TestComboBox.Name = "TestComboBox";
            TestComboBox.Size = new Size(297, 28);
            TestComboBox.TabIndex = 23;
            TestComboBox.SelectedIndexChanged += TestComboBox_SelectedIndexChanged;
            // 
            // ClassComboBox
            // 
            ClassComboBox.FormattingEnabled = true;
            ClassComboBox.Location = new Point(31, 167);
            ClassComboBox.Name = "ClassComboBox";
            ClassComboBox.Size = new Size(297, 28);
            ClassComboBox.TabIndex = 25;
            ClassComboBox.SelectedIndexChanged += ClassComboBox_SelectedIndexChanged;
            // 
            // label
            // 
            label.AutoSize = true;
            label.Location = new Point(31, 144);
            label.Name = "label";
            label.Size = new Size(48, 20);
            label.TabIndex = 24;
            label.Text = "Класс";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(31, 208);
            label2.Name = "label2";
            label2.Size = new Size(130, 20);
            label2.TabIndex = 26;
            label2.Text = "Дата проведения";
            // 
            // DateOfPassDateTimePicker
            // 
            DateOfPassDateTimePicker.Location = new Point(31, 231);
            DateOfPassDateTimePicker.Name = "DateOfPassDateTimePicker";
            DateOfPassDateTimePicker.Size = new Size(297, 27);
            DateOfPassDateTimePicker.TabIndex = 27;
            // 
            // CommentTextBox
            // 
            CommentTextBox.Location = new Point(31, 293);
            CommentTextBox.Multiline = true;
            CommentTextBox.Name = "CommentTextBox";
            CommentTextBox.Size = new Size(297, 224);
            CommentTextBox.TabIndex = 29;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(31, 270);
            label3.Name = "label3";
            label3.Size = new Size(107, 20);
            label3.TabIndex = 28;
            label3.Text = "Комментарий";
            // 
            // dgvStudents
            // 
            dgvStudents.BackgroundColor = Color.FromArgb(241, 241, 241);
            dgvStudents.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvStudents.Location = new Point(353, 103);
            dgvStudents.Name = "dgvStudents";
            dgvStudents.RowHeadersWidth = 51;
            dgvStudents.Size = new Size(1056, 473);
            dgvStudents.TabIndex = 30;
            // 
            // AddNewConTestButton
            // 
            AddNewConTestButton.BackColor = Color.FromArgb(0, 223, 130);
            AddNewConTestButton.Location = new Point(31, 532);
            AddNewConTestButton.Name = "AddNewConTestButton";
            AddNewConTestButton.Size = new Size(297, 44);
            AddNewConTestButton.TabIndex = 31;
            AddNewConTestButton.Text = "Сохранить результаты";
            AddNewConTestButton.UseVisualStyleBackColor = false;
            AddNewConTestButton.Click += AddNewConTestButton_Click;
            // 
            // dgvFinalResults
            // 
            dgvFinalResults.BackgroundColor = Color.FromArgb(241, 241, 241);
            dgvFinalResults.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvFinalResults.Location = new Point(1415, 103);
            dgvFinalResults.Name = "dgvFinalResults";
            dgvFinalResults.RowHeadersWidth = 51;
            dgvFinalResults.Size = new Size(149, 473);
            dgvFinalResults.TabIndex = 32;
            // 
            // AddConTestForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(241, 247, 247);
            ClientSize = new Size(1598, 609);
            Controls.Add(dgvFinalResults);
            Controls.Add(AddNewConTestButton);
            Controls.Add(dgvStudents);
            Controls.Add(CommentTextBox);
            Controls.Add(label3);
            Controls.Add(DateOfPassDateTimePicker);
            Controls.Add(label2);
            Controls.Add(ClassComboBox);
            Controls.Add(label);
            Controls.Add(TestComboBox);
            Controls.Add(label1);
            Icon = (Icon)resources.GetObject("$this.Icon");
            Name = "AddConTestForm";
            Text = "Добавление пройденного теста";
            Load += AddConTestForm_Load;
            ((System.ComponentModel.ISupportInitialize)dgvStudents).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvFinalResults).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private Label label1;
        private ComboBox TestComboBox;
        private ComboBox ClassComboBox;
        private Label label;
        private Label label2;
        private DateTimePicker DateOfPassDateTimePicker;
        private TextBox CommentTextBox;
        private Label label3;
        private DataGridView dgvStudents;
        private Button AddNewConTestButton;
        private DataGridView dgvFinalResults;
    }
}