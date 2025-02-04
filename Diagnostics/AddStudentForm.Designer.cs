namespace Diagnostics
{
    partial class AddStudentForm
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
            NameTextBox = new TextBox();
            label2 = new Label();
            label1 = new Label();
            AddNewStudentButton = new Button();
            label3 = new Label();
            SurnameTextBox = new TextBox();
            PatronymicTextBox = new TextBox();
            DateOfBirthDateTimePicker = new DateTimePicker();
            label4 = new Label();
            label5 = new Label();
            ClassComboBox = new ComboBox();
            SuspendLayout();
            // 
            // NameTextBox
            // 
            NameTextBox.Location = new Point(12, 32);
            NameTextBox.Name = "NameTextBox";
            NameTextBox.Size = new Size(296, 27);
            NameTextBox.TabIndex = 9;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(12, 71);
            label2.Name = "label2";
            label2.Size = new Size(73, 20);
            label2.TabIndex = 8;
            label2.Text = "Фамилия";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(12, 9);
            label1.Name = "label1";
            label1.Size = new Size(39, 20);
            label1.TabIndex = 7;
            label1.Text = "Имя";
            // 
            // AddNewStudentButton
            // 
            AddNewStudentButton.Location = new Point(11, 334);
            AddNewStudentButton.Name = "AddNewStudentButton";
            AddNewStudentButton.Size = new Size(297, 44);
            AddNewStudentButton.TabIndex = 6;
            AddNewStudentButton.Text = "Добавить";
            AddNewStudentButton.UseVisualStyleBackColor = true;
            AddNewStudentButton.Click += AddNewClassButton_Click;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(12, 140);
            label3.Name = "label3";
            label3.Size = new Size(72, 20);
            label3.TabIndex = 11;
            label3.Text = "Отчество";
            // 
            // SurnameTextBox
            // 
            SurnameTextBox.Location = new Point(12, 94);
            SurnameTextBox.Name = "SurnameTextBox";
            SurnameTextBox.Size = new Size(297, 27);
            SurnameTextBox.TabIndex = 12;
            // 
            // PatronymicTextBox
            // 
            PatronymicTextBox.Location = new Point(12, 163);
            PatronymicTextBox.Name = "PatronymicTextBox";
            PatronymicTextBox.Size = new Size(296, 27);
            PatronymicTextBox.TabIndex = 13;
            // 
            // DateOfBirthDateTimePicker
            // 
            DateOfBirthDateTimePicker.Location = new Point(12, 226);
            DateOfBirthDateTimePicker.Name = "DateOfBirthDateTimePicker";
            DateOfBirthDateTimePicker.Size = new Size(296, 27);
            DateOfBirthDateTimePicker.TabIndex = 14;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(12, 203);
            label4.Name = "label4";
            label4.Size = new Size(116, 20);
            label4.TabIndex = 15;
            label4.Text = "Дата рождения";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(12, 268);
            label5.Name = "label5";
            label5.Size = new Size(48, 20);
            label5.TabIndex = 16;
            label5.Text = "Класс";
            // 
            // ClassComboBox
            // 
            ClassComboBox.FormattingEnabled = true;
            ClassComboBox.Items.AddRange(new object[] { "2023/2024", "2024/2025", "2025/2026", "2026/2027", "2027/2028", "2028/2029", "2029/2030" });
            ClassComboBox.Location = new Point(12, 291);
            ClassComboBox.Name = "ClassComboBox";
            ClassComboBox.Size = new Size(297, 28);
            ClassComboBox.TabIndex = 17;
            // 
            // AddStudentForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(320, 396);
            Controls.Add(ClassComboBox);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(DateOfBirthDateTimePicker);
            Controls.Add(PatronymicTextBox);
            Controls.Add(SurnameTextBox);
            Controls.Add(label3);
            Controls.Add(NameTextBox);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(AddNewStudentButton);
            Name = "AddStudentForm";
            Text = "Добавление ученика";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private TextBox NameTextBox;
        private Label label2;
        private Label label1;
        private Button AddNewStudentButton;
        private Label label3;
        private TextBox SurnameTextBox;
        private TextBox PatronymicTextBox;
        private DateTimePicker DateOfBirthDateTimePicker;
        private Label label4;
        private Label label5;
        private ComboBox ClassComboBox;
    }
}