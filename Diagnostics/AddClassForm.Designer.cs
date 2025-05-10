namespace Diagnostics
{
    partial class AddNewClassForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(AddNewClassForm));
            AddNewClassButton = new Button();
            label1 = new Label();
            label2 = new Label();
            ClassNumTextBox = new TextBox();
            YearComboBox = new ComboBox();
            SuspendLayout();
            // 
            // AddNewClassButton
            // 
            AddNewClassButton.BackColor = Color.FromArgb(0, 223, 130);
            AddNewClassButton.Location = new Point(38, 242);
            AddNewClassButton.Name = "AddNewClassButton";
            AddNewClassButton.Size = new Size(351, 44);
            AddNewClassButton.TabIndex = 0;
            AddNewClassButton.Text = "Добавить";
            AddNewClassButton.UseVisualStyleBackColor = false;
            AddNewClassButton.Click += AddNewClassButton_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Bahnschrift", 12F);
            label1.Location = new Point(38, 74);
            label1.Name = "label1";
            label1.Size = new Size(138, 24);
            label1.TabIndex = 1;
            label1.Text = "Номер класса";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Bahnschrift", 12F);
            label2.Location = new Point(38, 154);
            label2.Name = "label2";
            label2.Size = new Size(129, 24);
            label2.TabIndex = 2;
            label2.Text = "Учебный год";
            // 
            // ClassNumTextBox
            // 
            ClassNumTextBox.Font = new Font("Bahnschrift", 12F);
            ClassNumTextBox.Location = new Point(38, 102);
            ClassNumTextBox.Name = "ClassNumTextBox";
            ClassNumTextBox.Size = new Size(351, 32);
            ClassNumTextBox.TabIndex = 3;
            // 
            // YearComboBox
            // 
            YearComboBox.Font = new Font("Bahnschrift", 12F);
            YearComboBox.FormattingEnabled = true;
            YearComboBox.Items.AddRange(new object[] { "2023/2024", "2024/2025", "2025/2026", "2026/2027", "2027/2028", "2028/2029", "2029/2030" });
            YearComboBox.Location = new Point(38, 181);
            YearComboBox.Name = "YearComboBox";
            YearComboBox.Size = new Size(351, 32);
            YearComboBox.TabIndex = 5;
            // 
            // AddNewClassForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(241, 247, 247);
            ClientSize = new Size(430, 314);
            Controls.Add(YearComboBox);
            Controls.Add(ClassNumTextBox);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(AddNewClassButton);
            Icon = (Icon)resources.GetObject("$this.Icon");
            Name = "AddNewClassForm";
            Text = "Добавление класса";
            Load += AddNewClassForm_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button AddNewClassButton;
        private Label label1;
        private Label label2;
        private TextBox ClassNumTextBox;
        private ComboBox YearComboBox;
    }
}