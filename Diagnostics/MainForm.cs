using Npgsql;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.ToolTip;

namespace Diagnostics
{
    public partial class MainForm : Form
    {
        private Panel titleBar;
        private Button closeButton;
        private Button minimizeButton;
        private PictureBox appIcon;
        private Label titleLabel;
        private Point lastPoint;

        string connString = "Server=localhost;Port=5432;Database=Diagnostics;UserId=postgres;Password=PastFutur27;";

        public MainForm()
        {
            InitializeComponent();
            this.FormBorderStyle = FormBorderStyle.None;
            this.ControlBox = false;

            // Верхняя панель
            titleBar = new Panel
            {
                BackColor = Color.FromArgb(111, 125, 125),
                Height = 60,
                Dock = DockStyle.Top
            };
            this.Controls.Add(titleBar);

            // Иконка приложения
            appIcon = new PictureBox
            {
                Image = new Bitmap(Image.FromFile(Path.Combine(Application.StartupPath, "Resources", "class.png")), new Size(48, 48)),
                Size = new Size(48, 48),
                SizeMode = PictureBoxSizeMode.StretchImage,
                Location = new Point(5, 5) // Отступ от левого края
            };
            titleBar.Controls.Add(appIcon);

            // Текст рядом с иконкой
            titleLabel = new Label
            {
                Font = new Font("Bahnschrift", 14, FontStyle.Regular),
                Text = "Педагогические диагностики",
                ForeColor = Color.White,
                Location = new Point(60, 14),
                AutoSize = true
            };
            titleBar.Controls.Add(titleLabel);

            // Кнопка сворачивания
            minimizeButton = new Button
            {
                Size = new Size(60, 60),
                Dock = DockStyle.Right,
                FlatStyle = FlatStyle.Flat,
            };
            minimizeButton.FlatAppearance.BorderSize = 0;
            minimizeButton.Image = new Bitmap(Image.FromFile(Path.Combine(Application.StartupPath, "Resources", "minimize.png")), new Size(16, 16));
            minimizeButton.ImageAlign = ContentAlignment.MiddleCenter;
            minimizeButton.Click += (s, e) => this.WindowState = FormWindowState.Minimized;
            titleBar.Controls.Add(minimizeButton);

            // Кнопка закрытия
            closeButton = new Button
            {
                Size = new Size(60, 60),
                Dock = DockStyle.Right,
                FlatStyle = FlatStyle.Flat,
            };
            closeButton.FlatAppearance.BorderSize = 0;
            closeButton.Image = new Bitmap(Image.FromFile(Path.Combine(Application.StartupPath, "Resources", "close.png")), new Size(16, 16));
            closeButton.ImageAlign = ContentAlignment.MiddleCenter;
            closeButton.Click += (s, e) => this.Close();
            titleBar.Controls.Add(closeButton);

            // Перемещение окна
            titleBar.MouseDown += TitleBar_MouseDown;
            titleBar.MouseMove += TitleBar_MouseMove;

            Main_tabControl.ImageList = new ImageList();
            Main_tabControl.ImageList.ImageSize = new Size(32, 32);
            Main_tabControl.ImageList.Images.Add("classroom", Image.FromFile(Path.Combine(Application.StartupPath, "Resources", "classroom.png")));
            Main_tabControl.ImageList.Images.Add("test", Image.FromFile(Path.Combine(Application.StartupPath, "Resources", "test.png")));

            tabPage1.ImageIndex = 0;
            tabPage2.ImageIndex = 1;

            this.Font = new Font("Bahnschrift", 12, FontStyle.Regular);

            var conn = new NpgsqlConnection(connString);
            conn.Open();

            var query1 = "SELECT * FROM \"Classes\" WHERE \"isActive\" = TRUE ORDER BY \"ClassNum\"";
            var command1 = new NpgsqlCommand(query1, conn);
            var adapter1 = new NpgsqlDataAdapter(command1);
            var dataSet = new DataSet();
            adapter1.Fill(dataSet, "Classes");
            ClassesGridView.DataSource = dataSet.Tables["Classes"];
            CustomizeClassesGridView();

            query1 = "SELECT * FROM \"Tests\" WHERE \"isActive\" = TRUE";
            command1 = new NpgsqlCommand(query1, conn);
            adapter1 = new NpgsqlDataAdapter(command1);
            dataSet = new DataSet();
            adapter1.Fill(dataSet, "Tests");
            TestsGridView.DataSource = dataSet.Tables["Tests"];
            CustomizeTestsGridView();

            query1 = "SELECT ct.*,c.\"ClassNum\",t.\"TestName\" FROM \"ConductedTests\" ct JOIN \"Classes\" c ON ct.\"ClassID\" = c.\"ClassID\" JOIN \"Tests\" t ON ct.\"TestID\" = t.\"TestID\"";
            command1 = new NpgsqlCommand(query1, conn);
            adapter1 = new NpgsqlDataAdapter(command1);
            dataSet = new DataSet();
            adapter1.Fill(dataSet, "ConductedTests");
            ConTestsGridView.DataSource = dataSet.Tables["ConductedTests"];
            CustomizeConTestsGridView();
        }

        private void TitleBar_MouseDown(object sender, MouseEventArgs e)
        {
            lastPoint = new Point(e.X, e.Y);
        }

        private void TitleBar_MouseMove(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                this.Left += e.X - lastPoint.X;
                this.Top += e.Y - lastPoint.Y;
            }
        }

        //Вкладки
        private void StyleTabControl(TabControl tabControl)
        {
            tabControl.Appearance = TabAppearance.FlatButtons;
            tabControl.SizeMode = TabSizeMode.Fixed;
            tabControl.ItemSize = new Size(160, 60);
            tabControl.DrawMode = TabDrawMode.OwnerDrawFixed;

            tabControl.DrawItem += (sender, e) =>
            {
                var g = e.Graphics;
                var tabPage = tabControl.TabPages[e.Index];
                var rect = tabControl.GetTabRect(e.Index);
                bool isSelected = (tabControl.SelectedIndex == e.Index);

                using (Brush bgBrush = new SolidBrush(isSelected ? Color.FromArgb(0, 223, 130) : Color.White))
                {
                    g.FillRectangle(bgBrush, rect);
                }

                int imageIndex = tabPage.ImageIndex;
                Image icon = null;
                if (tabControl.ImageList != null && imageIndex >= 0 && imageIndex < tabControl.ImageList.Images.Count)
                {
                    icon = tabControl.ImageList.Images[imageIndex];
                }

                int iconSize = 32;
                int padding = 8;

                int iconX = rect.X + padding;
                int iconY = rect.Y + (rect.Height - iconSize) / 2;

                int textX = iconX + iconSize + padding;

                if (icon != null)
                {
                    g.DrawImage(icon, new Rectangle(iconX, iconY, iconSize, iconSize));
                }

                using (Brush textBrush = new SolidBrush(isSelected ? Color.White : Color.Black))
                using (StringFormat sf = new StringFormat { LineAlignment = StringAlignment.Center })
                {
                    Rectangle textRect = new Rectangle(textX, rect.Y, rect.Width - (textX - rect.X), rect.Height);
                    g.DrawString(tabPage.Text, new Font("Segoe UI", 14, FontStyle.Bold), textBrush, textRect, sf);
                }
            };
        }

