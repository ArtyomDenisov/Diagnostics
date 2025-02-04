namespace Diagnostics
{
    partial class AddTestForm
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
            DescriptionTextBox = new TextBox();
            NameTextBox = new TextBox();
            label2 = new Label();
            label1 = new Label();
            AddNewTestButton = new Button();
            label3 = new Label();
            AddCharacteristicButton = new Button();
            CraracteristicsListBox = new ListBox();
            CharacteristicTextBox = new TextBox();
            SuspendLayout();
            // 
            // DescriptionTextBox
            // 
            DescriptionTextBox.Location = new Point(12, 94);
            DescriptionTextBox.Multiline = true;
            DescriptionTextBox.Name = "DescriptionTextBox";
            DescriptionTextBox.Size = new Size(297, 224);
            DescriptionTextBox.TabIndex = 23;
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
            label2.Size = new Size(79, 20);
            label2.TabIndex = 20;
            label2.Text = "Описание";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(12, 9);
            label1.Name = "label1";
            label1.Size = new Size(116, 20);
            label1.TabIndex = 19;
            label1.Text = "Название теста";
            // 
            // AddNewTestButton
            // 
            AddNewTestButton.Location = new Point(11, 335);
            AddNewTestButton.Name = "AddNewTestButton";
            AddNewTestButton.Size = new Size(297, 44);
            AddNewTestButton.TabIndex = 18;
            AddNewTestButton.Text = "Сохранить тест";
            AddNewTestButton.UseVisualStyleBackColor = true;
            AddNewTestButton.Click += AddNewTestButton_Click;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(332, 9);
            label3.Name = "label3";
            label3.Size = new Size(120, 20);
            label3.TabIndex = 24;
            label3.Text = "Характеристики";
            // 
            // AddCharacteristicButton
            // 
            AddCharacteristicButton.Location = new Point(634, 23);
            AddCharacteristicButton.Name = "AddCharacteristicButton";
            AddCharacteristicButton.Size = new Size(223, 44);
            AddCharacteristicButton.TabIndex = 25;
            AddCharacteristicButton.Text = "Добавить характеристику";
            AddCharacteristicButton.UseVisualStyleBackColor = true;
            AddCharacteristicButton.Click += AddCharacteristicButton_Click;
            // 
            // CraracteristicsListBox
            // 
            CraracteristicsListBox.FormattingEnabled = true;
            CraracteristicsListBox.Location = new Point(331, 94);
            CraracteristicsListBox.Name = "CraracteristicsListBox";
            CraracteristicsListBox.Size = new Size(526, 224);
            CraracteristicsListBox.TabIndex = 26;
            // 
            // CharacteristicTextBox
            // 
            CharacteristicTextBox.Location = new Point(332, 32);
            CharacteristicTextBox.Name = "CharacteristicTextBox";
            CharacteristicTextBox.Size = new Size(296, 27);
            CharacteristicTextBox.TabIndex = 27;
            // 
            // AddTestForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(871, 389);
            Controls.Add(CharacteristicTextBox);
            Controls.Add(CraracteristicsListBox);
            Controls.Add(AddCharacteristicButton);
            Controls.Add(label3);
            Controls.Add(DescriptionTextBox);
            Controls.Add(NameTextBox);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(AddNewTestButton);
            Name = "AddTestForm";
            Text = "Создание теста";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox DescriptionTextBox;
        private TextBox NameTextBox;
        private Label label2;
        private Label label1;
        private Button AddNewTestButton;
        private Label label3;
        private Button AddCharacteristicButton;
        private ListBox CraracteristicsListBox;
        private TextBox CharacteristicTextBox;
    }
}