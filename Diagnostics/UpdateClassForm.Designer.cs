namespace Diagnostics
{
    partial class UpdateClassForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(UpdateClassForm));
            YearComboBox = new ComboBox();
            ClassNumTextBox = new TextBox();
            label2 = new Label();
            label1 = new Label();
            UpdateClassButton = new Button();
            SuspendLayout();
            // 
            // YearComboBox
            // 
            YearComboBox.FormattingEnabled = true;
            YearComboBox.Items.AddRange(new object[] { "2023/2024", "2024/2025", "2025/2026", "2026/2027", "2027/2028", "2028/2029", "2029/2030" });
            YearComboBox.Location = new Point(44, 162);
            YearComboBox.Name = "YearComboBox";
            YearComboBox.Size = new Size(407, 28);
            YearComboBox.TabIndex = 10;
            // 
            // ClassNumTextBox
            // 
            ClassNumTextBox.Location = new Point(44, 97);
            ClassNumTextBox.Name = "ClassNumTextBox";
            ClassNumTextBox.Size = new Size(407, 27);
            ClassNumTextBox.TabIndex = 9;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(44, 139);
            label2.Name = "label2";
            label2.Size = new Size(99, 20);
            label2.TabIndex = 8;
            label2.Text = "Учебный год";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(44, 74);
            label1.Name = "label1";
            label1.Size = new Size(106, 20);
            label1.TabIndex = 7;
            label1.Text = "Номер класса";
            // 
            // UpdateClassButton
            // 
            UpdateClassButton.BackColor = Color.FromArgb(255, 209, 103);
            UpdateClassButton.Location = new Point(43, 211);
            UpdateClassButton.Name = "UpdateClassButton";
            UpdateClassButton.Size = new Size(408, 44);
            UpdateClassButton.TabIndex = 6;
            UpdateClassButton.Text = "Изменить";
            UpdateClassButton.UseVisualStyleBackColor = false;
            UpdateClassButton.Click += UpdateClassButton_Click;
            // 
            // UpdateClassForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(241, 247, 247);
            ClientSize = new Size(489, 295);
            Controls.Add(YearComboBox);
            Controls.Add(ClassNumTextBox);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(UpdateClassButton);
            Icon = (Icon)resources.GetObject("$this.Icon");
            Name = "UpdateClassForm";
            Text = "Редактирование класса";
            Load += UpdateClassForm_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ComboBox YearComboBox;
        private TextBox ClassNumTextBox;
        private Label label2;
        private Label label1;
        private Button UpdateClassButton;
    }
}