        //Кнопки
        private void ApplyButtonStyle(Control parent)
        {
            foreach (Control ctrl in parent.Controls)
            {
                if (ctrl is Button btn)
                {
                    btn.FlatStyle = FlatStyle.Flat;
                    btn.FlatAppearance.BorderSize = 0;
                    btn.ForeColor = Color.White;
                    btn.Font = new Font("Bahnschrift", 12, FontStyle.Bold);
                    btn.Cursor = Cursors.Hand;
                    btn.FlatAppearance.MouseOverBackColor = Color.FromArgb(65, 65, 65); // Серый при наведении
                    btn.FlatAppearance.MouseDownBackColor = Color.FromArgb(85, 85, 85); // Серый при нажатии
                }

                if (ctrl.HasChildren)
                {
                    ApplyButtonStyle(ctrl);
                }
            }
        }

        private void CustomizeClassesGridView()
        {
            if (ClassesGridView.Columns.Count > 0)
            {
                ClassesGridView.Columns[0].Visible = false;
            }

            if (ClassesGridView.Columns["isActive"] != null)
            {
                ClassesGridView.Columns["isActive"].Visible = false;
            }

            if (ClassesGridView.Columns["ClassNum"] != null)
                ClassesGridView.Columns["ClassNum"].HeaderText = "Номер класса";

            if (ClassesGridView.Columns["Year"] != null)
                ClassesGridView.Columns["Year"].HeaderText = "Год";

            ClassesGridView.AllowUserToAddRows = false;

            // Растягиваем столбцы и строки на всё поле
            ClassesGridView.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            //ClassesGridView.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
            ClassesGridView.RowTemplate.Height = 50;
            ClassesGridView.CellBorderStyle = DataGridViewCellBorderStyle.None; // Убирает границы ячеек
            ClassesGridView.AdvancedColumnHeadersBorderStyle.All = DataGridViewAdvancedCellBorderStyle.None; // Убирает границы заголовков

            ClassesGridView.BorderStyle = BorderStyle.None;  // Убираем рамку
            ClassesGridView.BackgroundColor = Color.FromArgb(240, 240, 240);   // Фон таблицы
            ClassesGridView.DefaultCellStyle.BackColor = Color.FromArgb(161, 204, 174);
            ClassesGridView.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(240, 240, 240);
            ClassesGridView.DefaultCellStyle.ForeColor = Color.Black;
            ClassesGridView.DefaultCellStyle.Font = new Font("Bahnschrift", 14);
            ClassesGridView.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
            ClassesGridView.DefaultCellStyle.Padding = new Padding(10, 0, 0, 0); // отступ слева

            ClassesGridView.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(240, 240, 240);
            ClassesGridView.ColumnHeadersDefaultCellStyle.ForeColor = Color.Black;
            ClassesGridView.ColumnHeadersDefaultCellStyle.Font = new Font("Bahnschrift", 14, FontStyle.Bold);

            ClassesGridView.EnableHeadersVisualStyles = false;
            ClassesGridView.RowHeadersVisible = false;  // Убираем левый заголовок строк
            ClassesGridView.AllowUserToResizeRows = false;

            ClassesGridView.GridColor = Color.Gainsboro; // Тонкие линии сетки
            ClassesGridView.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;

            ClassesGridView.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            ClassesGridView.DefaultCellStyle.SelectionBackColor = Color.FromArgb(0, 223, 130);
            ClassesGridView.DefaultCellStyle.SelectionForeColor = Color.White;

            // Убираем выделение заголовков столбцов при выборе ячейки
            ClassesGridView.ColumnHeadersDefaultCellStyle.SelectionBackColor = ClassesGridView.ColumnHeadersDefaultCellStyle.BackColor;
            ClassesGridView.ColumnHeadersDefaultCellStyle.SelectionForeColor = ClassesGridView.ColumnHeadersDefaultCellStyle.ForeColor;

            // Убираем возможность сортировки для всех столбцов (если нужно)
            foreach (DataGridViewColumn column in ClassesGridView.Columns)
            {
                column.SortMode = DataGridViewColumnSortMode.NotSortable;
            }
        }

        private void CustomizeStudentsGridView()
        {
            // Растягиваем столбцы и строки на всё поле
            StudentsGridView.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            //StudentsGridView.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
            StudentsGridView.RowTemplate.Height = 50;
            StudentsGridView.CellBorderStyle = DataGridViewCellBorderStyle.None; // Убирает границы ячеек
            StudentsGridView.AdvancedColumnHeadersBorderStyle.All = DataGridViewAdvancedCellBorderStyle.None; // Убирает границы заголовков

            StudentsGridView.BorderStyle = BorderStyle.None;  // Убираем рамку
            StudentsGridView.BackgroundColor = Color.FromArgb(240, 240, 240);   // Фон таблицы
            StudentsGridView.DefaultCellStyle.BackColor = Color.FromArgb(161, 204, 174);
            StudentsGridView.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(240, 240, 240);
            StudentsGridView.DefaultCellStyle.ForeColor = Color.Black;
            StudentsGridView.DefaultCellStyle.Font = new Font("Bahnschrift", 14);
            StudentsGridView.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
            StudentsGridView.DefaultCellStyle.Padding = new Padding(10, 0, 0, 0); // отступ слева

            StudentsGridView.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(240, 240, 240);
            StudentsGridView.ColumnHeadersDefaultCellStyle.ForeColor = Color.Black;
            StudentsGridView.ColumnHeadersDefaultCellStyle.Font = new Font("Bahnschrift", 14, FontStyle.Bold);

            StudentsGridView.EnableHeadersVisualStyles = false;
            StudentsGridView.RowHeadersVisible = false;  // Убираем левый заголовок строк
            StudentsGridView.AllowUserToResizeRows = false;

            StudentsGridView.GridColor = Color.Gainsboro; // Тонкие линии сетки
            StudentsGridView.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;

            StudentsGridView.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            StudentsGridView.DefaultCellStyle.SelectionBackColor = Color.FromArgb(0, 223, 130);
            StudentsGridView.DefaultCellStyle.SelectionForeColor = Color.White;

            // Убираем выделение заголовков столбцов при выборе ячейки
            StudentsGridView.ColumnHeadersDefaultCellStyle.SelectionBackColor = StudentsGridView.ColumnHeadersDefaultCellStyle.BackColor;
            StudentsGridView.ColumnHeadersDefaultCellStyle.SelectionForeColor = StudentsGridView.ColumnHeadersDefaultCellStyle.ForeColor;

            // Убираем возможность сортировки для всех столбцов (если нужно)
            foreach (DataGridViewColumn column in StudentsGridView.Columns)
            {
                column.SortMode = DataGridViewColumnSortMode.NotSortable;
            }

        }

