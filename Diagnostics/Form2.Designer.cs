namespace Diagnostics
{
    partial class MainForm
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
            Main_tabControl = new TabControl();
            tabPage1 = new TabPage();
            UpdateClassButton = new Button();
            ViewTestsButton = new Button();
            UpdateStudentButton = new Button();
            NewStudentButton = new Button();
            DeliteStudentButton = new Button();
            StudentsGridView = new DataGridView();
            ViewClassButton = new Button();
            NewClassButton = new Button();
            DeliteClassButton = new Button();
            ClassesGridView = new DataGridView();
            tabPage2 = new TabPage();
            Main_tabControl.SuspendLayout();
            tabPage1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)StudentsGridView).BeginInit();
            ((System.ComponentModel.ISupportInitialize)ClassesGridView).BeginInit();
            SuspendLayout();
            // 
            // Main_tabControl
            // 
            Main_tabControl.Controls.Add(tabPage1);
            Main_tabControl.Controls.Add(tabPage2);
            Main_tabControl.Location = new Point(12, 12);
            Main_tabControl.Name = "Main_tabControl";
            Main_tabControl.SelectedIndex = 0;
            Main_tabControl.Size = new Size(1260, 664);
            Main_tabControl.TabIndex = 0;
            // 
            // tabPage1
            // 
            tabPage1.Controls.Add(UpdateClassButton);
            tabPage1.Controls.Add(ViewTestsButton);
            tabPage1.Controls.Add(UpdateStudentButton);
            tabPage1.Controls.Add(NewStudentButton);
            tabPage1.Controls.Add(DeliteStudentButton);
            tabPage1.Controls.Add(StudentsGridView);
            tabPage1.Controls.Add(ViewClassButton);
            tabPage1.Controls.Add(NewClassButton);
            tabPage1.Controls.Add(DeliteClassButton);
            tabPage1.Controls.Add(ClassesGridView);
            tabPage1.Location = new Point(4, 29);
            tabPage1.Name = "tabPage1";
            tabPage1.Padding = new Padding(3);
            tabPage1.Size = new Size(1252, 631);
            tabPage1.TabIndex = 0;
            tabPage1.Text = "Классы";
            tabPage1.UseVisualStyleBackColor = true;
            // 
            // UpdateClassButton
            // 
            UpdateClassButton.Location = new Point(191, 19);
            UpdateClassButton.Name = "UpdateClassButton";
            UpdateClassButton.Size = new Size(118, 45);
            UpdateClassButton.TabIndex = 9;
            UpdateClassButton.Text = "Изменить";
            UpdateClassButton.UseVisualStyleBackColor = true;
            UpdateClassButton.Click += UpdateClassButton_Click;
            // 
            // ViewTestsButton
            // 
            ViewTestsButton.Location = new Point(610, 19);
            ViewTestsButton.Name = "ViewTestsButton";
            ViewTestsButton.Size = new Size(264, 45);
            ViewTestsButton.TabIndex = 8;
            ViewTestsButton.Text = "Результаты диагностик";
            ViewTestsButton.UseVisualStyleBackColor = true;
            // 
            // UpdateStudentButton
            // 
            UpdateStudentButton.Location = new Point(880, 19);
            UpdateStudentButton.Name = "UpdateStudentButton";
            UpdateStudentButton.Size = new Size(118, 45);
            UpdateStudentButton.TabIndex = 7;
            UpdateStudentButton.Text = "Изменить";
            UpdateStudentButton.UseVisualStyleBackColor = true;
            UpdateStudentButton.Click += UpdateStudentButton_Click;
            // 
            // NewStudentButton
            // 
            NewStudentButton.Location = new Point(1004, 19);
            NewStudentButton.Name = "NewStudentButton";
            NewStudentButton.Size = new Size(118, 45);
            NewStudentButton.TabIndex = 6;
            NewStudentButton.Text = "Добавить";
            NewStudentButton.UseVisualStyleBackColor = true;
            NewStudentButton.Click += NewStudentButton_Click;
            // 
            // DeliteStudentButton
            // 
            DeliteStudentButton.Location = new Point(1128, 19);
            DeliteStudentButton.Name = "DeliteStudentButton";
            DeliteStudentButton.Size = new Size(113, 45);
            DeliteStudentButton.TabIndex = 5;
            DeliteStudentButton.Text = "Удалить";
            DeliteStudentButton.UseVisualStyleBackColor = true;
            DeliteStudentButton.Click += DeliteStudentButton_Click;
            // 
            // StudentsGridView
            // 
            StudentsGridView.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            StudentsGridView.Location = new Point(610, 70);
            StudentsGridView.Name = "StudentsGridView";
            StudentsGridView.RowHeadersWidth = 51;
            StudentsGridView.Size = new Size(631, 555);
            StudentsGridView.TabIndex = 4;
            // 
            // ViewClassButton
            // 
            ViewClassButton.Location = new Point(6, 19);
            ViewClassButton.Name = "ViewClassButton";
            ViewClassButton.Size = new Size(179, 45);
            ViewClassButton.TabIndex = 3;
            ViewClassButton.Text = "Список учеников";
            ViewClassButton.UseVisualStyleBackColor = true;
            ViewClassButton.Click += ViewClassButton_Click;
            // 
            // NewClassButton
            // 
            NewClassButton.Location = new Point(315, 19);
            NewClassButton.Name = "NewClassButton";
            NewClassButton.Size = new Size(118, 45);
            NewClassButton.TabIndex = 2;
            NewClassButton.Text = "Добавить";
            NewClassButton.UseVisualStyleBackColor = true;
            NewClassButton.Click += NewClassButton_Click;
            // 
            // DeliteClassButton
            // 
            DeliteClassButton.Location = new Point(439, 19);
            DeliteClassButton.Name = "DeliteClassButton";
            DeliteClassButton.Size = new Size(113, 45);
            DeliteClassButton.TabIndex = 1;
            DeliteClassButton.Text = "Удалить";
            DeliteClassButton.UseVisualStyleBackColor = true;
            DeliteClassButton.Click += DeliteClassButton_Click;
            // 
            // ClassesGridView
            // 
            ClassesGridView.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            ClassesGridView.Location = new Point(6, 70);
            ClassesGridView.Name = "ClassesGridView";
            ClassesGridView.RowHeadersWidth = 51;
            ClassesGridView.Size = new Size(546, 555);
            ClassesGridView.TabIndex = 0;
            // 
            // tabPage2
            // 
            tabPage2.Location = new Point(4, 29);
            tabPage2.Name = "tabPage2";
            tabPage2.Padding = new Padding(3);
            tabPage2.Size = new Size(1252, 631);
            tabPage2.TabIndex = 1;
            tabPage2.Text = "Тесты";
            tabPage2.UseVisualStyleBackColor = true;
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1275, 688);
            Controls.Add(Main_tabControl);
            Name = "MainForm";
            Text = "Form2";
            Main_tabControl.ResumeLayout(false);
            tabPage1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)StudentsGridView).EndInit();
            ((System.ComponentModel.ISupportInitialize)ClassesGridView).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private TabControl Main_tabControl;
        private TabPage tabPage1;
        private TabPage tabPage2;
        private DataGridView ClassesGridView;
        private Button DeliteClassButton;
        private Button NewClassButton;
        private Button ViewClassButton;
        private DataGridView StudentsGridView;
        private Button UpdateClassButton;
        private Button ViewTestsButton;
        private Button UpdateStudentButton;
        private Button NewStudentButton;
        private Button DeliteStudentButton;
    }
}