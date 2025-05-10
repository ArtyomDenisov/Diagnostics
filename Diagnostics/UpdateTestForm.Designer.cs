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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(UpdateTestForm));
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
            sumCharacteristicCheckBox = new CheckBox();
            DeliteOutcomeRangeButton = new Button();
            maxValueTextBox = new TextBox();
            minValueTextBox = new TextBox();
            label6 = new Label();
            label5 = new Label();
            label4 = new Label();
            outcomeLabelTextBox = new TextBox();
            OutcomeRangesListBox = new ListBox();
            AddOutcomeRangeButton = new Button();
            SuspendLayout();
            // 
            // CharacteristicTextBox
            // 
            CharacteristicTextBox.Location = new Point(350, 100);
            CharacteristicTextBox.Name = "CharacteristicTextBox";
            CharacteristicTextBox.Size = new Size(305, 27);
            CharacteristicTextBox.TabIndex = 36;
            // 
            // CharacteristicsListBox
            // 
            CharacteristicsListBox.FormattingEnabled = true;
            CharacteristicsListBox.Location = new Point(349, 202);
            CharacteristicsListBox.Name = "CharacteristicsListBox";
            CharacteristicsListBox.Size = new Size(601, 144);
            CharacteristicsListBox.TabIndex = 35;
            // 
            // AddCharacteristicButton
            // 
            AddCharacteristicButton.BackColor = Color.FromArgb(0, 223, 130);
            AddCharacteristicButton.Location = new Point(350, 139);
            AddCharacteristicButton.Name = "AddCharacteristicButton";
            AddCharacteristicButton.Size = new Size(305, 44);
            AddCharacteristicButton.TabIndex = 34;
            AddCharacteristicButton.Text = "Добавить характеристику";
            AddCharacteristicButton.UseVisualStyleBackColor = false;
            AddCharacteristicButton.Click += AddCharacteristicButton_Click;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(350, 77);
            label3.Name = "label3";
            label3.Size = new Size(120, 20);
            label3.TabIndex = 33;
            label3.Text = "Характеристики";
            // 
            // DescriptionTextBox
            // 
            DescriptionTextBox.Location = new Point(30, 162);
            DescriptionTextBox.Multiline = true;
            DescriptionTextBox.Name = "DescriptionTextBox";
            DescriptionTextBox.Size = new Size(297, 224);
            DescriptionTextBox.TabIndex = 32;
            // 
            // NameTextBox
            // 
            NameTextBox.Location = new Point(30, 100);
            NameTextBox.Name = "NameTextBox";
            NameTextBox.Size = new Size(296, 27);
            NameTextBox.TabIndex = 31;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(30, 139);
            label2.Name = "label2";
            label2.Size = new Size(79, 20);
            label2.TabIndex = 30;
            label2.Text = "Описание";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(30, 77);
            label1.Name = "label1";
            label1.Size = new Size(116, 20);
            label1.TabIndex = 29;
            label1.Text = "Название теста";
            // 
            // UpdateTestButton
            // 
            UpdateTestButton.BackColor = Color.FromArgb(255, 209, 103);
            UpdateTestButton.Location = new Point(30, 743);
            UpdateTestButton.Name = "UpdateTestButton";
            UpdateTestButton.Size = new Size(296, 44);
            UpdateTestButton.TabIndex = 28;
            UpdateTestButton.Text = "Сохранить тест";
            UpdateTestButton.UseVisualStyleBackColor = false;
            UpdateTestButton.Click += UpdateTestButton_Click;
            // 
            // DeliteCharacteristicButton
            // 
            DeliteCharacteristicButton.BackColor = Color.FromArgb(240, 71, 112);
            DeliteCharacteristicButton.Location = new Point(661, 139);
            DeliteCharacteristicButton.Name = "DeliteCharacteristicButton";
            DeliteCharacteristicButton.Size = new Size(289, 44);
            DeliteCharacteristicButton.TabIndex = 37;
            DeliteCharacteristicButton.Text = "Удалить характеристику";
            DeliteCharacteristicButton.UseVisualStyleBackColor = false;
            DeliteCharacteristicButton.Click += DeliteCharacteristicButton_Click;
            // 
            // sumCharacteristicCheckBox
            // 
            sumCharacteristicCheckBox.AutoSize = true;
            sumCharacteristicCheckBox.Location = new Point(350, 362);
            sumCharacteristicCheckBox.Name = "sumCharacteristicCheckBox";
            sumCharacteristicCheckBox.Size = new Size(271, 24);
            sumCharacteristicCheckBox.TabIndex = 40;
            sumCharacteristicCheckBox.Text = "Добавить характеристику \"Сумма\"";
            sumCharacteristicCheckBox.UseVisualStyleBackColor = true;
            sumCharacteristicCheckBox.CheckedChanged += SumCharacteristicCheckBox_CheckedChanged;
            // 
            // DeliteOutcomeRangeButton
            // 
            DeliteOutcomeRangeButton.BackColor = Color.FromArgb(240, 71, 112);
            DeliteOutcomeRangeButton.Location = new Point(30, 657);
            DeliteOutcomeRangeButton.Name = "DeliteOutcomeRangeButton";
            DeliteOutcomeRangeButton.Size = new Size(297, 44);
            DeliteOutcomeRangeButton.TabIndex = 58;
            DeliteOutcomeRangeButton.Text = "Удалить категорию";
            DeliteOutcomeRangeButton.UseVisualStyleBackColor = false;
            DeliteOutcomeRangeButton.Click += DeliteOutcomeRangeButton_Click;
            // 
            // maxValueTextBox
            // 
            maxValueTextBox.Location = new Point(30, 564);
            maxValueTextBox.Name = "maxValueTextBox";
            maxValueTextBox.Size = new Size(296, 27);
            maxValueTextBox.TabIndex = 57;
            // 
            // minValueTextBox
            // 
            minValueTextBox.Location = new Point(30, 493);
            minValueTextBox.Name = "minValueTextBox";
            minValueTextBox.Size = new Size(296, 27);
            minValueTextBox.TabIndex = 56;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(32, 537);
            label6.Name = "label6";
            label6.Size = new Size(184, 20);
            label6.TabIndex = 55;
            label6.Text = "Максимальное значение";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(30, 470);
            label5.Name = "label5";
            label5.Size = new Size(180, 20);
            label5.TabIndex = 54;
            label5.Text = "Минимальное значение";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(30, 406);
            label4.Name = "label4";
            label4.Size = new Size(81, 20);
            label4.TabIndex = 53;
            label4.Text = "Категория";
            // 
            // outcomeLabelTextBox
            // 
            outcomeLabelTextBox.Location = new Point(30, 429);
            outcomeLabelTextBox.Name = "outcomeLabelTextBox";
            outcomeLabelTextBox.Size = new Size(296, 27);
            outcomeLabelTextBox.TabIndex = 52;
            // 
            // OutcomeRangesListBox
            // 
            OutcomeRangesListBox.FormattingEnabled = true;
            OutcomeRangesListBox.Location = new Point(349, 417);
            OutcomeRangesListBox.Name = "OutcomeRangesListBox";
            OutcomeRangesListBox.Size = new Size(601, 304);
            OutcomeRangesListBox.TabIndex = 51;
            // 
            // AddOutcomeRangeButton
            // 
            AddOutcomeRangeButton.BackColor = Color.FromArgb(0, 223, 130);
            AddOutcomeRangeButton.Location = new Point(30, 607);
            AddOutcomeRangeButton.Name = "AddOutcomeRangeButton";
            AddOutcomeRangeButton.Size = new Size(297, 44);
            AddOutcomeRangeButton.TabIndex = 50;
            AddOutcomeRangeButton.Text = "Добавить категорию";
            AddOutcomeRangeButton.UseVisualStyleBackColor = false;
            AddOutcomeRangeButton.Click += AddOutcomeRangeButton_Click;
            // 
            // UpdateTestForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(241, 247, 247);
            ClientSize = new Size(990, 799);
            Controls.Add(DeliteOutcomeRangeButton);
            Controls.Add(maxValueTextBox);
            Controls.Add(minValueTextBox);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(outcomeLabelTextBox);
            Controls.Add(OutcomeRangesListBox);
            Controls.Add(AddOutcomeRangeButton);
            Controls.Add(sumCharacteristicCheckBox);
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
            Icon = (Icon)resources.GetObject("$this.Icon");
            Name = "UpdateTestForm";
            Text = "Редактирование теста";
            Load += UpdateTestForm_Load;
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
        private CheckBox sumCharacteristicCheckBox;
        private Button DeliteOutcomeRangeButton;
        private TextBox maxValueTextBox;
        private TextBox minValueTextBox;
        private Label label6;
        private Label label5;
        private Label label4;
        private TextBox outcomeLabelTextBox;
        private ListBox OutcomeRangesListBox;
        private Button AddOutcomeRangeButton;
    }
}