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
            ((System.ComponentModel.ISupportInitialize)dgvStudents).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(12, 9);
            label1.Name = "label1";
            label1.Size = new Size(38, 20);
            label1.TabIndex = 22;
            label1.Text = "Тест";
            // 
            // TestComboBox
            // 
            TestComboBox.FormattingEnabled = true;
            TestComboBox.Location = new Point(12, 32);
            TestComboBox.Name = "TestComboBox";
            TestComboBox.Size = new Size(297, 28);
            TestComboBox.TabIndex = 23;
            TestComboBox.SelectedIndexChanged += TestComboBox_SelectedIndexChanged;
            // 
            // ClassComboBox
            // 
            ClassComboBox.FormattingEnabled = true;
            ClassComboBox.Location = new Point(12, 96);
            ClassComboBox.Name = "ClassComboBox";
            ClassComboBox.Size = new Size(297, 28);
            ClassComboBox.TabIndex = 25;
            ClassComboBox.SelectedIndexChanged += ClassComboBox_SelectedIndexChanged;
            // 
            // label
            // 
            label.AutoSize = true;
            label.Location = new Point(12, 73);
            label.Name = "label";
            label.Size = new Size(48, 20);
            label.TabIndex = 24;
            label.Text = "Класс";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(12, 137);
            label2.Name = "label2";
            label2.Size = new Size(130, 20);
            label2.TabIndex = 26;
            label2.Text = "Дата проведения";
            // 
            // DateOfPassDateTimePicker
            // 
            DateOfPassDateTimePicker.Location = new Point(12, 160);
            DateOfPassDateTimePicker.Name = "DateOfPassDateTimePicker";
            DateOfPassDateTimePicker.Size = new Size(297, 27);
            DateOfPassDateTimePicker.TabIndex = 27;
            // 
            // CommentTextBox
            // 
            CommentTextBox.Location = new Point(12, 222);
            CommentTextBox.Multiline = true;
            CommentTextBox.Name = "CommentTextBox";
            CommentTextBox.Size = new Size(297, 224);
            CommentTextBox.TabIndex = 29;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(12, 199);
            label3.Name = "label3";
            label3.Size = new Size(107, 20);
            label3.TabIndex = 28;
            label3.Text = "Комментарий";
            // 
            // dgvStudents
            // 
            dgvStudents.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvStudents.Location = new Point(334, 32);
            dgvStudents.Name = "dgvStudents";
            dgvStudents.RowHeadersWidth = 51;
            dgvStudents.Size = new Size(642, 473);
            dgvStudents.TabIndex = 30;
            // 
            // AddNewConTestButton
            // 
            AddNewConTestButton.Location = new Point(12, 461);
            AddNewConTestButton.Name = "AddNewConTestButton";
            AddNewConTestButton.Size = new Size(297, 44);
            AddNewConTestButton.TabIndex = 31;
            AddNewConTestButton.Text = "Сохранить результаты";
            AddNewConTestButton.UseVisualStyleBackColor = true;
            AddNewConTestButton.Click += AddNewConTestButton_Click;
            // 
            // AddConTestForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(996, 522);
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
            Name = "AddConTestForm";
            Text = "Добавление пройденного теста";
            ((System.ComponentModel.ISupportInitialize)dgvStudents).EndInit();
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
    }
}