        private void CustomizeTestsGridView()
        {
            if (TestsGridView.Columns.Count > 0)
            {
                TestsGridView.Columns[0].Visible = false;
            }

            if (TestsGridView.Columns["isActive"] != null)
            {
                TestsGridView.Columns["isActive"].Visible = false;
            }

            if (TestsGridView.Columns["TestName"] != null)
                TestsGridView.Columns["TestName"].HeaderText = "Название теста";

            if (TestsGridView.Columns["TestDescription"] != null)
                TestsGridView.Columns["TestDescription"].HeaderText = "Описание";

            TestsGridView.AllowUserToAddRows = false;

            // Растягиваем столбцы и строки на всё поле
            TestsGridView.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            //TestsGridView.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
            TestsGridView.RowTemplate.Height = 50;
            TestsGridView.CellBorderStyle = DataGridViewCellBorderStyle.None; // Убирает границы ячеек
            TestsGridView.AdvancedColumnHeadersBorderStyle.All = DataGridViewAdvancedCellBorderStyle.None; // Убирает границы заголовков

            TestsGridView.BorderStyle = BorderStyle.None;  // Убираем рамку
            TestsGridView.BackgroundColor = Color.FromArgb(240, 240, 240);   // Фон таблицы
            TestsGridView.DefaultCellStyle.BackColor = Color.FromArgb(161, 204, 174);
            TestsGridView.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(240, 240, 240);
            TestsGridView.DefaultCellStyle.ForeColor = Color.Black;
            TestsGridView.DefaultCellStyle.Font = new Font("Bahnschrift", 14);
            TestsGridView.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
            TestsGridView.DefaultCellStyle.Padding = new Padding(10, 0, 0, 0); // отступ слева

            TestsGridView.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(240, 240, 240);
            TestsGridView.ColumnHeadersDefaultCellStyle.ForeColor = Color.Black;
            TestsGridView.ColumnHeadersDefaultCellStyle.Font = new Font("Bahnschrift", 14, FontStyle.Bold);

            TestsGridView.EnableHeadersVisualStyles = false;
            TestsGridView.RowHeadersVisible = false;  // Убираем левый заголовок строк
            TestsGridView.AllowUserToResizeRows = false;

            TestsGridView.GridColor = Color.Gainsboro; // Тонкие линии сетки
            TestsGridView.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;

            TestsGridView.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            TestsGridView.DefaultCellStyle.SelectionBackColor = Color.FromArgb(0, 223, 130);
            TestsGridView.DefaultCellStyle.SelectionForeColor = Color.White;

            // Убираем выделение заголовков столбцов при выборе ячейки
            TestsGridView.ColumnHeadersDefaultCellStyle.SelectionBackColor = TestsGridView.ColumnHeadersDefaultCellStyle.BackColor;
            TestsGridView.ColumnHeadersDefaultCellStyle.SelectionForeColor = TestsGridView.ColumnHeadersDefaultCellStyle.ForeColor;

            // Убираем возможность сортировки для всех столбцов (если нужно)
            foreach (DataGridViewColumn column in TestsGridView.Columns)
            {
                column.SortMode = DataGridViewColumnSortMode.NotSortable;
            }
        }

        private void CustomizeConTestsGridView()
        {
            if (ConTestsGridView.Columns.Count > 0)
            {
                ConTestsGridView.Columns[0].Visible = false;
            }

            if (ConTestsGridView.Columns["DateOfPass"] != null)
                ConTestsGridView.Columns["DateOfPass"].HeaderText = "Дата проведения";

            if (ConTestsGridView.Columns["Comment"] != null)
                ConTestsGridView.Columns["Comment"].HeaderText = "Комментарий";

            if (ConTestsGridView.Columns["TestName"] != null)
            {
                ConTestsGridView.Columns["TestName"].HeaderText = "Название теста";
                ConTestsGridView.Columns["TestName"].DisplayIndex = 0;
            }

            if (ConTestsGridView.Columns["ClassNum"] != null)
            {
                ConTestsGridView.Columns["ClassNum"].HeaderText = "Номер класса";
                ConTestsGridView.Columns["ClassNum"].DisplayIndex = 1;
            }

            if (ConTestsGridView.Columns["ClassID"] != null)
            {
                ConTestsGridView.Columns["ClassID"].Visible = false;
            }

            if (ConTestsGridView.Columns["TestID"] != null)
            {
                ConTestsGridView.Columns["TestID"].Visible = false;
            }

            ConTestsGridView.AllowUserToAddRows = false;

            // Растягиваем столбцы и строки на всё поле
            ConTestsGridView.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            //ConTestsGridView.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
            ConTestsGridView.RowTemplate.Height = 50;
            ConTestsGridView.CellBorderStyle = DataGridViewCellBorderStyle.None; // Убирает границы ячеек
            ConTestsGridView.AdvancedColumnHeadersBorderStyle.All = DataGridViewAdvancedCellBorderStyle.None; // Убирает границы заголовков

            ConTestsGridView.BorderStyle = BorderStyle.None;  // Убираем рамку
            ConTestsGridView.BackgroundColor = Color.FromArgb(240, 240, 240);   // Фон таблицы
            ConTestsGridView.DefaultCellStyle.BackColor = Color.FromArgb(161, 204, 174);
            ConTestsGridView.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(240, 240, 240);
            ConTestsGridView.DefaultCellStyle.ForeColor = Color.Black;
            ConTestsGridView.DefaultCellStyle.Font = new Font("Bahnschrift", 14);
            ConTestsGridView.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
            ConTestsGridView.DefaultCellStyle.Padding = new Padding(10, 0, 0, 0); // отступ слева

            ConTestsGridView.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(240, 240, 240);
            ConTestsGridView.ColumnHeadersDefaultCellStyle.ForeColor = Color.Black;
            ConTestsGridView.ColumnHeadersDefaultCellStyle.Font = new Font("Bahnschrift", 14, FontStyle.Bold);

            ConTestsGridView.EnableHeadersVisualStyles = false;
            ConTestsGridView.RowHeadersVisible = false;  // Убираем левый заголовок строк
            ConTestsGridView.AllowUserToResizeRows = false;

            ConTestsGridView.GridColor = Color.Gainsboro; // Тонкие линии сетки
            ConTestsGridView.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;

            ConTestsGridView.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            ConTestsGridView.DefaultCellStyle.SelectionBackColor = Color.FromArgb(0, 223, 130);
            ConTestsGridView.DefaultCellStyle.SelectionForeColor = Color.White;

            // Убираем выделение заголовков столбцов при выборе ячейки
            ConTestsGridView.ColumnHeadersDefaultCellStyle.SelectionBackColor = ConTestsGridView.ColumnHeadersDefaultCellStyle.BackColor;
            ConTestsGridView.ColumnHeadersDefaultCellStyle.SelectionForeColor = ConTestsGridView.ColumnHeadersDefaultCellStyle.ForeColor;

            // Убираем возможность сортировки для всех столбцов (если нужно)
            foreach (DataGridViewColumn column in ConTestsGridView.Columns)
            {
                column.SortMode = DataGridViewColumnSortMode.NotSortable;
            }
        }

