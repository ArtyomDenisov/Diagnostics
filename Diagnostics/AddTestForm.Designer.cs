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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(AddTestForm));
            DescriptionTextBox = new TextBox();
            NameTextBox = new TextBox();
            label2 = new Label();
            label1 = new Label();
            AddNewTestButton = new Button();
            label3 = new Label();
            AddCharacteristicButton = new Button();
            CraracteristicsListBox = new ListBox();
            CharacteristicTextBox = new TextBox();
            DeliteCharacteristicButton = new Button();
            sumCharacteristicCheckBox = new CheckBox();
            AddOutcomeRangeButton = new Button();
            OutcomeRangesListBox = new ListBox();
            outcomeLabelTextBox = new TextBox();
            label4 = new Label();
            label5 = new Label();
            label6 = new Label();
            minValueTextBox = new TextBox();
            maxValueTextBox = new TextBox();
            DeliteOutcomeRangeButton = new Button();
            SuspendLayout();
            // 
            // DescriptionTextBox
            // 
            DescriptionTextBox.Location = new Point(33, 165);
            DescriptionTextBox.Multiline = true;
            DescriptionTextBox.Name = "DescriptionTextBox";
            DescriptionTextBox.Size = new Size(297, 225);
            DescriptionTextBox.TabIndex = 23;
            // 
            // NameTextBox
            // 
            NameTextBox.Location = new Point(33, 103);
            NameTextBox.Name = "NameTextBox";
            NameTextBox.Size = new Size(296, 27);
            NameTextBox.TabIndex = 21;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(33, 142);
            label2.Name = "label2";
            label2.Size = new Size(79, 20);
            label2.TabIndex = 20;
            label2.Text = "Описание";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(33, 80);
            label1.Name = "label1";
            label1.Size = new Size(116, 20);
            label1.TabIndex = 19;
            label1.Text = "Название теста";
            // 
            // AddNewTestButton
            // 
            AddNewTestButton.BackColor = Color.FromArgb(0, 223, 130);
            AddNewTestButton.Location = new Point(35, 763);
            AddNewTestButton.Name = "AddNewTestButton";
            AddNewTestButton.Size = new Size(292, 44);
            AddNewTestButton.TabIndex = 18;
            AddNewTestButton.Text = "Сохранить тест";
            AddNewTestButton.UseVisualStyleBackColor = false;
            AddNewTestButton.Click += AddNewTestButton_Click;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(353, 80);
            label3.Name = "label3";
            label3.Size = new Size(120, 20);
            label3.TabIndex = 24;
            label3.Text = "Характеристики";
            // 
            // AddCharacteristicButton
            // 
            AddCharacteristicButton.BackColor = Color.FromArgb(0, 223, 130);
            AddCharacteristicButton.Location = new Point(352, 142);
            AddCharacteristicButton.Name = "AddCharacteristicButton";
            AddCharacteristicButton.Size = new Size(271, 44);
            AddCharacteristicButton.TabIndex = 25;
            AddCharacteristicButton.Text = "Добавить характеристику";
            AddCharacteristicButton.UseVisualStyleBackColor = false;
            AddCharacteristicButton.Click += AddCharacteristicButton_Click;
            // 
            // CraracteristicsListBox
            // 
            CraracteristicsListBox.FormattingEnabled = true;
            CraracteristicsListBox.Location = new Point(352, 205);
            CraracteristicsListBox.Name = "CraracteristicsListBox";
            CraracteristicsListBox.Size = new Size(526, 144);
            CraracteristicsListBox.TabIndex = 26;
            // 
            // CharacteristicTextBox
            // 
            CharacteristicTextBox.Location = new Point(353, 103);
            CharacteristicTextBox.Name = "CharacteristicTextBox";
            CharacteristicTextBox.Size = new Size(271, 27);
            CharacteristicTextBox.TabIndex = 27;
            // 
            // DeliteCharacteristicButton
            // 
            DeliteCharacteristicButton.BackColor = Color.FromArgb(240, 71, 112);
            DeliteCharacteristicButton.Location = new Point(629, 142);
            DeliteCharacteristicButton.Name = "DeliteCharacteristicButton";
            DeliteCharacteristicButton.Size = new Size(248, 44);
            DeliteCharacteristicButton.TabIndex = 38;
            DeliteCharacteristicButton.Text = "Удалить характеристику";
            DeliteCharacteristicButton.UseVisualStyleBackColor = false;
            DeliteCharacteristicButton.Click += DeliteCharacteristicButton_Click;
            // 
            // sumCharacteristicCheckBox
            // 
            sumCharacteristicCheckBox.AutoSize = true;
            sumCharacteristicCheckBox.Location = new Point(353, 366);
            sumCharacteristicCheckBox.Name = "sumCharacteristicCheckBox";
            sumCharacteristicCheckBox.Size = new Size(271, 24);
            sumCharacteristicCheckBox.TabIndex = 39;
            sumCharacteristicCheckBox.Text = "Добавить характеристику \"Сумма\"";
            sumCharacteristicCheckBox.UseVisualStyleBackColor = true;
            // 
            // AddOutcomeRangeButton
            // 
            AddOutcomeRangeButton.BackColor = Color.FromArgb(0, 223, 130);
            AddOutcomeRangeButton.Location = new Point(33, 621);
            AddOutcomeRangeButton.Name = "AddOutcomeRangeButton";
            AddOutcomeRangeButton.Size = new Size(296, 44);
            AddOutcomeRangeButton.TabIndex = 41;
            AddOutcomeRangeButton.Text = "Добавить категорию";
            AddOutcomeRangeButton.UseVisualStyleBackColor = false;
            AddOutcomeRangeButton.Click += AddOutcomeRangeButton_Click;
            // 
            // OutcomeRangesListBox
            // 
            OutcomeRangesListBox.FormattingEnabled = true;
            OutcomeRangesListBox.Location = new Point(352, 431);
            OutcomeRangesListBox.Name = "OutcomeRangesListBox";
            OutcomeRangesListBox.Size = new Size(525, 304);
            OutcomeRangesListBox.TabIndex = 42;
            // 
            // outcomeLabelTextBox
            // 
            outcomeLabelTextBox.Location = new Point(33, 443);
            outcomeLabelTextBox.Name = "outcomeLabelTextBox";
            outcomeLabelTextBox.Size = new Size(296, 27);
            outcomeLabelTextBox.TabIndex = 43;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(33, 420);
            label4.Name = "label4";
            label4.Size = new Size(81, 20);
            label4.TabIndex = 44;
            label4.Text = "Категория";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(33, 484);
            label5.Name = "label5";
            label5.Size = new Size(180, 20);
            label5.TabIndex = 45;
            label5.Text = "Минимальное значение";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(35, 551);
            label6.Name = "label6";
            label6.Size = new Size(184, 20);
            label6.TabIndex = 46;
            label6.Text = "Максимальное значение";
            // 
            // minValueTextBox
            // 
            minValueTextBox.Location = new Point(33, 507);
            minValueTextBox.Name = "minValueTextBox";
            minValueTextBox.Size = new Size(296, 27);
            minValueTextBox.TabIndex = 47;
            // 
            // maxValueTextBox
            // 
            maxValueTextBox.Location = new Point(33, 578);
            maxValueTextBox.Name = "maxValueTextBox";
            maxValueTextBox.Size = new Size(296, 27);
            maxValueTextBox.TabIndex = 48;
            // 
            // DeliteOutcomeRangeButton
            // 
            DeliteOutcomeRangeButton.BackColor = Color.FromArgb(240, 71, 112);
            DeliteOutcomeRangeButton.Location = new Point(33, 671);
            DeliteOutcomeRangeButton.Name = "DeliteOutcomeRangeButton";
            DeliteOutcomeRangeButton.Size = new Size(294, 44);
            DeliteOutcomeRangeButton.TabIndex = 49;
            DeliteOutcomeRangeButton.Text = "Удалить категорию";
            DeliteOutcomeRangeButton.UseVisualStyleBackColor = false;
            DeliteOutcomeRangeButton.Click += DeliteOutcomeRangeButton_Click;
            // 
            // AddTestForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(241, 247, 247);
            ClientSize = new Size(929, 819);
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
            Controls.Add(CraracteristicsListBox);
            Controls.Add(AddCharacteristicButton);
            Controls.Add(label3);
            Controls.Add(DescriptionTextBox);
            Controls.Add(NameTextBox);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(AddNewTestButton);
            Icon = (Icon)resources.GetObject("$this.Icon");
            Name = "AddTestForm";
            Text = "Создание теста";
            Load += AddTestForm_Load;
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
        private Button DeliteCharacteristicButton;
        private CheckBox sumCharacteristicCheckBox;
        private Button AddOutcomeRangeButton;
        private ListBox OutcomeRangesListBox;
        private TextBox outcomeLabelTextBox;
        private Label label4;
        private Label label5;
        private Label label6;
        private TextBox minValueTextBox;
        private TextBox maxValueTextBox;
        private Button DeliteOutcomeRangeButton;
    }
}