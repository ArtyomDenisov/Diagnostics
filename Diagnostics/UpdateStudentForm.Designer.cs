namespace Diagnostics
{
    partial class UpdateStudentForm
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
            ClassComboBox = new ComboBox();
            label5 = new Label();
            label4 = new Label();
            DateOfBirthDateTimePicker = new DateTimePicker();
            PatronymicTextBox = new TextBox();
            SurnameTextBox = new TextBox();
            label3 = new Label();
            NameTextBox = new TextBox();
            label2 = new Label();
            label1 = new Label();
            UpdateStudentButton = new Button();
            SuspendLayout();
            // 
            // ClassComboBox
            // 
            ClassComboBox.FormattingEnabled = true;
            ClassComboBox.Items.AddRange(new object[] { "2023/2024", "2024/2025", "2025/2026", "2026/2027", "2027/2028", "2028/2029", "2029/2030" });
            ClassComboBox.Location = new Point(12, 291);
            ClassComboBox.Name = "ClassComboBox";
            ClassComboBox.Size = new Size(297, 28);
            ClassComboBox.TabIndex = 28;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(12, 268);
            label5.Name = "label5";
            label5.Size = new Size(48, 20);
            label5.TabIndex = 27;
            label5.Text = "Класс";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(12, 203);
            label4.Name = "label4";
            label4.Size = new Size(116, 20);
            label4.TabIndex = 26;
            label4.Text = "Дата рождения";
            // 
            // DateOfBirthDateTimePicker
            // 
            DateOfBirthDateTimePicker.Location = new Point(12, 226);
            DateOfBirthDateTimePicker.Name = "DateOfBirthDateTimePicker";
            DateOfBirthDateTimePicker.Size = new Size(296, 27);
            DateOfBirthDateTimePicker.TabIndex = 25;
            // 
            // PatronymicTextBox
            // 
            PatronymicTextBox.Location = new Point(12, 163);
            PatronymicTextBox.Name = "PatronymicTextBox";
            PatronymicTextBox.Size = new Size(296, 27);
            PatronymicTextBox.TabIndex = 24;
            // 
            // SurnameTextBox
            // 
            SurnameTextBox.Location = new Point(12, 94);
            SurnameTextBox.Name = "SurnameTextBox";
            SurnameTextBox.Size = new Size(297, 27);
            SurnameTextBox.TabIndex = 23;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(12, 140);
            label3.Name = "label3";
            label3.Size = new Size(72, 20);
            label3.TabIndex = 22;
            label3.Text = "Отчество";
            // 
            // NameTextBox
            // 
            NameTextBox.Location = new Point(12, 32);
            NameTextBox.Name = "NameTextBox";
            NameTextBox.Size = new Size(296, 27);
            NameTextBox.TabIndex = 21;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(12, 71);
            label2.Name = "label2";
            label2.Size = new Size(73, 20);
            label2.TabIndex = 20;
            label2.Text = "Фамилия";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(12, 9);
            label1.Name = "label1";
            label1.Size = new Size(39, 20);
            label1.TabIndex = 19;
            label1.Text = "Имя";
            // 
            // UpdateStudentButton
            // 
            UpdateStudentButton.Location = new Point(11, 334);
            UpdateStudentButton.Name = "UpdateStudentButton";
            UpdateStudentButton.Size = new Size(297, 44);
            UpdateStudentButton.TabIndex = 18;
            UpdateStudentButton.Text = "Изменить";
            UpdateStudentButton.UseVisualStyleBackColor = true;
            UpdateStudentButton.Click += UpdateStudentButton_Click;
            // 
            // UpdateStudentForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(340, 398);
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
            Controls.Add(UpdateStudentButton);
            Name = "UpdateStudentForm";
            Text = "Редактирование ученика";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ComboBox ClassComboBox;
        private Label label5;
        private Label label4;
        private DateTimePicker DateOfBirthDateTimePicker;
        private TextBox PatronymicTextBox;
        private TextBox SurnameTextBox;
        private Label label3;
        private TextBox NameTextBox;
        private Label label2;
        private Label label1;
        private Button UpdateStudentButton;
    }
}