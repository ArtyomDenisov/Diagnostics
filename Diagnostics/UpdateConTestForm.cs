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
using System.Xml.Linq;

namespace Diagnostics
{
    public partial class UpdateConTestForm : Form
    {
        // Событие для уведомления о закрытии формы
        public event EventHandler UpdateConTestFormClosed;

        private string connectionString = "Server=localhost;Port=5432;Database=Diagnostics;UserId=postgres;Password=PastFutur27;";
        private int conductedTestId;
        private DataTable characteristics;

        public UpdateConTestForm(int conductedTestId)
        {
            InitializeComponent();
            this.Font = new Font("Segoe UI", 10, FontStyle.Regular);

            this.conductedTestId = conductedTestId;
            LoadConductedTestDetails();
        }

        private void LoadConductedTestDetails()
        {
            using (var connection = new NpgsqlConnection(connectionString))
            {
                connection.Open();

                // Загрузка основных данных проведённого теста
                var query = "SELECT \"Tests\".\"TestName\", \"Classes\".\"ClassNum\", \"Classes\".\"Year\", \"ConductedTests\".\"Comment\", \"ConductedTests\".\"DateOfPass\" FROM \"ConductedTests\" JOIN \"Tests\" ON \"ConductedTests\".\"TestID\" = \"Tests\".\"TestID\" JOIN \"Classes\" ON \"ConductedTests\".\"ClassID\" = \"Classes\".\"ClassID\" WHERE \"ConductedTests\".\"ConductedTestID\" = @conductedTestId";
                using (var command = new NpgsqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("conductedTestId", conductedTestId);
                    using (var reader = command.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            lblTestName.Text = reader.GetString(0);
                            lblClassName.Text = reader.GetString(1);
                            CommentTextBox.Text = reader.GetString(3);
                        }

                        if (!reader.IsDBNull(4))
                        {
                            DateOfPassDateTimePicker.Value = reader.GetDateTime(4);
                        }

                    }
                }

                // Загрузка характеристик теста
                query = "SELECT \"CharacteristicID\", \"CharacteristicName\" FROM \"TestCharacteristics\" WHERE \"TestID\" = (SELECT \"TestID\" FROM \"ConductedTests\" WHERE \"ConductedTestID\" = @conductedTestId)";
                using (var cmd = new NpgsqlCommand(query, connection))
                {
                    cmd.Parameters.AddWithValue("conductedTestId", conductedTestId);
                    var adapter = new NpgsqlDataAdapter(cmd);
                    characteristics = new DataTable();
                    adapter.Fill(characteristics);
                }

                // Загрузка учеников и их результатов
                LoadResults();
            }
        }

        private void LoadResults()
        {
            using (var connection = new NpgsqlConnection(connectionString))
            {
                connection.Open();

                var query = "SELECT \"Students\".\"StudentID\", " +
                            "CONCAT(\"Students\".\"Surname\", ' ', \"Students\".\"Name\", ' ', \"Students\".\"Patronymic\") AS \"StudentName\", " +
                            "\"Results\".\"ResultID\" " +
                            "FROM \"Students\" " +
                            "JOIN \"Results\" ON \"Students\".\"StudentID\" = \"Results\".\"StudentID\" " +
                            "WHERE \"Results\".\"ConductedTestID\" = @conductedTestId";

                using (var command = new NpgsqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("conductedTestId", conductedTestId);
                    var adapter = new NpgsqlDataAdapter(command);
                    var studentResultsTable = new DataTable();
                    adapter.Fill(studentResultsTable);

                    // Очищаем DataGridView перед добавлением данных
                    dgvResults.Columns.Clear();
                    dgvResults.Rows.Clear();

                    // Добавляем колонку для хранения ID результата (скрытая)
                    dgvResults.Columns.Add("ResultID", "ResultID");
                    dgvResults.Columns["ResultID"].Visible = false;

                    // Добавляем колонку для ФИО
                    dgvResults.Columns.Add("StudentName", "ФИО");

                    // Словарь для хранения ID характеристик и соответствующих колонок
                    Dictionary<int, string> characteristicColumns = new Dictionary<int, string>();

                    // Добавляем колонки характеристик
                    foreach (DataRow row in characteristics.Rows)
                    {
                        int characteristicId = (int)row["CharacteristicID"];
                        string characteristicName = row["CharacteristicName"].ToString();

                        string columnName = $"Characteristic_{characteristicId}";
                        dgvResults.Columns.Add(columnName, characteristicName);
                        characteristicColumns[characteristicId] = columnName;
                    }

                    // Заполняем строки
                    foreach (DataRow row in studentResultsTable.Rows)
                    {
                        int studentId = row.Field<int>("StudentID");
                        string studentName = row.Field<string>("StudentName");
                        int resultId = row.Field<int>("ResultID");

                        // Создаём массив значений для строки
                        object[] values = new object[dgvResults.Columns.Count];
                        values[0] = resultId; // ID результата (скрытый)
                        values[1] = studentName; // ФИО ученика

                        // Получаем характеристики ученика
                        var charQuery = "SELECT \"CharacteristicID\", \"Value\" FROM \"CharacteristicValues\" WHERE \"ResultID\" = @resultId";
                        using (var charCmd = new NpgsqlCommand(charQuery, connection))
                        {
                            charCmd.Parameters.AddWithValue("resultId", resultId);
                            using (var reader = charCmd.ExecuteReader())
                            {
                                while (reader.Read())
                                {
                                    int characteristicId = reader.GetInt32(0);
                                    string value = reader.IsDBNull(1) ? "" : reader.GetString(1);

                                    if (characteristicColumns.ContainsKey(characteristicId))
                                    {
                                        int columnIndex = dgvResults.Columns[characteristicColumns[characteristicId]].Index;
                                        values[columnIndex] = value;
                                    }
                                }
                            }
                        }

                        // Добавляем заполненную строку в таблицу
                        dgvResults.Rows.Add(values);
                    }
                }
            }

            // Запрещаем добавление новых строк пользователем
            dgvResults.AllowUserToAddRows = false;

            CustomizeTestsGridView();
        }

