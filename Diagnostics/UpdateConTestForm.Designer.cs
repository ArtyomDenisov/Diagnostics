namespace Diagnostics
{
    partial class UpdateConTestForm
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
            AddNewConTestButton = new Button();
            dgvResults = new DataGridView();
            CommentTextBox = new TextBox();
            label3 = new Label();
            DateOfPassDateTimePicker = new DateTimePicker();
            label2 = new Label();
            label = new Label();
            label1 = new Label();
            lblTestName = new Label();
            lblClassName = new Label();
            ((System.ComponentModel.ISupportInitialize)dgvResults).BeginInit();
            SuspendLayout();
            // 
            // AddNewConTestButton
            // 
            AddNewConTestButton.Location = new Point(12, 534);
            AddNewConTestButton.Name = "AddNewConTestButton";
            AddNewConTestButton.Size = new Size(297, 44);
            AddNewConTestButton.TabIndex = 41;
            AddNewConTestButton.Text = "Сохранить результаты";
            AddNewConTestButton.UseVisualStyleBackColor = true;
            AddNewConTestButton.Click += AddNewConTestButton_Click;
            // 
            // dgvResults
            // 
            dgvResults.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvResults.Location = new Point(334, 32);
            dgvResults.Name = "dgvResults";
            dgvResults.RowHeadersWidth = 51;
            dgvResults.Size = new Size(642, 546);
            dgvResults.TabIndex = 40;
            // 
            // CommentTextBox
            // 
            CommentTextBox.Location = new Point(12, 295);
            CommentTextBox.Multiline = true;
            CommentTextBox.Name = "CommentTextBox";
            CommentTextBox.Size = new Size(297, 224);
            CommentTextBox.TabIndex = 39;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(12, 272);
            label3.Name = "label3";
            label3.Size = new Size(107, 20);
            label3.TabIndex = 38;
            label3.Text = "Комментарий";
            // 
            // DateOfPassDateTimePicker
            // 
            DateOfPassDateTimePicker.Location = new Point(12, 233);
            DateOfPassDateTimePicker.Name = "DateOfPassDateTimePicker";
            DateOfPassDateTimePicker.Size = new Size(297, 27);
            DateOfPassDateTimePicker.TabIndex = 37;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(12, 210);
            label2.Name = "label2";
            label2.Size = new Size(130, 20);
            label2.TabIndex = 36;
            label2.Text = "Дата проведения";
            // 
            // label
            // 
            label.AutoSize = true;
            label.Location = new Point(12, 73);
            label.Name = "label";
            label.Size = new Size(48, 20);
            label.TabIndex = 34;
            label.Text = "Класс";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(12, 32);
            label1.Name = "label1";
            label1.Size = new Size(38, 20);
            label1.TabIndex = 32;
            label1.Text = "Тест";
            // 
            // lblTestName
            // 
            lblTestName.AutoSize = true;
            lblTestName.Location = new Point(63, 32);
            lblTestName.Name = "lblTestName";
            lblTestName.Size = new Size(50, 20);
            lblTestName.TabIndex = 42;
            lblTestName.Text = "label4";
            // 
            // lblClassName
            // 
            lblClassName.AutoSize = true;
            lblClassName.Location = new Point(63, 73);
            lblClassName.Name = "lblClassName";
            lblClassName.Size = new Size(50, 20);
            lblClassName.TabIndex = 43;
            lblClassName.Text = "label4";
            // 
            // UpdateConTestForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(995, 593);
            Controls.Add(lblClassName);
            Controls.Add(lblTestName);
            Controls.Add(AddNewConTestButton);
            Controls.Add(dgvResults);
            Controls.Add(CommentTextBox);
            Controls.Add(label3);
            Controls.Add(DateOfPassDateTimePicker);
            Controls.Add(label2);
            Controls.Add(label);
            Controls.Add(label1);
            Name = "UpdateConTestForm";
            Text = "Редактирование проведённого теста";
            ((System.ComponentModel.ISupportInitialize)dgvResults).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button AddNewConTestButton;
        private DataGridView dgvResults;
        private TextBox CommentTextBox;
        private Label label3;
        private DateTimePicker DateOfPassDateTimePicker;
        private Label label2;
        private Label label;
        private Label label1;
        private Label lblTestName;
        private Label lblClassName;
    }
}