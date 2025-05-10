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
            components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MainForm));
            Main_tabControl = new TabControl();
            tabPage1 = new TabPage();
            label2 = new Label();
            label1 = new Label();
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
            label4 = new Label();
            label3 = new Label();
            UpdateConTestButton = new Button();
            DeliteConTestButton = new Button();
            NewConTestButton = new Button();
            ConTestsGridView = new DataGridView();
            UpdateTestButton = new Button();
            NewTestButton = new Button();
            DeliteTestButton = new Button();
            TestsGridView = new DataGridView();
            imageList1 = new ImageList(components);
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
            Main_tabControl.ImageList = imageList1;
            Main_tabControl.Location = new Point(31, 72);
            Main_tabControl.Margin = new Padding(0);
            Main_tabControl.Name = "Main_tabControl";
            Main_tabControl.SelectedIndex = 0;
            Main_tabControl.Size = new Size(1383, 682);
            Main_tabControl.TabIndex = 0;
            // 
            // tabPage1
            // 
            tabPage1.BackColor = SystemColors.ButtonFace;
            tabPage1.Controls.Add(label2);
            tabPage1.Controls.Add(label1);
            tabPage1.Controls.Add(UpdateClassButton);
            tabPage1.Controls.Add(ViewTestsButton);
            tabPage1.Controls.Add(UpdateStudentButton);
            tabPage1.Controls.Add(NewStudentButton);
            tabPage1.Controls.Add(DeliteStudentButton);
            tabPage1.Controls.Add(StudentsGridView);
            tabPage1.Controls.Add(NewClassButton);
            tabPage1.Controls.Add(DeliteClassButton);
            tabPage1.Controls.Add(ClassesGridView);
            tabPage1.ImageKey = "classroom.png";
            tabPage1.Location = new Point(4, 29);
            tabPage1.Margin = new Padding(0);
            tabPage1.Name = "tabPage1";
            tabPage1.Size = new Size(1375, 649);
            tabPage1.TabIndex = 0;
            tabPage1.Text = "Классы";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Bahnschrift SemiBold", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.ForeColor = Color.FromArgb(0, 223, 130);
            label2.Location = new Point(576, 17);
            label2.Name = "label2";
            label2.Size = new Size(125, 34);
            label2.TabIndex = 11;
            label2.Text = "Ученики";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Bahnschrift SemiBold", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.FromArgb(0, 223, 130);
            label1.Location = new Point(3, 17);
            label1.Name = "label1";
            label1.Size = new Size(112, 34);
            label1.TabIndex = 10;
            label1.Text = "Классы";
            // 
            // UpdateClassButton
            // 
            UpdateClassButton.BackColor = Color.FromArgb(255, 209, 103);
            UpdateClassButton.Location = new Point(252, 6);
            UpdateClassButton.Name = "UpdateClassButton";
            UpdateClassButton.Size = new Size(125, 45);
            UpdateClassButton.TabIndex = 9;
            UpdateClassButton.Text = "Изменить";
            UpdateClassButton.UseVisualStyleBackColor = false;
            UpdateClassButton.Click += UpdateClassButton_Click;
            // 
            // ViewTestsButton
            // 
            ViewTestsButton.BackColor = Color.FromArgb(16, 138, 177);
            ViewTestsButton.Location = new Point(707, 6);
            ViewTestsButton.Name = "ViewTestsButton";
            ViewTestsButton.Size = new Size(263, 45);
            ViewTestsButton.TabIndex = 8;
            ViewTestsButton.Text = "Результаты диагностик";
            ViewTestsButton.UseVisualStyleBackColor = false;
            ViewTestsButton.Click += ViewTestsButton_Click;
            // 
            // UpdateStudentButton
            // 
            UpdateStudentButton.BackColor = Color.FromArgb(255, 209, 103);
            UpdateStudentButton.Location = new Point(1107, 6);
            UpdateStudentButton.Name = "UpdateStudentButton";
            UpdateStudentButton.Size = new Size(125, 45);
            UpdateStudentButton.TabIndex = 7;
            UpdateStudentButton.Text = "Изменить";
            UpdateStudentButton.UseVisualStyleBackColor = false;
            UpdateStudentButton.Click += UpdateStudentButton_Click;
            // 
            // NewStudentButton
            // 
            NewStudentButton.BackColor = Color.FromArgb(0, 223, 130);
            NewStudentButton.Location = new Point(976, 6);
            NewStudentButton.Name = "NewStudentButton";
            NewStudentButton.Size = new Size(125, 45);
            NewStudentButton.TabIndex = 6;
            NewStudentButton.Text = "Добавить";
            NewStudentButton.UseVisualStyleBackColor = false;
            NewStudentButton.Click += NewStudentButton_Click;
            // 
            // DeliteStudentButton
            // 
            DeliteStudentButton.BackColor = Color.FromArgb(240, 71, 112);
            DeliteStudentButton.Location = new Point(1238, 6);
            DeliteStudentButton.Name = "DeliteStudentButton";
            DeliteStudentButton.Size = new Size(125, 45);
            DeliteStudentButton.TabIndex = 5;
            DeliteStudentButton.Text = "Удалить";
            DeliteStudentButton.UseVisualStyleBackColor = false;
            DeliteStudentButton.Click += DeliteStudentButton_Click;
            // 
            // StudentsGridView
            // 
            StudentsGridView.BackgroundColor = Color.FromArgb(241, 241, 241);
            StudentsGridView.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            StudentsGridView.Location = new Point(576, 82);
            StudentsGridView.Name = "StudentsGridView";
            StudentsGridView.RowHeadersWidth = 51;
            StudentsGridView.Size = new Size(787, 506);
            StudentsGridView.TabIndex = 4;
            // 
            // NewClassButton
            // 
            NewClassButton.BackColor = Color.FromArgb(0, 223, 130);
            NewClassButton.Location = new Point(121, 6);
            NewClassButton.Name = "NewClassButton";
            NewClassButton.Size = new Size(125, 45);
            NewClassButton.TabIndex = 2;
            NewClassButton.Text = "Добавить";
            NewClassButton.UseVisualStyleBackColor = false;
            NewClassButton.Click += NewClassButton_Click;
            // 
            // DeliteClassButton
            // 
            DeliteClassButton.BackColor = Color.FromArgb(240, 71, 112);
            DeliteClassButton.Location = new Point(383, 6);
            DeliteClassButton.Name = "DeliteClassButton";
            DeliteClassButton.Size = new Size(125, 45);
            DeliteClassButton.TabIndex = 1;
            DeliteClassButton.Text = "Удалить";
            DeliteClassButton.UseVisualStyleBackColor = false;
            DeliteClassButton.Click += DeliteClassButton_Click;
            // 
            // ClassesGridView
            // 
            ClassesGridView.BackgroundColor = Color.FromArgb(241, 241, 241);
            ClassesGridView.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            ClassesGridView.Location = new Point(3, 82);
            ClassesGridView.Name = "ClassesGridView";
            ClassesGridView.RowHeadersWidth = 51;
            ClassesGridView.Size = new Size(505, 506);
            ClassesGridView.TabIndex = 0;
            ClassesGridView.CellClick += ClassesGridView_CellClick;
            // 
            // tabPage2
            // 
            tabPage2.BackColor = SystemColors.ButtonFace;
            tabPage2.Controls.Add(label4);
            tabPage2.Controls.Add(label3);
            tabPage2.Controls.Add(UpdateConTestButton);
            tabPage2.Controls.Add(DeliteConTestButton);
            tabPage2.Controls.Add(NewConTestButton);
            tabPage2.Controls.Add(ConTestsGridView);
            tabPage2.Controls.Add(UpdateTestButton);
            tabPage2.Controls.Add(NewTestButton);
            tabPage2.Controls.Add(DeliteTestButton);
            tabPage2.Controls.Add(TestsGridView);
            tabPage2.ImageKey = "test.png";
            tabPage2.Location = new Point(4, 29);
            tabPage2.Name = "tabPage2";
            tabPage2.Padding = new Padding(3);
            tabPage2.Size = new Size(1375, 649);
            tabPage2.TabIndex = 1;
            tabPage2.Text = "Тесты";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Bahnschrift SemiBold", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label4.ForeColor = Color.FromArgb(0, 223, 130);
            label4.Location = new Point(561, 17);
            label4.Name = "label4";
            label4.Size = new Size(263, 34);
            label4.TabIndex = 18;
            label4.Text = "Пройденные тесты";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Bahnschrift SemiBold", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.ForeColor = Color.FromArgb(0, 223, 130);
            label3.Location = new Point(6, 17);
            label3.Name = "label3";
            label3.Size = new Size(88, 34);
            label3.TabIndex = 17;
            label3.Text = "Тесты";
            // 
            // UpdateConTestButton
            // 
            UpdateConTestButton.BackColor = Color.FromArgb(16, 138, 177);
            UpdateConTestButton.Location = new Point(830, 6);
            UpdateConTestButton.Name = "UpdateConTestButton";
            UpdateConTestButton.Size = new Size(237, 45);
            UpdateConTestButton.TabIndex = 16;
            UpdateConTestButton.Text = "Результаты теста";
            UpdateConTestButton.UseVisualStyleBackColor = false;
            UpdateConTestButton.Click += UpdateConTestButton_Click;
            // 
            // DeliteConTestButton
            // 
            DeliteConTestButton.BackColor = Color.FromArgb(240, 71, 112);
            DeliteConTestButton.Location = new Point(1207, 6);
            DeliteConTestButton.Name = "DeliteConTestButton";
            DeliteConTestButton.Size = new Size(128, 45);
            DeliteConTestButton.TabIndex = 15;
            DeliteConTestButton.Text = "Удалить";
            DeliteConTestButton.UseVisualStyleBackColor = false;
            DeliteConTestButton.Click += DeliteConTestButton_Click;
            // 
            // NewConTestButton
            // 
            NewConTestButton.BackColor = Color.FromArgb(0, 223, 130);
            NewConTestButton.Location = new Point(1073, 6);
            NewConTestButton.Name = "NewConTestButton";
            NewConTestButton.Size = new Size(128, 45);
            NewConTestButton.TabIndex = 14;
            NewConTestButton.Text = "Добавить";
            NewConTestButton.UseVisualStyleBackColor = false;
            NewConTestButton.Click += NewConTestButton_Click;
            // 
            // ConTestsGridView
            // 
            ConTestsGridView.BackgroundColor = Color.FromArgb(241, 241, 241);
            ConTestsGridView.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            ConTestsGridView.Location = new Point(559, 81);
            ConTestsGridView.Name = "ConTestsGridView";
            ConTestsGridView.RowHeadersWidth = 51;
            ConTestsGridView.Size = new Size(776, 527);
            ConTestsGridView.TabIndex = 13;
            // 
            // UpdateTestButton
            // 
            UpdateTestButton.BackColor = Color.FromArgb(255, 209, 103);
            UpdateTestButton.Location = new Point(232, 6);
            UpdateTestButton.Name = "UpdateTestButton";
            UpdateTestButton.Size = new Size(126, 45);
            UpdateTestButton.TabIndex = 12;
            UpdateTestButton.Text = "Изменить";
            UpdateTestButton.UseVisualStyleBackColor = false;
            UpdateTestButton.Click += UpdateTestButton_Click;
            // 
            // NewTestButton
            // 
            NewTestButton.BackColor = Color.FromArgb(0, 223, 130);
            NewTestButton.Location = new Point(100, 6);
            NewTestButton.Name = "NewTestButton";
            NewTestButton.Size = new Size(126, 45);
            NewTestButton.TabIndex = 11;
            NewTestButton.Text = "Добавить";
            NewTestButton.UseVisualStyleBackColor = false;
            NewTestButton.Click += NewTestButton_Click;
            // 
            // DeliteTestButton
            // 
            DeliteTestButton.BackColor = Color.FromArgb(240, 71, 112);
            DeliteTestButton.Location = new Point(364, 6);
            DeliteTestButton.Name = "DeliteTestButton";
            DeliteTestButton.Size = new Size(128, 45);
            DeliteTestButton.TabIndex = 10;
            DeliteTestButton.Text = "Удалить";
            DeliteTestButton.UseVisualStyleBackColor = false;
            DeliteTestButton.Click += DeliteTestButton_Click;
            // 
            // TestsGridView
            // 
            TestsGridView.BackgroundColor = Color.FromArgb(241, 241, 241);
            TestsGridView.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            TestsGridView.Location = new Point(3, 81);
            TestsGridView.Name = "TestsGridView";
            TestsGridView.RowHeadersWidth = 51;
            TestsGridView.Size = new Size(489, 527);
            TestsGridView.TabIndex = 1;
            // 
            // imageList1
            // 
            imageList1.ColorDepth = ColorDepth.Depth32Bit;
            imageList1.ImageStream = (ImageListStreamer)resources.GetObject("imageList1.ImageStream");
            imageList1.TransparentColor = Color.Transparent;
            imageList1.Images.SetKeyName(0, "classroom.png");
            imageList1.Images.SetKeyName(1, "test.png");
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ButtonFace;
            ClientSize = new Size(1443, 766);
            Controls.Add(Main_tabControl);
            ForeColor = Color.Black;
            Icon = (Icon)resources.GetObject("$this.Icon");
            Name = "MainForm";
            Text = "Diagnostics";
            Load += MainForm_Load;
            Main_tabControl.ResumeLayout(false);
            tabPage1.ResumeLayout(false);
            tabPage1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)StudentsGridView).EndInit();
            ((System.ComponentModel.ISupportInitialize)ClassesGridView).EndInit();
            tabPage2.ResumeLayout(false);
            tabPage2.PerformLayout();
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
        private ImageList imageList1;
        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
    }
}