        //Удаление Класса
        private void DeliteClassButton_Click(object sender, EventArgs e)
        {
            // Проверяем, что есть выделенная строка
            if (ClassesGridView.SelectedRows.Count > 0)
            {
                var selectedRow = ClassesGridView.SelectedRows[0];
                var classId = selectedRow.Cells["ClassID"].Value;
                using (var conn = new NpgsqlConnection(connString))
                {
                    try
                    {
                        var result = MessageBox.Show("Вы уверены, что хотите удалить выбранный класс?", "Подтверждение удаления", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
                        if (result == DialogResult.Yes)
                        {
                            conn.Open();

                            using (var command = new NpgsqlCommand("UPDATE \"Classes\" SET \"isActive\" = FALSE WHERE \"ClassID\" = @classId", conn))
                            {
                                command.Parameters.AddWithValue("@classId", classId);
                                command.ExecuteNonQuery();
                            }

                            ShowToast(Color.FromArgb(180, 0, 223, 130), "Класс был удалён", new Bitmap(Image.FromFile(Path.Combine(Application.StartupPath, "Resources", "delete.png"))));

                            var query1 = "SELECT * FROM \"Classes\" WHERE \"isActive\" = TRUE ORDER BY \"ClassNum\"";
                            using (var command1 = new NpgsqlCommand(query1, conn))
                            {
                                var adapter1 = new NpgsqlDataAdapter(command1);
                                var dataSet = new DataSet();

                                adapter1.Fill(dataSet, "Classes");
                                ClassesGridView.DataSource = dataSet.Tables["Classes"];
                            }
                        }
                        
                    }
                    catch (Exception ex)
                    {
                        ShowToast(Color.FromArgb(180, 240, 71, 112), "Ошибка выполнения запроса", new Bitmap(Image.FromFile(Path.Combine(Application.StartupPath, "Resources", "cancel.png"))));
                    }
                }
            }
            else
            {
                ShowToast(Color.FromArgb(180, 240, 71, 112), "Выберете класс в таблице", new Bitmap(Image.FromFile(Path.Combine(Application.StartupPath, "Resources", "cancel.png"))));
            }
        }

        //Добавление Класса
        private void NewClassButton_Click(object sender, EventArgs e)
        {
            AddNewClassForm addNewClassForm = new AddNewClassForm();
            addNewClassForm.AddNewClassFormClosed += AddNewClassForm_AddNewClassFormClosed;
            addNewClassForm.ShowDialog();
        }

        private void AddNewClassForm_AddNewClassFormClosed(object sender, EventArgs e)
        {
            using (var conn = new NpgsqlConnection(connString))
            {
                try
                {
                    conn.Open();

                    var query1 = "SELECT * FROM \"Classes\" WHERE \"isActive\" = TRUE ORDER BY \"ClassNum\"";
                    using (var command1 = new NpgsqlCommand(query1, conn))
                    {
                        var adapter1 = new NpgsqlDataAdapter(command1);
                        var dataSet = new DataSet();
                        adapter1.Fill(dataSet, "Classes");
                        ClassesGridView.DataSource = dataSet.Tables["Classes"];
                    }
                }
                catch (Exception ex)
                {
                    ShowToast(Color.FromArgb(180, 240, 71, 112), "Ошибка выполнения запроса", new Bitmap(Image.FromFile(Path.Combine(Application.StartupPath, "Resources", "cancel.png"))));
                }
            }
        }

        //Просмотр учеников класса
        private void ClassesGridView_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            CustomizeStudentsGridView();
            if (ClassesGridView.SelectedRows.Count > 0)
            {
                var selectedRow = ClassesGridView.SelectedRows[0];
                var classId = selectedRow.Cells["ClassID"].Value;

                using (var conn = new NpgsqlConnection(connString))
                {
                    try
                    {
                        conn.Open();

                        // Запрос для получения студентов, принадлежащих выбранному классу
                        var query = "SELECT * FROM \"Students\" WHERE \"ClassID\" = @classId AND \"isActive\" = TRUE ORDER BY \"Surname\"";
                        using (var command = new NpgsqlCommand(query, conn))
                        {
                            command.Parameters.AddWithValue("@classId", classId);

                            var adapter = new NpgsqlDataAdapter(command);
                            var dataSet = new DataSet();

                            adapter.Fill(dataSet, "Students");
                            StudentsGridView.DataSource = dataSet.Tables["Students"];

                            if (!StudentsGridView.Columns.Contains("RowNumber"))
                            {
                                var numberColumn = new DataGridViewTextBoxColumn
                                {
                                    Name = "RowNumber",
                                    HeaderText = "№",
                                    ReadOnly = true,
                                };

                                StudentsGridView.Columns.Insert(0, numberColumn);
                            }

                            for (int i = 0; i < StudentsGridView.Rows.Count; i++)
                            {
                                StudentsGridView.Rows[i].Cells["RowNumber"].Value = (i + 1).ToString();
                            }

                            // Скрываем первую колонку
                            if (StudentsGridView.Columns["StudentID"] != null)
                            {
                                StudentsGridView.Columns["StudentID"].Visible = false;
                            }

                            if (StudentsGridView.Columns["isActive"] != null)
                            {
                                StudentsGridView.Columns["isActive"].Visible = false;
                            }

                            // Устанавливаем собственные названия столбцов
                            if (StudentsGridView.Columns["Surname"] != null)
                                StudentsGridView.Columns["Surname"].HeaderText = "Фамилия";

                            if (StudentsGridView.Columns["Name"] != null)
                                StudentsGridView.Columns["Name"].HeaderText = "Имя";

                            if (StudentsGridView.Columns["Patronymic"] != null)
                                StudentsGridView.Columns["Patronymic"].HeaderText = "Отчество";

                            if (StudentsGridView.Columns["DateOfBirth"] != null)
                                StudentsGridView.Columns["DateOfBirth"].HeaderText = "Дата рождения";

                            if (StudentsGridView.Columns["ClassID"] != null)
                            {
                                StudentsGridView.Columns["ClassID"].Visible = false;
                            }

                            // Запрещаем добавление новых строк пользователем
                            StudentsGridView.AllowUserToAddRows = false;

                            
                        }
                    }
                    catch (Exception ex)
                    {
                        ShowToast(Color.FromArgb(180, 240, 71, 112), "Ошибка выполнения запроса", new Bitmap(Image.FromFile(Path.Combine(Application.StartupPath, "Resources", "cancel.png"))));
                    }
                }
            }
            else
            {
                ShowToast(Color.FromArgb(180, 240, 71, 112), "Выберете класс в таблице", new Bitmap(Image.FromFile(Path.Combine(Application.StartupPath, "Resources", "cancel.png"))));
            }
        }

