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
            NewClassButton = new Button();
            DeliteClassButton = new Button();
            ClassesGridView = new DataGridView();
            tabPage2 = new TabPage();
            UpdateConTestButton = new Button();
            DeliteConTestButton = new Button();
            NewConTestButton = new Button();
            ConTestsGridView = new DataGridView();
            UpdateTestButton = new Button();
            NewTestButton = new Button();
            DeliteTestButton = new Button();
            TestsGridView = new DataGridView();
            Main_tabControl.SuspendLayout();
            tabPage1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)StudentsGridView).BeginInit();
            ((System.ComponentModel.ISupportInitialize)ClassesGridView).BeginInit();
            tabPage2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)ConTestsGridView).BeginInit();
            ((System.ComponentModel.ISupportInitialize)TestsGridView).BeginInit();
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
            UpdateClassButton.BackColor = Color.White;
            UpdateClassButton.Location = new Point(6, 19);
            UpdateClassButton.Name = "UpdateClassButton";
            UpdateClassButton.Size = new Size(118, 45);
            UpdateClassButton.TabIndex = 9;
            UpdateClassButton.Text = "Изменить";
            UpdateClassButton.UseVisualStyleBackColor = false;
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
            ViewTestsButton.Click += ViewTestsButton_Click;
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
            // NewClassButton
            // 
            NewClassButton.Location = new Point(130, 19);
            NewClassButton.Name = "NewClassButton";
            NewClassButton.Size = new Size(118, 45);
            NewClassButton.TabIndex = 2;
            NewClassButton.Text = "Добавить";
            NewClassButton.UseVisualStyleBackColor = true;
            NewClassButton.Click += NewClassButton_Click;
            // 
            // DeliteClassButton
            // 
            DeliteClassButton.Location = new Point(254, 19);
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
            ClassesGridView.CellClick += ClassesGridView_CellClick;
            // 
            // tabPage2
            // 
            tabPage2.Controls.Add(UpdateConTestButton);
            tabPage2.Controls.Add(DeliteConTestButton);
            tabPage2.Controls.Add(NewConTestButton);
            tabPage2.Controls.Add(ConTestsGridView);
            tabPage2.Controls.Add(UpdateTestButton);
            tabPage2.Controls.Add(NewTestButton);
            tabPage2.Controls.Add(DeliteTestButton);
            tabPage2.Controls.Add(TestsGridView);
            tabPage2.Location = new Point(4, 29);
            tabPage2.Name = "tabPage2";
            tabPage2.Padding = new Padding(3);
            tabPage2.Size = new Size(1252, 631);
            tabPage2.TabIndex = 1;
            tabPage2.Text = "Тесты";
            tabPage2.UseVisualStyleBackColor = true;
            // 
            // UpdateConTestButton
            // 
            UpdateConTestButton.Location = new Point(615, 19);
            UpdateConTestButton.Name = "UpdateConTestButton";
            UpdateConTestButton.Size = new Size(118, 45);
            UpdateConTestButton.TabIndex = 16;
            UpdateConTestButton.Text = "Изменить";
            UpdateConTestButton.UseVisualStyleBackColor = true;
            UpdateConTestButton.Click += UpdateConTestButton_Click;
            // 
            // DeliteConTestButton
            // 
            DeliteConTestButton.Location = new Point(863, 19);
            DeliteConTestButton.Name = "DeliteConTestButton";
            DeliteConTestButton.Size = new Size(113, 45);
            DeliteConTestButton.TabIndex = 15;
            DeliteConTestButton.Text = "Удалить";
            DeliteConTestButton.UseVisualStyleBackColor = true;
            DeliteConTestButton.Click += DeliteConTestButton_Click;
            // 
            // NewConTestButton
            // 
            NewConTestButton.Location = new Point(739, 19);
            NewConTestButton.Name = "NewConTestButton";
            NewConTestButton.Size = new Size(118, 45);
            NewConTestButton.TabIndex = 14;
            NewConTestButton.Text = "Добавить";
            NewConTestButton.UseVisualStyleBackColor = true;
            NewConTestButton.Click += NewConTestButton_Click;
            // 
            // ConTestsGridView
            // 
            ConTestsGridView.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            ConTestsGridView.Location = new Point(615, 70);
            ConTestsGridView.Name = "ConTestsGridView";
            ConTestsGridView.RowHeadersWidth = 51;
            ConTestsGridView.Size = new Size(631, 555);
            ConTestsGridView.TabIndex = 13;
            // 
            // UpdateTestButton
            // 
            UpdateTestButton.Location = new Point(6, 19);
            UpdateTestButton.Name = "UpdateTestButton";
            UpdateTestButton.Size = new Size(118, 45);
            UpdateTestButton.TabIndex = 12;
            UpdateTestButton.Text = "Изменить";
            UpdateTestButton.UseVisualStyleBackColor = true;
            UpdateTestButton.Click += UpdateTestButton_Click;
            // 
            // NewTestButton
            // 
            NewTestButton.Location = new Point(130, 19);
            NewTestButton.Name = "NewTestButton";
            NewTestButton.Size = new Size(118, 45);
            NewTestButton.TabIndex = 11;
            NewTestButton.Text = "Добавить";
            NewTestButton.UseVisualStyleBackColor = true;
            NewTestButton.Click += NewTestButton_Click;
            // 
            // DeliteTestButton
            // 
            DeliteTestButton.Location = new Point(254, 19);
            DeliteTestButton.Name = "DeliteTestButton";
            DeliteTestButton.Size = new Size(113, 45);
            DeliteTestButton.TabIndex = 10;
            DeliteTestButton.Text = "Удалить";
            DeliteTestButton.UseVisualStyleBackColor = true;
            DeliteTestButton.Click += DeliteTestButton_Click;
            // 
            // TestsGridView
            // 
            TestsGridView.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            TestsGridView.Location = new Point(6, 70);
            TestsGridView.Name = "TestsGridView";
            TestsGridView.RowHeadersWidth = 51;
            TestsGridView.Size = new Size(546, 555);
            TestsGridView.TabIndex = 1;
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1275, 685);
            Controls.Add(Main_tabControl);
            Name = "MainForm";
            Text = "Diagnostics";
            Main_tabControl.ResumeLayout(false);
            tabPage1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)StudentsGridView).EndInit();
            ((System.ComponentModel.ISupportInitialize)ClassesGridView).EndInit();
            tabPage2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)ConTestsGridView).EndInit();
            ((System.ComponentModel.ISupportInitialize)TestsGridView).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private TabControl Main_tabControl;
        private TabPage tabPage1;
        private TabPage tabPage2;
        private DataGridView ClassesGridView;
        private Button DeliteClassButton;
        private Button NewClassButton;
        private DataGridView StudentsGridView;
        private Button UpdateClassButton;
        private Button ViewTestsButton;
        private Button UpdateStudentButton;
        private Button NewStudentButton;
        private Button DeliteStudentButton;
        private DataGridView TestsGridView;
        private Button UpdateTestButton;
        private Button NewTestButton;
        private Button DeliteTestButton;
        private DataGridView ConTestsGridView;
        private Button UpdateConTestButton;
        private Button DeliteConTestButton;
        private Button NewConTestButton;
    }
}