namespace Diagnostics
{
    partial class StudentResultsForm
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
            label2 = new Label();
            label3 = new Label();
            lblFIO = new Label();
            lblBirthDate = new Label();
            lblClass = new Label();
            dgvTests = new DataGridView();
            dgvCharacteristics = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)dgvTests).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvCharacteristics).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 204);
            label1.Location = new Point(17, 15);
            label1.Name = "label1";
            label1.Size = new Size(55, 23);
            label1.TabIndex = 0;
            label1.Text = "ФИО:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 204);
            label2.Location = new Point(17, 51);
            label2.Name = "label2";
            label2.Size = new Size(62, 23);
            label2.TabIndex = 1;
            label2.Text = "Класс:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 204);
            label3.Location = new Point(17, 87);
            label3.Name = "label3";
            label3.Size = new Size(145, 23);
            label3.TabIndex = 2;
            label3.Text = "Дата рождения:";
            // 
            // lblFIO
            // 
            lblFIO.AutoSize = true;
            lblFIO.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 204);
            lblFIO.Location = new Point(78, 15);
            lblFIO.Name = "lblFIO";
            lblFIO.Size = new Size(54, 23);
            lblFIO.TabIndex = 3;
            lblFIO.Text = "lblFIO";
            // 
            // lblBirthDate
            // 
            lblBirthDate.AutoSize = true;
            lblBirthDate.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 204);
            lblBirthDate.Location = new Point(168, 87);
            lblBirthDate.Name = "lblBirthDate";
            lblBirthDate.Size = new Size(100, 23);
            lblBirthDate.TabIndex = 4;
            lblBirthDate.Text = "lblBirthDate";
            // 
            // lblClass
            // 
            lblClass.AutoSize = true;
            lblClass.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 204);
            lblClass.Location = new Point(85, 51);
            lblClass.Name = "lblClass";
            lblClass.Size = new Size(66, 23);
            lblClass.TabIndex = 5;
            lblClass.Text = "lblClass";
            // 
            // dgvTests
            // 
            dgvTests.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvTests.Location = new Point(17, 127);
            dgvTests.Name = "dgvTests";
            dgvTests.RowHeadersWidth = 51;
            dgvTests.Size = new Size(508, 547);
            dgvTests.TabIndex = 6;
            dgvTests.CellClick += dgvTests_CellClick;
            // 
            // dgvCharacteristics
            // 
            dgvCharacteristics.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvCharacteristics.Location = new Point(599, 12);
            dgvCharacteristics.Name = "dgvCharacteristics";
            dgvCharacteristics.RowHeadersWidth = 51;
            dgvCharacteristics.Size = new Size(651, 662);
            dgvCharacteristics.TabIndex = 7;
            // 
            // StudentResultsForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1262, 686);
            Controls.Add(dgvCharacteristics);
            Controls.Add(dgvTests);
            Controls.Add(lblClass);
            Controls.Add(lblBirthDate);
            Controls.Add(lblFIO);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "StudentResultsForm";
            Text = "Результаты тестов";
            ((System.ComponentModel.ISupportInitialize)dgvTests).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvCharacteristics).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private Label label3;
        private Label lblFIO;
        private Label lblBirthDate;
        private Label lblClass;
        private DataGridView dgvTests;
        private DataGridView dgvCharacteristics;
    }
}