        //Изменение Класса
        private void UpdateClassButton_Click(object sender, EventArgs e)
        {
            if (ClassesGridView.SelectedRows.Count > 0)
            {
                var selectedRow = ClassesGridView.SelectedRows[0];

                // Получаем значения из выделенной строки
                var classId = selectedRow.Cells["ClassID"].Value;
                var classNum = selectedRow.Cells["ClassNum"].Value;
                var year = selectedRow.Cells["Year"].Value;

                // Открываем форму для редактирования
                UpdateClassForm updateClassForm = new UpdateClassForm(classId, classNum, year);
                updateClassForm.UpdateClassFormClosed += UpdateClassForm_UpdateClassFormClosed; // Подписываемся на событие
                updateClassForm.ShowDialog();


            }
            else
            {
                ShowToast(Color.FromArgb(180, 240, 71, 112), "Выберете класс для редактирования", new Bitmap(Image.FromFile(Path.Combine(Application.StartupPath, "Resources", "cancel.png"))));
            }
        }

        private void UpdateClassForm_UpdateClassFormClosed(object? sender, EventArgs e)
        {
            using (var conn = new NpgsqlConnection(connString))
            {
                try
                {
                    conn.Open();

                    var query1 = "SELECT * FROM \"Classes\" WHERE \"isActive\" = TRUE ORDER BY \"ClassNum\"";
                    using (var command1 = new NpgsqlCommand(query1, conn))
                    {
                        var adapter1 = new NpgsqlDataAdapter(command1);
                        var dataSet = new DataSet();
                        adapter1.Fill(dataSet, "Classes");
                        ClassesGridView.DataSource = dataSet.Tables["Classes"];
                    }
                }
                catch (Exception ex)
                {
                    ShowToast(Color.FromArgb(180, 240, 71, 112), "Ошибка выполнения запроса", new Bitmap(Image.FromFile(Path.Combine(Application.StartupPath, "Resources", "cancel.png"))));
                }
            }
        }

        //Добавление Ученика
        private void NewStudentButton_Click(object sender, EventArgs e)
        {
            AddStudentForm addStudentForm = new AddStudentForm();
            addStudentForm.AddStudentFormClosed += AddStudentForm_AddStudentFormClosed;
            addStudentForm.ShowDialog();
        }

        private void AddStudentForm_AddStudentFormClosed(object? sender, EventArgs e)
        {
            if (ClassesGridView.SelectedRows.Count > 0)
            {
                var selectedRow = ClassesGridView.SelectedRows[0];
                var classId = selectedRow.Cells["ClassID"].Value;

                using (var conn = new NpgsqlConnection(connString))
                {
                    try
                    {
                        conn.Open();

                        var query1 = "SELECT * FROM \"Students\" WHERE \"ClassID\" = @ClassID AND \"isActive\" = TRUE";
                        using (var command1 = new NpgsqlCommand(query1, conn))
                        {
                            command1.Parameters.AddWithValue("@ClassID", classId);
                            var adapter1 = new NpgsqlDataAdapter(command1);
                            var dataSet = new DataSet();
                            adapter1.Fill(dataSet, "Students");
                            StudentsGridView.DataSource = dataSet.Tables["Students"];
                        }
                    }
                    catch (Exception ex)
                    {
                        ShowToast(Color.FromArgb(180, 240, 71, 112), "Ошибка выполнения запроса", new Bitmap(Image.FromFile(Path.Combine(Application.StartupPath, "Resources", "cancel.png"))));
                    }
                }
            }


        }

        //Изменение Ученика
        private void UpdateStudentButton_Click(object sender, EventArgs e)
        {
            if (StudentsGridView.SelectedRows.Count > 0)
            {
                var selectedRow = StudentsGridView.SelectedRows[0];

                // Получаем значения из выделенной строки
                var studentId = selectedRow.Cells["StudentID"].Value;
                var name = selectedRow.Cells["Name"].Value;
                var surname = selectedRow.Cells["Surname"].Value;
                var patronymic = selectedRow.Cells["Patronymic"].Value;
                var dateOfBirth = selectedRow.Cells["DateOfBirth"].Value;
                var classID = selectedRow.Cells["ClassID"].Value;

                // Открываем форму для редактирования
                UpdateStudentForm updateStudentForm = new UpdateStudentForm(studentId, name, surname, patronymic, dateOfBirth, classID);
                updateStudentForm.UpdateStudentFormClosed += UpdateStudentForm_UpdateStudentFormClosed; // Подписываемся на событие
                updateStudentForm.ShowDialog();
            }
            else
            {
                ShowToast(Color.FromArgb(180, 240, 71, 112), "Выберете ученика для редактирования", new Bitmap(Image.FromFile(Path.Combine(Application.StartupPath, "Resources", "cancel.png"))));
            }
        }

        private void UpdateStudentForm_UpdateStudentFormClosed(object? sender, EventArgs e)
        {
            if (ClassesGridView.SelectedRows.Count > 0)
            {
                var selectedRow = ClassesGridView.SelectedRows[0];
                var classId = selectedRow.Cells["ClassID"].Value;

                using (var conn = new NpgsqlConnection(connString))
                {
                    try
                    {
                        conn.Open();

                        var query1 = "SELECT * FROM \"Students\" WHERE \"ClassID\" = @ClassID AND \"isActive\" = TRUE";
                        using (var command1 = new NpgsqlCommand(query1, conn))
                        {
                            command1.Parameters.AddWithValue("@ClassID", classId);
                            var adapter1 = new NpgsqlDataAdapter(command1);
                            var dataSet = new DataSet();
                            adapter1.Fill(dataSet, "Students");
                            StudentsGridView.DataSource = dataSet.Tables["Students"];
                        }
                    }
                    catch (Exception ex)
                    {
                        ShowToast(Color.FromArgb(180, 240, 71, 112), "Ошибка выполнения запроса", new Bitmap(Image.FromFile(Path.Combine(Application.StartupPath, "Resources", "cancel.png"))));
                    }
                }
            }
        }

