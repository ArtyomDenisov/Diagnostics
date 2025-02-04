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
        // Событие для уведомления о закрытии формы
        public event EventHandler StudentResultsFormClosed;

        private int studentId;

        private string connectionString = "Server=localhost;Port=5432;Database=Diagnostics;UserId=postgres;Password=PastFutur27;";

        public StudentResultsForm(int studentId)
        {
            InitializeComponent();
            this.Font = new Font("Segoe UI", 10, FontStyle.Regular);

            // Настройка внешнего вида таблицы
            CustomizeGridView();

            this.studentId = studentId;
            LoadStudentInfo();
            LoadTests();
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

        private void CustomizeGridView()
        {
            // Растягиваем столбцы и строки на всё поле
            dgvTests.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvTests.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;

            // Устанавливаем стиль текста
            dgvTests.DefaultCellStyle.Font = new Font("Arial", 12, FontStyle.Regular);
            dgvTests.ColumnHeadersDefaultCellStyle.Font = new Font("Arial", 12, FontStyle.Bold);
            dgvTests.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;

            // Изменяем стиль заголовков столбцов
            dgvTests.ColumnHeadersDefaultCellStyle.BackColor = Color.PaleGreen;
            dgvTests.ColumnHeadersDefaultCellStyle.ForeColor = Color.Black;
            dgvTests.EnableHeadersVisualStyles = false; // Отключаем системные стили заголовков

            // Задаём стиль для строк
            dgvTests.DefaultCellStyle.BackColor = Color.White;
            dgvTests.AlternatingRowsDefaultCellStyle.BackColor = Color.LightGray;

            // Увеличиваем высоту строк
            dgvTests.RowTemplate.Height = 30;

            // Убираем горизонтальные линии
            dgvTests.CellBorderStyle = DataGridViewCellBorderStyle.None;

            // Устанавливаем белый цвет для пустого пространства
            dgvTests.BackgroundColor = Color.White;

            // Задаём границы ячеек
            dgvTests.CellBorderStyle = DataGridViewCellBorderStyle.Single;
            dgvTests.GridColor = Color.Gray;

            // Отключаем выделение всего ряда при клике (по желанию)
            dgvTests.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvTests.MultiSelect = false;

            // Убираем выделение заголовков столбцов при выборе ячейки
            dgvTests.ColumnHeadersDefaultCellStyle.SelectionBackColor = dgvTests.ColumnHeadersDefaultCellStyle.BackColor;
            dgvTests.ColumnHeadersDefaultCellStyle.SelectionForeColor = dgvTests.ColumnHeadersDefaultCellStyle.ForeColor;

            // Растягиваем столбцы и строки на всё поле
            dgvCharacteristics.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvCharacteristics.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;

            // Устанавливаем стиль текста
            dgvCharacteristics.DefaultCellStyle.Font = new Font("Arial", 12, FontStyle.Regular);
            dgvCharacteristics.ColumnHeadersDefaultCellStyle.Font = new Font("Arial", 12, FontStyle.Bold);
            dgvCharacteristics.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;

            // Изменяем стиль заголовков столбцов
            dgvCharacteristics.ColumnHeadersDefaultCellStyle.BackColor = Color.LightGreen;
            dgvCharacteristics.ColumnHeadersDefaultCellStyle.ForeColor = Color.Black;
            dgvCharacteristics.EnableHeadersVisualStyles = false; // Отключаем системные стили заголовков

            // Задаём стиль для строк
            dgvCharacteristics.DefaultCellStyle.BackColor = Color.White;
            dgvCharacteristics.AlternatingRowsDefaultCellStyle.BackColor = Color.LightGray;

            // Увеличиваем высоту строк
            dgvCharacteristics.RowTemplate.Height = 30;

            // Убираем горизонтальные линии
            dgvCharacteristics.CellBorderStyle = DataGridViewCellBorderStyle.None;

            // Устанавливаем белый цвет для пустого пространства
            dgvCharacteristics.BackgroundColor = Color.White;

            // Задаём границы ячеек
            dgvCharacteristics.CellBorderStyle = DataGridViewCellBorderStyle.Single;
            dgvCharacteristics.GridColor = Color.Gray;

            // Отключаем выделение всего ряда при клике (по желанию)
            dgvCharacteristics.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvCharacteristics.MultiSelect = false;

            // Убираем выделение заголовков столбцов при выборе ячейки
            dgvCharacteristics.ColumnHeadersDefaultCellStyle.SelectionBackColor = dgvCharacteristics.ColumnHeadersDefaultCellStyle.BackColor;
            dgvCharacteristics.ColumnHeadersDefaultCellStyle.SelectionForeColor = dgvCharacteristics.ColumnHeadersDefaultCellStyle.ForeColor;
        }
    }
}