        private void CustomizeTestsGridView()
        {
            // Растягиваем столбцы и строки на всё поле
            dgvResults.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvResults.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;

            // Устанавливаем стиль текста
            dgvResults.DefaultCellStyle.Font = new Font("Arial", 12, FontStyle.Regular);
            dgvResults.ColumnHeadersDefaultCellStyle.Font = new Font("Arial", 12, FontStyle.Bold);
            dgvResults.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;

            // Изменяем стиль заголовков столбцов
            dgvResults.ColumnHeadersDefaultCellStyle.BackColor = Color.PaleGreen;
            dgvResults.ColumnHeadersDefaultCellStyle.ForeColor = Color.Black;
            dgvResults.EnableHeadersVisualStyles = false; // Отключаем системные стили заголовков

            // Задаём стиль для строк
            dgvResults.DefaultCellStyle.BackColor = Color.White;
            dgvResults.AlternatingRowsDefaultCellStyle.BackColor = Color.LightGray;

            // Увеличиваем высоту строк
            dgvResults.RowTemplate.Height = 30;

            // Убираем горизонтальные линии
            dgvResults.CellBorderStyle = DataGridViewCellBorderStyle.None;

            // Устанавливаем белый цвет для пустого пространства
            dgvResults.BackgroundColor = Color.White;

            // Задаём границы ячеек
            dgvResults.CellBorderStyle = DataGridViewCellBorderStyle.Single;
            dgvResults.GridColor = Color.Gray;

            // Отключаем выделение всего ряда при клике (по желанию)
            dgvResults.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvResults.MultiSelect = false;

            // Убираем выделение заголовков столбцов при выборе ячейки
            dgvResults.ColumnHeadersDefaultCellStyle.SelectionBackColor = dgvResults.ColumnHeadersDefaultCellStyle.BackColor;
            dgvResults.ColumnHeadersDefaultCellStyle.SelectionForeColor = dgvResults.ColumnHeadersDefaultCellStyle.ForeColor;
        }

        private void AddNewConTestButton_Click(object sender, EventArgs e)
        {
            using (var connection = new NpgsqlConnection(connectionString))
            {
                connection.Open();
                using (var transaction = connection.BeginTransaction())
                {
                    try
                    {
                        // Обновляем комментарий
                        var updateQuery = "UPDATE \"ConductedTests\" SET \"Comment\" = @comment, \"DateOfPass\" = @dateOfPass WHERE \"ConductedTestID\" = @conductedTestId";
                        using (var cmd = new NpgsqlCommand(updateQuery, connection))
                        {
                            cmd.Parameters.AddWithValue("comment", CommentTextBox.Text);
                            cmd.Parameters.AddWithValue("dateOfPass", DateOfPassDateTimePicker.Value);
                            cmd.Parameters.AddWithValue("conductedTestId", conductedTestId);
                            cmd.ExecuteNonQuery();
                        }

                        // Обновляем результаты
                        foreach (DataGridViewRow row in dgvResults.Rows)
                        {
                            if (row.IsNewRow) continue;

                            int resultId = (int)row.Cells["ResultID"].Value;

                            foreach (DataRow characteristic in characteristics.Rows)
                            {
                                int characteristicId = (int)characteristic["CharacteristicID"];
                                string value = row.Cells[$"Characteristic_{characteristicId}"].Value?.ToString();

                                var updateCharacteristicValueQuery = "UPDATE \"CharacteristicValues\" SET \"Value\" = @value WHERE \"ResultID\" = @resultId AND \"CharacteristicID\" = @characteristicId";
                                using (var cmd = new NpgsqlCommand(updateCharacteristicValueQuery, connection))
                                {
                                    cmd.Parameters.AddWithValue("value", value ?? (object)DBNull.Value);
                                    cmd.Parameters.AddWithValue("resultId", resultId);
                                    cmd.Parameters.AddWithValue("characteristicId", characteristicId);
                                    cmd.ExecuteNonQuery();
                                }
                            }
                        }

                        transaction.Commit();
                        MessageBox.Show("Данные успешно сохранены.", "Успех");
                    }
                    catch (Exception ex)
                    {
                        transaction.Rollback();
                        MessageBox.Show($"Ошибка при сохранении: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            base.OnFormClosed(e);
            // Вызов события при закрытии формы
            UpdateConTestFormClosed?.Invoke(this, EventArgs.Empty);
        }
    }
    
}
