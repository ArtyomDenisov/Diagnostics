using Npgsql;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Diagnostics
{
    public partial class StudentResultsForm : Form
    {
        private Panel titleBar;
        private Button closeButton;
        private Button minimizeButton;
        private PictureBox appIcon;
        private Label titleLabel;
        private Point lastPoint;

        public event EventHandler StudentResultsFormClosed;

        private int studentId;

        private string connectionString = "Server=localhost;Port=5432;Database=Diagnostics;UserId=postgres;Password=PastFutur27;";

        public StudentResultsForm(int studentId)
        {
            InitializeComponent();
            this.Font = new Font("Bahnschrift", 12, FontStyle.Regular);

            this.FormBorderStyle = FormBorderStyle.None;
            this.ControlBox = false;

            // Верхняя панель
            titleBar = new Panel
            {
                BackColor = Color.FromArgb(161, 204, 174),
                Height = 60,
                Dock = DockStyle.Top
            };
            this.Controls.Add(titleBar);

            // Иконка приложения 
            appIcon = new PictureBox
            {
                Image = new Bitmap(Image.FromFile(Path.Combine(Application.StartupPath, "Resources", "user.png")), new Size(48, 48)),
                Size = new Size(48, 48),
                SizeMode = PictureBoxSizeMode.StretchImage,
                Location = new Point(5, 5) 
            };
            titleBar.Controls.Add(appIcon);

            // Текст рядом с иконкой
            titleLabel = new Label
            {
                Text = "Результаты тестов",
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

            // Настройка внешнего вида таблицы
            CustomizeGridView();

            this.studentId = studentId;
            LoadStudentInfo();
            LoadTests();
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

        private void LoadStudentInfo()
        {
            using (var conn = new NpgsqlConnection(connectionString))
            {
                conn.Open();
                var query = "SELECT \"Surname\", \"Name\", \"Patronymic\", \"DateOfBirth\", \"Classes\".\"ClassNum\", \"Classes\".\"Year\" FROM \"Students\" JOIN \"Classes\" ON \"Students\".\"ClassID\" = \"Classes\".\"ClassID\" WHERE \"Students\".\"StudentID\" = @studentId";

                using (var cmd = new NpgsqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("studentId", studentId);
                    using (var reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            lblFIO.Text = $"{reader["Surname"]} {reader["Name"]} {reader["Patronymic"]}";
                            lblBirthDate.Text = Convert.ToDateTime(reader["DateOfBirth"]).ToString("dd.MM.yyyy");
                            lblClass.Text = $"{reader["ClassNum"]} класс ({reader["Year"]} год)";
                        }
                    }
                }
            }
        }

        private void LoadTests()
        {
            using (var conn = new NpgsqlConnection(connectionString))
            {
                conn.Open();
                var query = "SELECT \"ConductedTests\".\"ConductedTestID\", \"Tests\".\"TestName\", \"ConductedTests\".\"DateOfPass\", \"ConductedTests\".\"Comment\" FROM \"ConductedTests\" JOIN \"Tests\" ON \"ConductedTests\".\"TestID\" = \"Tests\".\"TestID\" JOIN \"Results\" ON \"Results\".\"ConductedTestID\" = \"ConductedTests\".\"ConductedTestID\" WHERE \"Results\".\"StudentID\" = @studentId";

                using (var cmd = new NpgsqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("studentId", studentId);
                    var adapter = new NpgsqlDataAdapter(cmd);
                    var table = new DataTable();
                    adapter.Fill(table);
                    dgvTests.DataSource = table;
                }
            }

            // Скрываем первую колонку
            if (dgvTests.Columns.Count > 0)
            {
                dgvTests.Columns[0].Visible = false;
            }

            if (dgvTests.Columns["TestName"] != null)
                dgvTests.Columns["TestName"].HeaderText = "Название теста";

            if (dgvTests.Columns["DateOfPass"] != null)
                dgvTests.Columns["DateOfPass"].HeaderText = "Дата проведения";

            if (dgvTests.Columns["Comment"] != null)
                dgvTests.Columns["Comment"].HeaderText = "Комментарий";

            // Запрещаем добавление новых строк пользователем
            dgvTests.AllowUserToAddRows = false;
        }

        private void dgvTests_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                int conductedTestId = Convert.ToInt32(dgvTests.Rows[e.RowIndex].Cells["ConductedTestID"].Value);
                LoadCharacteristics(conductedTestId);
                LoadFinalResult(conductedTestId);
            }
        }

        private void LoadCharacteristics(int conductedTestId)
        {
            using (var conn = new NpgsqlConnection(connectionString))
            {
                conn.Open();
                var query = "SELECT \"TestCharacteristics\".\"CharacteristicName\", \"CharacteristicValues\".\"Value\" FROM \"TestCharacteristics\" JOIN \"CharacteristicValues\" ON \"TestCharacteristics\".\"CharacteristicID\" = \"CharacteristicValues\".\"CharacteristicID\" JOIN \"Results\" ON \"CharacteristicValues\".\"ResultID\" = \"Results\".\"ResultID\" WHERE \"Results\".\"StudentID\" = @studentId AND \"Results\".\"ConductedTestID\" = @conductedTestId";

                using (var cmd = new NpgsqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("studentId", studentId);
                    cmd.Parameters.AddWithValue("conductedTestId", conductedTestId);
                    var adapter = new NpgsqlDataAdapter(cmd);
                    var table = new DataTable();
                    adapter.Fill(table);
                    dgvCharacteristics.DataSource = table;
                }
            }

            if (dgvCharacteristics.Columns["CharacteristicName"] != null)
                dgvCharacteristics.Columns["CharacteristicName"].HeaderText = "Характеристика";

            if (dgvCharacteristics.Columns["Value"] != null)
                dgvCharacteristics.Columns["Value"].HeaderText = "Значение";

            // Запрещаем добавление новых строк пользователем
            dgvCharacteristics.AllowUserToAddRows = false;
        }

        private void LoadFinalResult(int conductedTestId)
        {
            using (var conn = new NpgsqlConnection(connectionString))
            {
                conn.Open();

                var query = "SELECT \"Result\" FROM \"Results\" WHERE \"ConductedTestID\" = @conductedTestId AND \"StudentID\" = @studentId";

                using (var cmd = new NpgsqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("conductedTestId", conductedTestId);
                    cmd.Parameters.AddWithValue("studentId", studentId);

                    using (var reader = cmd.ExecuteReader())
                    {
                        var table = new DataTable();
                        table.Columns.Add("Результат", typeof(string));

                        if (reader.Read())
                        {
                            var result = reader["Result"]?.ToString();
                            table.Rows.Add(result);
                        }

                        dgvFinalResults.DataSource = table;
                        dgvFinalResults.AllowUserToAddRows = false;
                    }
                }
            }
        }
        private void CustomizeGridView()
        {
            // Тест

            // Растягиваем столбцы и строки на всё поле
            dgvTests.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvTests.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;

            dgvTests.CellBorderStyle = DataGridViewCellBorderStyle.None; // Убирает границы ячеек
            dgvTests.AdvancedColumnHeadersBorderStyle.All = DataGridViewAdvancedCellBorderStyle.None; // Убирает границы заголовков

            dgvTests.BorderStyle = BorderStyle.None;  // Убираем рамку
            dgvTests.BackgroundColor = Color.FromArgb(240, 240, 240);   // Фон таблицы
            dgvTests.DefaultCellStyle.BackColor = Color.FromArgb(161, 204, 174);
            dgvTests.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(240, 240, 240);
            dgvTests.DefaultCellStyle.ForeColor = Color.Black;
            dgvTests.DefaultCellStyle.Font = new Font("Bahnschrift", 14);
            dgvTests.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dgvTests.DefaultCellStyle.Padding = new Padding(10, 0, 0, 0); // отступ слева

            dgvTests.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(240, 240, 240);
            dgvTests.ColumnHeadersDefaultCellStyle.ForeColor = Color.Black;
            dgvTests.ColumnHeadersDefaultCellStyle.Font = new Font("Bahnschrift", 14, FontStyle.Bold);

            dgvTests.EnableHeadersVisualStyles = false;
            dgvTests.RowHeadersVisible = false;  // Убираем левый заголовок строк
            dgvTests.AllowUserToResizeRows = false;

            dgvTests.GridColor = Color.Gainsboro; // Тонкие линии сетки
            dgvTests.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;

            dgvTests.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvTests.DefaultCellStyle.SelectionBackColor = Color.FromArgb(0, 223, 130);
            dgvTests.DefaultCellStyle.SelectionForeColor = Color.White;

            // Убираем выделение заголовков столбцов при выборе ячейки
            dgvTests.ColumnHeadersDefaultCellStyle.SelectionBackColor = dgvTests.ColumnHeadersDefaultCellStyle.BackColor;
            dgvTests.ColumnHeadersDefaultCellStyle.SelectionForeColor = dgvTests.ColumnHeadersDefaultCellStyle.ForeColor;

            // Убираем возможность сортировки для всех столбцов (если нужно)
            foreach (DataGridViewColumn column in dgvTests.Columns)
            {
                column.SortMode = DataGridViewColumnSortMode.NotSortable;
            }

            // Характеристики

            // Растягиваем столбцы и строки на всё поле
            dgvCharacteristics.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvCharacteristics.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;

            dgvCharacteristics.CellBorderStyle = DataGridViewCellBorderStyle.None; // Убирает границы ячеек
            dgvCharacteristics.AdvancedColumnHeadersBorderStyle.All = DataGridViewAdvancedCellBorderStyle.None; // Убирает границы заголовков

            dgvCharacteristics.BorderStyle = BorderStyle.None;  // Убираем рамку
            dgvCharacteristics.BackgroundColor = Color.FromArgb(240, 240, 240);   // Фон таблицы
            dgvCharacteristics.DefaultCellStyle.BackColor = Color.FromArgb(161, 204, 174);
            dgvCharacteristics.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(240, 240, 240);
            dgvCharacteristics.DefaultCellStyle.ForeColor = Color.Black;
            dgvCharacteristics.DefaultCellStyle.Font = new Font("Bahnschrift", 14);
            dgvCharacteristics.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dgvCharacteristics.DefaultCellStyle.Padding = new Padding(10, 0, 0, 0); // отступ слева

            dgvCharacteristics.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(240, 240, 240);
            dgvCharacteristics.ColumnHeadersDefaultCellStyle.ForeColor = Color.Black;
            dgvCharacteristics.ColumnHeadersDefaultCellStyle.Font = new Font("Bahnschrift", 14, FontStyle.Bold);

            dgvCharacteristics.EnableHeadersVisualStyles = false;
            dgvCharacteristics.RowHeadersVisible = false;  // Убираем левый заголовок строк
            dgvCharacteristics.AllowUserToResizeRows = false;

            dgvCharacteristics.GridColor = Color.Gainsboro; // Тонкие линии сетки
            dgvCharacteristics.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;

            dgvCharacteristics.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvCharacteristics.DefaultCellStyle.SelectionBackColor = Color.FromArgb(0, 223, 130);
            dgvCharacteristics.DefaultCellStyle.SelectionForeColor = Color.White;

            // Убираем выделение заголовков столбцов при выборе ячейки
            dgvCharacteristics.ColumnHeadersDefaultCellStyle.SelectionBackColor = dgvCharacteristics.ColumnHeadersDefaultCellStyle.BackColor;
            dgvCharacteristics.ColumnHeadersDefaultCellStyle.SelectionForeColor = dgvCharacteristics.ColumnHeadersDefaultCellStyle.ForeColor;

            // Убираем возможность сортировки для всех столбцов (если нужно)
            foreach (DataGridViewColumn column in dgvCharacteristics.Columns)
            {
                column.SortMode = DataGridViewColumnSortMode.NotSortable;
            }

            //Итоги
            // Растягиваем столбцы и строки на всё поле
            dgvFinalResults.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvFinalResults.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;

            dgvFinalResults.CellBorderStyle = DataGridViewCellBorderStyle.None; // Убирает границы ячеек
            dgvFinalResults.AdvancedColumnHeadersBorderStyle.All = DataGridViewAdvancedCellBorderStyle.None; // Убирает границы заголовков

            dgvFinalResults.BorderStyle = BorderStyle.None;  // Убираем рамку
            dgvFinalResults.BackgroundColor = Color.FromArgb(240, 240, 240);   // Фон таблицы
            dgvFinalResults.DefaultCellStyle.BackColor = Color.FromArgb(161, 204, 174);
            dgvFinalResults.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(240, 240, 240);
            dgvFinalResults.DefaultCellStyle.ForeColor = Color.Black;
            dgvFinalResults.DefaultCellStyle.Font = new Font("Bahnschrift", 14);
            dgvFinalResults.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dgvFinalResults.DefaultCellStyle.Padding = new Padding(10, 0, 0, 0); // отступ слева

            dgvFinalResults.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(240, 240, 240);
            dgvFinalResults.ColumnHeadersDefaultCellStyle.ForeColor = Color.Black;
            dgvFinalResults.ColumnHeadersDefaultCellStyle.Font = new Font("Bahnschrift", 14, FontStyle.Bold);

            dgvFinalResults.EnableHeadersVisualStyles = false;
            dgvFinalResults.RowHeadersVisible = false;  // Убираем левый заголовок строк
            dgvFinalResults.AllowUserToResizeRows = false;

            dgvFinalResults.GridColor = Color.Gainsboro; // Тонкие линии сетки
            dgvFinalResults.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;

            dgvFinalResults.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvFinalResults.DefaultCellStyle.SelectionBackColor = Color.FromArgb(0, 223, 130);
            dgvFinalResults.DefaultCellStyle.SelectionForeColor = Color.White;

            // Убираем выделение заголовков столбцов при выборе ячейки
            dgvFinalResults.ColumnHeadersDefaultCellStyle.SelectionBackColor = dgvFinalResults.ColumnHeadersDefaultCellStyle.BackColor;
            dgvFinalResults.ColumnHeadersDefaultCellStyle.SelectionForeColor = dgvFinalResults.ColumnHeadersDefaultCellStyle.ForeColor;

            // Убираем возможность сортировки для всех столбцов (если нужно)
            foreach (DataGridViewColumn column in dgvFinalResults.Columns)
            {
                column.SortMode = DataGridViewColumnSortMode.NotSortable;
            }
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

    }
}