        //Удаление Ученика
        private void DeliteStudentButton_Click(object sender, EventArgs e)
        {
            // Проверяем, что есть выделенная строка
            if (StudentsGridView.SelectedRows.Count > 0)
            {
                var selectedRow = StudentsGridView.SelectedRows[0];
                var studentId = selectedRow.Cells["StudentID"].Value;

                using (var conn = new NpgsqlConnection(connString))
                {
                    try
                    {
                        var result = MessageBox.Show("Вы уверены, что хотите удалить выбранного ученика?", "Подтверждение удаления", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
                        if (result == DialogResult.Yes)
                        {
                            conn.Open();

                            using (var command = new NpgsqlCommand("UPDATE \"Students\" SET \"isActive\" = FALSE WHERE \"StudentID\" = @studentId", conn))
                            {
                                command.Parameters.AddWithValue("@studentId", studentId);
                                command.ExecuteNonQuery();
                            }

                            ShowToast(Color.FromArgb(180, 0, 223, 130), "Ученик был удалён", new Bitmap(Image.FromFile(Path.Combine(Application.StartupPath, "Resources", "delete.png"))));
                        }          

                    }
                    catch (Exception ex)
                    {
                        ShowToast(Color.FromArgb(180, 240, 71, 112), "Ошибка выполнения запроса", new Bitmap(Image.FromFile(Path.Combine(Application.StartupPath, "Resources", "cancel.png"))));
                    }
                }

                if (ClassesGridView.SelectedRows.Count > 0)
                {
                    var selectedRow1 = ClassesGridView.SelectedRows[0];
                    var classId = selectedRow1.Cells["ClassID"].Value;

                    using (var conn = new NpgsqlConnection(connString))
                    {
                        try
                        {
                            conn.Open();

                            var query1 = "SELECT * FROM \"Students\" WHERE \"ClassID\" = @ClassID AND \"isActive\" = TRUE";
                            using (var command1 = new NpgsqlCommand(query1, conn))
                            {
                                command1.Parameters.AddWithValue("@ClassID", classId);
                                var adapter1 = new NpgsqlDataAdapter(command1);
                                var dataSet = new DataSet();
                                adapter1.Fill(dataSet, "Students");
                                StudentsGridView.DataSource = dataSet.Tables["Students"];
                            }
                        }
                        catch (Exception ex)
                        {
                            ShowToast(Color.FromArgb(180, 240, 71, 112), "Ошибка выполнения запроса", new Bitmap(Image.FromFile(Path.Combine(Application.StartupPath, "Resources", "cancel.png"))));
                        }
                    }
                }
            }
            else
            {
                MessageBox.Show("Пожалуйста, выберите класс в таблице.", "Ошибка");
            }
        }

        //Изменеие теста
        private void UpdateTestButton_Click(object sender, EventArgs e)
        {
            if (TestsGridView.SelectedRows.Count > 0)
            {
                var selectedRow = TestsGridView.SelectedRows[0];

                // Получаем значения из выделенной строки
                var testId = selectedRow.Cells["TestID"].Value;
                var testName = selectedRow.Cells["TestName"].Value;
                var testDescription = selectedRow.Cells["TestDescription"].Value;

                // Открываем форму для редактирования
                UpdateTestForm updateTestForm = new UpdateTestForm(testId, testName, testDescription);
                updateTestForm.UpdateTestFormClosed += UpdateTestForm_UpdateTestFormClosed; // Подписываемся на событие
                updateTestForm.ShowDialog();


            }
            else
            {
                ShowToast(Color.FromArgb(180, 240, 71, 112), "Выберете тест для редактирования", new Bitmap(Image.FromFile(Path.Combine(Application.StartupPath, "Resources", "cancel.png"))));
            }
        }

        private void UpdateTestForm_UpdateTestFormClosed(object? sender, EventArgs e)
        {
            using (var conn = new NpgsqlConnection(connString))
            {
                try
                {
                    conn.Open();

                    var query1 = "SELECT * FROM \"Tests\" WHERE \"isActive\" = TRUE";
                    using (var command1 = new NpgsqlCommand(query1, conn))
                    {
                        var adapter1 = new NpgsqlDataAdapter(command1);
                        var dataSet = new DataSet();
                        adapter1.Fill(dataSet, "Tests");
                        TestsGridView.DataSource = dataSet.Tables["Tests"];
                    }
                }
                catch (Exception ex)
                {
                    ShowToast(Color.FromArgb(180, 240, 71, 112), "Ошибка выполнения запроса", new Bitmap(Image.FromFile(Path.Combine(Application.StartupPath, "Resources", "cancel.png"))));
                }
            }
        }

        //Добавление теста
        private void NewTestButton_Click(object sender, EventArgs e)
        {
            AddTestForm addTestForm = new AddTestForm();
            addTestForm.AddTestFormClosed += AddTestForm_AddTestFormClosed;
            addTestForm.ShowDialog();
        }

        private void AddTestForm_AddTestFormClosed(object? sender, EventArgs e)
        {
            using (var conn = new NpgsqlConnection(connString))
            {
                try
                {
                    conn.Open();

                    var query1 = "SELECT * FROM \"Tests\" WHERE \"isActive\" = TRUE";
                    using (var command1 = new NpgsqlCommand(query1, conn))
                    {
                        var adapter1 = new NpgsqlDataAdapter(command1);
                        var dataSet = new DataSet();
                        adapter1.Fill(dataSet, "Tests");
                        TestsGridView.DataSource = dataSet.Tables["Tests"];
                    }
                }
                catch (Exception ex)
                {
                    ShowToast(Color.FromArgb(180, 240, 71, 112), "Ошибка выполнения запроса", new Bitmap(Image.FromFile(Path.Combine(Application.StartupPath, "Resources", "cancel.png"))));
                }
            }
        }

        //Удаление теста
        private void DeliteTestButton_Click(object sender, EventArgs e)
        {
            // Проверяем, что есть выделенная строка
            if (TestsGridView.SelectedRows.Count > 0)
            {
                var selectedRow = TestsGridView.SelectedRows[0];
                var testId = selectedRow.Cells["TestID"].Value;

                using (var conn = new NpgsqlConnection(connString))
                {
                    try
                    {
                        var result = MessageBox.Show("Вы уверены, что хотите удалить выбранный тест?", "Подтверждение удаления", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
                        if (result == DialogResult.Yes)
                        {
                            conn.Open();

                            // Удаляем характеристики, связанные с тестом
                            //using (var deleteCharacteristicsCommand = new NpgsqlCommand("DELETE FROM \"TestCharacteristics\" WHERE \"TestID\" = @testId", conn))
                            //{
                                //deleteCharacteristicsCommand.Parameters.AddWithValue("@testId", testId);
                                //deleteCharacteristicsCommand.ExecuteNonQuery();
                            //}

                            using (var command = new NpgsqlCommand("UPDATE \"Tests\" SET \"isActive\" = FALSE WHERE \"TestID\" = @testId", conn))
                            {
                                command.Parameters.AddWithValue("@testId", testId);
                                command.ExecuteNonQuery();
                            }

                            ShowToast(Color.FromArgb(180, 0, 223, 130), "Тест был удалён", new Bitmap(Image.FromFile(Path.Combine(Application.StartupPath, "Resources", "delete.png"))));

                            var query1 = "SELECT * FROM \"Tests\" WHERE \"isActive\" = TRUE";
                            using (var command1 = new NpgsqlCommand(query1, conn))
                            {
                                var adapter1 = new NpgsqlDataAdapter(command1);
                                var dataSet = new DataSet();

                                adapter1.Fill(dataSet, "Tests");
                                TestsGridView.DataSource = dataSet.Tables["Tests"];
                            }
                        }
                        
                    }
                    catch (Exception ex)
                    {
                        ShowToast(Color.FromArgb(180, 240, 71, 112), "Ошибка выполнения запроса", new Bitmap(Image.FromFile(Path.Combine(Application.StartupPath, "Resources", "cancel.png"))));
                    }
                }
            }
            else
            {
                ShowToast(Color.FromArgb(180, 240, 71, 112), "Выберете тест в таблице", new Bitmap(Image.FromFile(Path.Combine(Application.StartupPath, "Resources", "cancel.png"))));
            }
        }

        //Добавление проведённого теста
        private void NewConTestButton_Click(object sender, EventArgs e)
        {
            AddConTestForm addConTestForm = new AddConTestForm();
            addConTestForm.AddConTestFormClosed += AddConTestForm_AddConTestFormClosed;
            addConTestForm.ShowDialog();
        }

        private void AddConTestForm_AddConTestFormClosed(object? sender, EventArgs e)
        {
            using (var conn = new NpgsqlConnection(connString))
            {
                try
                {
                    conn.Open();

                    var query1 = "SELECT ct.*,c.\"ClassNum\",t.\"TestName\" FROM \"ConductedTests\" ct JOIN \"Classes\" c ON ct.\"ClassID\" = c.\"ClassID\" JOIN \"Tests\" t ON ct.\"TestID\" = t.\"TestID\"";
                    using (var command1 = new NpgsqlCommand(query1, conn))
                    {
                        var adapter1 = new NpgsqlDataAdapter(command1);
                        var dataSet = new DataSet();
                        adapter1.Fill(dataSet, "ConductedTests");
                        ConTestsGridView.DataSource = dataSet.Tables["ConductedTests"];
                    }
                    // Скрываем первую колонку
                    if (ConTestsGridView.Columns.Count > 0)
                    {
                        ConTestsGridView.Columns[0].Visible = false;
                    }

                    // Устанавливаем собственные названия столбцов
                    if (ConTestsGridView.Columns["DateOfPass"] != null)
                        ConTestsGridView.Columns["DateOfPass"].HeaderText = "Дата проведения";

                    if (ConTestsGridView.Columns["Comment"] != null)
                        ConTestsGridView.Columns["Comment"].HeaderText = "Комментарий";

                    if (ConTestsGridView.Columns["TestName"] != null)
                    {
                        ConTestsGridView.Columns["TestName"].HeaderText = "Название теста";
                        ConTestsGridView.Columns["TestName"].DisplayIndex = 0;
                    }

                    if (ConTestsGridView.Columns["ClassNum"] != null)
                    {
                        ConTestsGridView.Columns["ClassNum"].HeaderText = "Номер класса";
                        ConTestsGridView.Columns["ClassNum"].DisplayIndex = 1;
                    }

                    if (ConTestsGridView.Columns["ClassID"] != null)
                    {
                        ConTestsGridView.Columns["ClassID"].Visible = false;
                    }

                    if (ConTestsGridView.Columns["TestID"] != null)
                    {
                        ConTestsGridView.Columns["TestID"].Visible = false;
                    }

                }
                catch (Exception ex)
                {
                    ShowToast(Color.FromArgb(180, 240, 71, 112), "Ошибка выполнения запроса", new Bitmap(Image.FromFile(Path.Combine(Application.StartupPath, "Resources", "cancel.png"))));
                }
            }
        }

        //Изменение проведённого теста
        private void UpdateConTestButton_Click(object sender, EventArgs e)
        {
            if (ConTestsGridView.SelectedRows.Count > 0)
            {
                var selectedRow = ConTestsGridView.SelectedRows[0];

                // Получаем значения из выделенной строки
                int conductedTestId = (int)selectedRow.Cells["ConductedTestId"].Value;

                // Открываем форму для редактирования
                UpdateConTestForm updateConTestForm = new UpdateConTestForm(conductedTestId);
                updateConTestForm.UpdateConTestFormClosed += UpdateConTestForm_UpdateConTestFormClosed; // Подписываемся на событие
                updateConTestForm.ShowDialog();
            }
            else
            {
                ShowToast(Color.FromArgb(180, 240, 71, 112), "Выберете тест для редактирования", new Bitmap(Image.FromFile(Path.Combine(Application.StartupPath, "Resources", "cancel.png"))));
            }
        }

        private void UpdateConTestForm_UpdateConTestFormClosed(object? sender, EventArgs e)
        {
            using (var conn = new NpgsqlConnection(connString))
            {
                try
                {
                    conn.Open();

                    var query1 = "SELECT ct.*,c.\"ClassNum\",t.\"TestName\" FROM \"ConductedTests\" ct JOIN \"Classes\" c ON ct.\"ClassID\" = c.\"ClassID\" JOIN \"Tests\" t ON ct.\"TestID\" = t.\"TestID\"";
                    using (var command1 = new NpgsqlCommand(query1, conn))
                    {
                        var adapter1 = new NpgsqlDataAdapter(command1);
                        var dataSet = new DataSet();
                        adapter1.Fill(dataSet, "ConductedTests");
                        ConTestsGridView.DataSource = dataSet.Tables["ConductedTests"];
                    }
                    // Скрываем первую колонку
                    if (ConTestsGridView.Columns.Count > 0)
                    {
                        ConTestsGridView.Columns[0].Visible = false;
                    }

                    // Устанавливаем собственные названия столбцов
                    if (ConTestsGridView.Columns["DateOfPass"] != null)
                        ConTestsGridView.Columns["DateOfPass"].HeaderText = "Дата проведения";

                    if (ConTestsGridView.Columns["Comment"] != null)
                        ConTestsGridView.Columns["Comment"].HeaderText = "Комментарий";

                    if (ConTestsGridView.Columns["TestName"] != null)
                    {
                        ConTestsGridView.Columns["TestName"].HeaderText = "Название теста";
                        ConTestsGridView.Columns["TestName"].DisplayIndex = 0;
                    }

                    if (ConTestsGridView.Columns["ClassNum"] != null)
                    {
                        ConTestsGridView.Columns["ClassNum"].HeaderText = "Номер класса";
                        ConTestsGridView.Columns["ClassNum"].DisplayIndex = 1;
                    }

                    if (ConTestsGridView.Columns["ClassID"] != null)
                    {
                        ConTestsGridView.Columns["ClassID"].Visible = false;
                    }

                    if (ConTestsGridView.Columns["TestID"] != null)
                    {
                        ConTestsGridView.Columns["TestID"].Visible = false;
                    }

                }
                catch (Exception ex)
                {
                    ShowToast(Color.FromArgb(180, 240, 71, 112), "Ошибка выполнения запроса", new Bitmap(Image.FromFile(Path.Combine(Application.StartupPath, "Resources", "cancel.png"))));
                }
            }
        }

        //Удаление проведённого теста
        private void DeliteConTestButton_Click(object sender, EventArgs e)
        {
            // Проверяем, что есть выделенная строка
            if (ConTestsGridView.SelectedRows.Count > 0)
            {
                var selectedRow = ConTestsGridView.SelectedRows[0];
                var conTestId = selectedRow.Cells["ConductedTestID"].Value;

                // Подтверждение удаления
                var result = MessageBox.Show("Вы уверены, что хотите удалить выбранный тест и связанные данные?", "Подтверждение удаления", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
                if (result == DialogResult.Yes)
                {
                    using (var conn = new NpgsqlConnection(connString))
                    {
                        conn.Open();
                        using (var transaction = conn.BeginTransaction())
                        {
                            try
                            {
                                // Удаляем значения характеристик
                                var deleteCharacteristicValuesQuery = "DELETE FROM \"CharacteristicValues\" WHERE \"ResultID\" IN (SELECT \"ResultID\" FROM \"Results\" WHERE \"ConductedTestID\" = @conductedTestId)";
                                using (var cmd = new NpgsqlCommand(deleteCharacteristicValuesQuery, conn))
                                {
                                    cmd.Parameters.AddWithValue("conductedTestId", conTestId);
                                    cmd.ExecuteNonQuery();
                                }

                                // Удаляем результаты теста
                                var deleteResultsQuery = "DELETE FROM \"Results\" WHERE \"ConductedTestID\" = @conductedTestId";
                                using (var cmd = new NpgsqlCommand(deleteResultsQuery, conn))
                                {
                                    cmd.Parameters.AddWithValue("conductedTestId", conTestId);
                                    cmd.ExecuteNonQuery();
                                }

                                // Удаляем проведённый тест
                                var deleteConductedTestQuery = "DELETE FROM \"ConductedTests\" WHERE \"ConductedTestID\" = @conductedTestId";
                                using (var cmd = new NpgsqlCommand(deleteConductedTestQuery, conn))
                                {
                                    cmd.Parameters.AddWithValue("conductedTestId", conTestId);
                                    cmd.ExecuteNonQuery();
                                }

                                transaction.Commit();
                                ShowToast(Color.FromArgb(180, 0, 223, 130), "Тест был удалён", new Bitmap(Image.FromFile(Path.Combine(Application.StartupPath, "Resources", "delete.png"))));

                                // Обновление таблицы после удаления
                                LoadConductedTests();
                            }
                            catch (Exception ex)
                            {
                                transaction.Rollback();
                                ShowToast(Color.FromArgb(180, 240, 71, 112), "Ошибка выполнения запроса", new Bitmap(Image.FromFile(Path.Combine(Application.StartupPath, "Resources", "cancel.png"))));
                            }
                        }
                    }
                }
            }
            else
            {
                ShowToast(Color.FromArgb(180, 240, 71, 112), "Выберте тест в таблице", new Bitmap(Image.FromFile(Path.Combine(Application.StartupPath, "Resources", "cancel.png"))));
            }
        }

        //Обновление проведённых тестов 
        private void LoadConductedTests()
        {
            using (var conn = new NpgsqlConnection(connString))
            {
                try
                {
                    conn.Open();

                    var query1 = "SELECT ct.*,c.\"ClassNum\",t.\"TestName\" FROM \"ConductedTests\" ct JOIN \"Classes\" c ON ct.\"ClassID\" = c.\"ClassID\" JOIN \"Tests\" t ON ct.\"TestID\" = t.\"TestID\"";
                    using (var command1 = new NpgsqlCommand(query1, conn))
                    {
                        var adapter1 = new NpgsqlDataAdapter(command1);
                        var dataSet = new DataSet();
                        adapter1.Fill(dataSet, "ConductedTests");
                        ConTestsGridView.DataSource = dataSet.Tables["ConductedTests"];
                    }
                    // Скрываем первую колонку
                    if (ConTestsGridView.Columns.Count > 0)
                    {
                        ConTestsGridView.Columns[0].Visible = false;
                    }

                    // Устанавливаем собственные названия столбцов
                    if (ConTestsGridView.Columns["DateOfPass"] != null)
                        ConTestsGridView.Columns["DateOfPass"].HeaderText = "Дата проведения";

                    if (ConTestsGridView.Columns["Comment"] != null)
                        ConTestsGridView.Columns["Comment"].HeaderText = "Комментарий";

                    if (ConTestsGridView.Columns["TestName"] != null)
                    {
                        ConTestsGridView.Columns["TestName"].HeaderText = "Название теста";
                        ConTestsGridView.Columns["TestName"].DisplayIndex = 0;
                    }

                    if (ConTestsGridView.Columns["ClassNum"] != null)
                    {
                        ConTestsGridView.Columns["ClassNum"].HeaderText = "Номер класса";
                        ConTestsGridView.Columns["ClassNum"].DisplayIndex = 1;
                    }

                    if (ConTestsGridView.Columns["ClassID"] != null)
                    {
                        ConTestsGridView.Columns["ClassID"].Visible = false;
                    }

                    if (ConTestsGridView.Columns["TestID"] != null)
                    {
                        ConTestsGridView.Columns["TestID"].Visible = false;
                    }

                }
                catch (Exception ex)
                {
                    ShowToast(Color.FromArgb(180, 240, 71, 112), "Ошибка выполнения запроса", new Bitmap(Image.FromFile(Path.Combine(Application.StartupPath, "Resources", "cancel.png"))));
                }
            }
        }

        //Результаты ученика
        private void ViewTestsButton_Click(object sender, EventArgs e)
        {
            if (StudentsGridView.SelectedRows.Count > 0)
            {
                var selectedRow = StudentsGridView.SelectedRows[0];

                // Получаем значения из выделенной строки
                int studentId = (int)selectedRow.Cells["StudentId"].Value;

                // Открываем форму для редактирования
                StudentResultsForm studentResultsForm = new StudentResultsForm(studentId);
                //studentResultsForm.StudentResultsFormClosed += StudentResultsForm_StudentResultsFormClosed; // Подписываемся на событие
                studentResultsForm.ShowDialog();
            }
            else
            {
                ShowToast(Color.FromArgb(180, 240, 71, 112), "Выберете ученика для просмотра", new Bitmap(Image.FromFile(Path.Combine(Application.StartupPath, "Resources", "cancel.png"))));
            }
        }

        private void MainForm_Load(object sender, EventArgs e)
        {
            ApplyButtonStyle(this);
            StyleTabControl(Main_tabControl);
        }

        protected override CreateParams CreateParams
        {
            get
            {
                const int CS_DROPSHADOW = 0x00020000;
                CreateParams cp = base.CreateParams;
                cp.ClassStyle |= CS_DROPSHADOW; // Добавляет стандартную тень
                return cp;
            }
        }

        public void ShowToast(Color color, string message, Image icon = null,  int duration = 3000)
        {
            Panel toast = new Panel
            {
                Size = new Size(300, 60),
                BackColor = color,
                Location = new Point(1100, 70),
                Padding = new Padding(10),
                Name = "ToastPanel"
            };

            PictureBox iconBox = new PictureBox
            {
                Size = new Size(32, 32),
                BackColor = Color.Transparent,
                Location = new Point(10, 14),
                SizeMode = PictureBoxSizeMode.StretchImage
            };

            Label lbl = new Label
            {
                Text = message,
                ForeColor = Color.White,
                BackColor = Color.Transparent,
                AutoSize = false,
                Location = new Point(50, 18),
                Size = new Size(230, 25),
                Font = new Font("Bahnschrift", 12, FontStyle.Regular)
            };

            if (icon != null)
            {
                iconBox.Image = icon;
                toast.Controls.Add(iconBox);
            }

            toast.Controls.Add(lbl);
            this.Controls.Add(toast);
            toast.BringToFront();

            System.Windows.Forms.Timer timer = new System.Windows.Forms.Timer { Interval = duration };
            timer.Tick += (s, e) =>
            {
                timer.Stop();
                timer.Dispose();
                toast.Dispose();
            };
            timer.Start();
        }

    }

}


