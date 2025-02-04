namespace Diagnostics
{
    partial class UpdateTestForm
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
            CharacteristicTextBox = new TextBox();
            CharacteristicsListBox = new ListBox();
            AddCharacteristicButton = new Button();
            label3 = new Label();
            DescriptionTextBox = new TextBox();
            NameTextBox = new TextBox();
            label2 = new Label();
            label1 = new Label();
            UpdateTestButton = new Button();
            DeliteCharacteristicButton = new Button();
            SuspendLayout();
            // 
            // CharacteristicTextBox
            // 
            CharacteristicTextBox.Location = new Point(332, 32);
            CharacteristicTextBox.Name = "CharacteristicTextBox";
            CharacteristicTextBox.Size = new Size(296, 27);
            CharacteristicTextBox.TabIndex = 36;
            // 
            // CharacteristicsListBox
            // 
            CharacteristicsListBox.FormattingEnabled = true;
            CharacteristicsListBox.Location = new Point(331, 94);
            CharacteristicsListBox.Name = "CharacteristicsListBox";
            CharacteristicsListBox.Size = new Size(297, 224);
            CharacteristicsListBox.TabIndex = 35;
            // 
            // AddCharacteristicButton
            // 
            AddCharacteristicButton.Location = new Point(634, 23);
            AddCharacteristicButton.Name = "AddCharacteristicButton";
            AddCharacteristicButton.Size = new Size(223, 44);
            AddCharacteristicButton.TabIndex = 34;
            AddCharacteristicButton.Text = "Добавить характеристику";
            AddCharacteristicButton.UseVisualStyleBackColor = true;
            AddCharacteristicButton.Click += AddCharacteristicButton_Click;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(332, 9);
            label3.Name = "label3";
            label3.Size = new Size(120, 20);
            label3.TabIndex = 33;
            label3.Text = "Характеристики";
            // 
            // DescriptionTextBox
            // 
            DescriptionTextBox.Location = new Point(12, 94);
            DescriptionTextBox.Multiline = true;
            DescriptionTextBox.Name = "DescriptionTextBox";
            DescriptionTextBox.Size = new Size(297, 224);
            DescriptionTextBox.TabIndex = 32;
            // 
            // NameTextBox
            // 
            NameTextBox.Location = new Point(12, 32);
            NameTextBox.Name = "NameTextBox";
            NameTextBox.Size = new Size(296, 27);
            NameTextBox.TabIndex = 31;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(12, 71);
            label2.Name = "label2";
            label2.Size = new Size(79, 20);
            label2.TabIndex = 30;
            label2.Text = "Описание";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(12, 9);
            label1.Name = "label1";
            label1.Size = new Size(116, 20);
            label1.TabIndex = 29;
            label1.Text = "Название теста";
            // 
            // UpdateTestButton
            // 
            UpdateTestButton.Location = new Point(11, 335);
            UpdateTestButton.Name = "UpdateTestButton";
            UpdateTestButton.Size = new Size(297, 44);
            UpdateTestButton.TabIndex = 28;
            UpdateTestButton.Text = "Сохранить тест";
            UpdateTestButton.UseVisualStyleBackColor = true;
            UpdateTestButton.Click += UpdateTestButton_Click;
            // 
            // DeliteCharacteristicButton
            // 
            DeliteCharacteristicButton.Location = new Point(634, 94);
            DeliteCharacteristicButton.Name = "DeliteCharacteristicButton";
            DeliteCharacteristicButton.Size = new Size(223, 44);
            DeliteCharacteristicButton.TabIndex = 37;
            DeliteCharacteristicButton.Text = "Удалить характеристику";
            DeliteCharacteristicButton.UseVisualStyleBackColor = true;
            DeliteCharacteristicButton.Click += DeliteCharacteristicButton_Click;
            // 
            // UpdateTestForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(870, 395);
            Controls.Add(DeliteCharacteristicButton);
            Controls.Add(CharacteristicTextBox);
            Controls.Add(CharacteristicsListBox);
            Controls.Add(AddCharacteristicButton);
            Controls.Add(label3);
            Controls.Add(DescriptionTextBox);
            Controls.Add(NameTextBox);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(UpdateTestButton);
            Name = "UpdateTestForm";
            Text = "Редактирование теста";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox CharacteristicTextBox;
        private ListBox CharacteristicsListBox;
        private Button AddCharacteristicButton;
        private Label label3;
        private TextBox DescriptionTextBox;
        private TextBox NameTextBox;
        private Label label2;
        private Label label1;
        private Button UpdateTestButton;
        private Button DeliteCharacteristicButton;
    }
}