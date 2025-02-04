using Microsoft.VisualBasic;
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
    public partial class AddConTestForm : Form
    {
        // Событие для уведомления о закрытии формы
        public event EventHandler AddConTestFormClosed;

        private string connectionString = "Server=localhost;Port=5432;Database=Diagnostics;UserId=postgres;Password=PastFutur27;";
        private List<int> characteristicIds = new List<int>();
        private List<int> studentIds = new List<int>();

        public AddConTestForm()
        {
            InitializeComponent();
            this.Font = new Font("Segoe UI", 10, FontStyle.Regular);

            // Настройка внешнего вида таблицы
            CustomizeTestsGridView();

            LoadTests();
            LoadClasses();
        }

        private void CustomizeTestsGridView()
        {
            // Растягиваем столбцы и строки на всё поле
            dgvStudents.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvStudents.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;

            // Устанавливаем стиль текста
            dgvStudents.DefaultCellStyle.Font = new Font("Arial", 12, FontStyle.Regular);
            dgvStudents.ColumnHeadersDefaultCellStyle.Font = new Font("Arial", 12, FontStyle.Bold);
            dgvStudents.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;

            // Изменяем стиль заголовков столбцов
            dgvStudents.ColumnHeadersDefaultCellStyle.BackColor = Color.PaleGreen;
            dgvStudents.ColumnHeadersDefaultCellStyle.ForeColor = Color.Black;
            dgvStudents.EnableHeadersVisualStyles = false; // Отключаем системные стили заголовков

            // Задаём стиль для строк
            dgvStudents.DefaultCellStyle.BackColor = Color.White;
            dgvStudents.AlternatingRowsDefaultCellStyle.BackColor = Color.LightGray;

            // Увеличиваем высоту строк
            dgvStudents.RowTemplate.Height = 30;

            // Убираем горизонтальные линии
            dgvStudents.CellBorderStyle = DataGridViewCellBorderStyle.None;

            // Устанавливаем белый цвет для пустого пространства
            dgvStudents.BackgroundColor = Color.White;

            // Задаём границы ячеек
            dgvStudents.CellBorderStyle = DataGridViewCellBorderStyle.Single;
            dgvStudents.GridColor = Color.Gray;

            // Отключаем выделение всего ряда при клике (по желанию)
            dgvStudents.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvStudents.MultiSelect = false;

            // Убираем выделение заголовков столбцов при выборе ячейки
            dgvStudents.ColumnHeadersDefaultCellStyle.SelectionBackColor = dgvStudents.ColumnHeadersDefaultCellStyle.BackColor;
            dgvStudents.ColumnHeadersDefaultCellStyle.SelectionForeColor = dgvStudents.ColumnHeadersDefaultCellStyle.ForeColor;

        }
        private void LoadTests()
        {
            using (var conn = new NpgsqlConnection(connectionString))
            {
                try
                {
                    conn.Open();

                    string query = "SELECT \"TestName\" FROM \"Tests\"";

                    using (var command = new NpgsqlCommand(query, conn))
                    using (var reader = command.ExecuteReader())
                    {
                        TestComboBox.Items.Clear();

                        while (reader.Read())
                        {
                            string TestName = reader.GetString(0);
                            TestComboBox.Items.Add(TestName);
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка при загрузке тестов: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }

            }
        }

        private void LoadClasses()
        {
            using (var conn = new NpgsqlConnection(connectionString))
            {
                try
                {
                    conn.Open();

                    string query = "SELECT \"ClassNum\" FROM \"Classes\" ORDER BY \"ClassNum\"";

                    using (var command = new NpgsqlCommand(query, conn))
                    using (var reader = command.ExecuteReader())
                    {
                        ClassComboBox.Items.Clear();

                        while (reader.Read())
                        {
                            string ClassNum = reader.GetString(0);
                            ClassComboBox.Items.Add(ClassNum);
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка при загрузке классов: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }

            }
        }

        private void TestComboBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (ClassComboBox.SelectedItem is not null)
            {
                LoadTable();
            }
        }
        
        private void LoadCharacteristics(int testId)
        {
            using (var connection = new NpgsqlConnection(connectionString))
            {
                connection.Open();
                var query = "SELECT \"CharacteristicID\", \"CharacteristicName\" FROM \"TestCharacteristics\" WHERE \"TestID\" = @testId";
                var command = new NpgsqlCommand(query, connection);
                command.Parameters.AddWithValue("testId", testId);
                var reader = command.ExecuteReader();

                characteristicIds.Clear();
                dgvStudents.Columns.Clear();
                dgvStudents.Columns.Add("StudentName", "ФИО");

                while (reader.Read())
                {
                    int characteristicId = reader.GetInt32(0);
                    string characteristicName = reader.GetString(1);
                    characteristicIds.Add(characteristicId);
                    dgvStudents.Columns.Add($"Characteristic_{characteristicId}", characteristicName);
                }
            }

        }

        private void ClassComboBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (TestComboBox.SelectedItem is not null)
            {
                LoadTable();
            }
        }

        private void LoadStudents(int classId)
        {
            using (var connection = new NpgsqlConnection(connectionString))
            {
                connection.Open();
                var query = "SELECT \"StudentID\", CONCAT(\"Surname\", ' ', \"Name\", ' ', \"Patronymic\") AS \"FullName\" FROM \"Students\" WHERE \"ClassID\" = @classId";
                var command = new NpgsqlCommand(query, connection);
                command.Parameters.AddWithValue("classId", classId);
                var reader = command.ExecuteReader();

                studentIds.Clear();
                dgvStudents.Rows.Clear();

                while (reader.Read())
                {
                    int studentId = reader.GetInt32(0);
                    string fullName = reader.GetString(1);
                    studentIds.Add(studentId);
                    dgvStudents.Rows.Add(fullName);
                }
            }
        }

        private int SelectClassID()
        {
            string Class = ClassComboBox.Text;

            using (var conn = new NpgsqlConnection(connectionString))
            {
                try
                {
                    conn.Open();

                    // Получение id класса
                    string classIdQuery = "SELECT \"ClassID\" FROM \"Classes\" WHERE \"ClassNum\" = @ClassNum";
                    int ClassID;

                    using (var command = new NpgsqlCommand(classIdQuery, conn))
                    {
                        command.Parameters.AddWithValue("@ClassNum", Class);

                        var result = command.ExecuteScalar();
                        if (result == null)
                        {
                            MessageBox.Show($"Класс \"{Class}\" не найден.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                        ClassID = Convert.ToInt32(result);
                    }

                    return ClassID;
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка при выполнении действия: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return -1;
                }

            }
        }

        private int SelectTestID()
        {
            string Test = TestComboBox.Text;

            using (var conn = new NpgsqlConnection(connectionString))
            {
                try
                {
                    conn.Open();

                    // Получение id тест
                    string testIdQuery = "SELECT \"TestID\" FROM \"Tests\" WHERE \"TestName\" = @TestName";
                    int TestID;

                    using (var command = new NpgsqlCommand(testIdQuery, conn))
                    {
                        command.Parameters.AddWithValue("@TestName", Test);

                        var result = command.ExecuteScalar();
                        if (result == null)
                        {
                            MessageBox.Show($"Тест \"{Test}\" не найден.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            
                        }
                        TestID = Convert.ToInt32(result);
                    }
                    return TestID;
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка при выполнении действия: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return -1;  
                }

            }
    
        }

        private void LoadTable()
        {
            int TestID = SelectTestID();
            int ClassID = SelectClassID();
            LoadCharacteristics(TestID);
            LoadStudents(ClassID);

            // Запрещаем добавление новых строк пользователем
            dgvStudents.AllowUserToAddRows = false;
        }

        private void AddNewConTestButton_Click(object sender, EventArgs e)
        {
            int testId = SelectTestID();
            int classId = SelectClassID();

            DateTime dateOfPass = DateOfPassDateTimePicker.Value;
            string comment = CommentTextBox.Text;

            using (var connection = new NpgsqlConnection(connectionString))
            {
                connection.Open();
                using (var transaction = connection.BeginTransaction())
                {
                    try
                    {
                        // Сохранение проведённого теста
                        string insertConductedTestQuery = "INSERT INTO \"ConductedTests\" (\"TestID\", \"ClassID\", \"DateOfPass\", \"Comment\") VALUES (@testId, @classId, @dateOfPass, @comment) RETURNING \"ConductedTestID\"";
                        int conductedTestId;
                        using (var cmd = new NpgsqlCommand(insertConductedTestQuery, connection))
                        {
                            cmd.Parameters.AddWithValue("testId", testId);
                            cmd.Parameters.AddWithValue("classId", classId);
                            cmd.Parameters.AddWithValue("dateOfPass", dateOfPass);
                            cmd.Parameters.AddWithValue("comment", comment);
                            conductedTestId = (int)cmd.ExecuteScalar();
                        }

                        // Сохранение результатов и значений характеристик
                        foreach (DataGridViewRow row in dgvStudents.Rows)
                        {
                            if (row.IsNewRow) continue;

                            int studentIndex = row.Index;
                            int studentId = studentIds[studentIndex];

                            // Insert into Results
                            string insertResultQuery = "INSERT INTO \"Results\" (\"StudentID\", \"ConductedTestID\", \"Result\") VALUES (@studentId, @conductedTestId, 1) RETURNING \"ResultID\"";
                            int resultId;
                            using (var cmd = new NpgsqlCommand(insertResultQuery, connection))
                            {
                                cmd.Parameters.AddWithValue("studentId", studentId);
                                cmd.Parameters.AddWithValue("conductedTestId", conductedTestId);
                                resultId = (int)cmd.ExecuteScalar();
                            }

                            // Insert into CharacteristicValues
                            foreach (var characteristicId in characteristicIds)
                            {
                                string columnName = $"Characteristic_{characteristicId}";
                                string value = row.Cells[columnName].Value?.ToString();

                                string insertValueQuery = "INSERT INTO \"CharacteristicValues\" (\"ResultID\", \"CharacteristicID\", \"Value\") VALUES (@resultId, @characteristicId, @value)";
                                using (var cmd = new NpgsqlCommand(insertValueQuery, connection))
                                {
                                    cmd.Parameters.AddWithValue("resultId", resultId);
                                    cmd.Parameters.AddWithValue("characteristicId", characteristicId);
                                    cmd.Parameters.AddWithValue("value", value ?? (object)DBNull.Value);
                                    cmd.ExecuteNonQuery();
                                }
                            }
                        }

                        transaction.Commit();
                        MessageBox.Show("Данные успешно сохранены.");
                        ClearForm();
                    }
                    catch (Exception ex)
                    {
                        transaction.Rollback();
                        MessageBox.Show($"Ошибка при сохранении: {ex.Message}");
                    }
                }
            }

            this.Close();
        }

        private void ClearForm()
        {
            TestComboBox.SelectedIndex = -1;
            ClassComboBox.SelectedIndex = -1;
            DateOfPassDateTimePicker.Value = DateTime.Now;
            CommentTextBox.Clear();
            dgvStudents.Columns.Clear();
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            base.OnFormClosed(e);
            // Вызов события при закрытии формы
            AddConTestFormClosed?.Invoke(this, EventArgs.Empty);
        }
    }

}
