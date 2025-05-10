using Microsoft.VisualBasic;
using Npgsql;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Reflection.PortableExecutable;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Linq;
using static SkiaSharp.HarfBuzz.SKShaper;

namespace Diagnostics
{
    public partial class AddConTestForm : Form
    {
        private Panel titleBar;
        private Button closeButton;
        private Button minimizeButton;
        private PictureBox appIcon;
        private Label titleLabel;
        private Point lastPoint;

        public event EventHandler AddConTestFormClosed;

        private string connectionString = "Server=localhost;Port=5432;Database=Diagnostics;UserId=postgres;Password=PastFutur27;";
        private List<int> characteristicIds = new List<int>();
        private List<int> studentIds = new List<int>();
        private int? sumCharacteristicColumnIndex = null;
        private List<(string Label, double Min, double Max)> resultRanges = new();

        public AddConTestForm()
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
                Image = new Bitmap(Image.FromFile(Path.Combine(Application.StartupPath, "Resources", "test.png")), new Size(48, 48)),
                Size = new Size(48, 48),
                SizeMode = PictureBoxSizeMode.StretchImage,
                Location = new Point(5, 5) 
            };
            titleBar.Controls.Add(appIcon);

            // Текст рядом с иконкой
            titleLabel = new Label
            {
                Text = "Добавление пройденного теста",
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

            LoadTests();
            LoadClasses();
            CustomizeTestsGridView();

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

        private void CustomizeTestsGridView()
        {
            // Растягиваем столбцы и строки на всё поле
            //dgvResults.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvStudents.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
            //dgvResults.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
            dgvStudents.RowTemplate.Height = 50;
            dgvStudents.BorderStyle = System.Windows.Forms.BorderStyle.None;  // Убираем рамку
            dgvStudents.BackgroundColor = Color.FromArgb(240, 240, 240);   // Фон таблицы
            dgvStudents.DefaultCellStyle.BackColor = Color.FromArgb(161, 204, 174);
            dgvStudents.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(240, 240, 240);
            dgvStudents.DefaultCellStyle.ForeColor = Color.Black;
            dgvStudents.DefaultCellStyle.Font = new System.Drawing.Font("Bahnschrift", 12);
            dgvStudents.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dgvStudents.DefaultCellStyle.Padding = new Padding(10, 0, 0, 0); // отступ слева

            dgvStudents.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(240, 240, 240);
            dgvStudents.ColumnHeadersDefaultCellStyle.ForeColor = Color.Black;
            dgvStudents.ColumnHeadersDefaultCellStyle.Font = new System.Drawing.Font("Bahnschrift", 12, FontStyle.Bold);
            dgvStudents.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;

            dgvStudents.EnableHeadersVisualStyles = false;
            dgvStudents.RowHeadersVisible = false;  // Убираем левый заголовок строк
            dgvStudents.AllowUserToResizeRows = false;

            dgvStudents.GridColor = Color.Gainsboro; // Тонкие линии сетки

            dgvStudents.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvStudents.DefaultCellStyle.SelectionBackColor = Color.FromArgb(0, 223, 130);
            dgvStudents.DefaultCellStyle.SelectionForeColor = Color.Black;

            // Убираем выделение заголовков столбцов при выборе ячейки
            dgvStudents.ColumnHeadersDefaultCellStyle.SelectionBackColor = dgvStudents.ColumnHeadersDefaultCellStyle.BackColor;
            dgvStudents.ColumnHeadersDefaultCellStyle.SelectionForeColor = dgvStudents.ColumnHeadersDefaultCellStyle.ForeColor;

            // Убираем возможность сортировки для всех столбцов (если нужно)
            foreach (DataGridViewColumn column in dgvStudents.Columns)
            {
                column.SortMode = DataGridViewColumnSortMode.NotSortable;
            }

            // Растягиваем столбцы и строки на всё поле
            dgvFinalResults.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            //dgvFinalResults.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
            //dgvFinalResults.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
            dgvFinalResults.RowTemplate.Height = 50;
            dgvFinalResults.BorderStyle = System.Windows.Forms.BorderStyle.None;  // Убираем рамку
            dgvFinalResults.BackgroundColor = Color.FromArgb(240, 240, 240);   // Фон таблицы
            dgvFinalResults.DefaultCellStyle.BackColor = Color.FromArgb(161, 204, 174);
            dgvFinalResults.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(240, 240, 240);
            dgvFinalResults.DefaultCellStyle.ForeColor = Color.Black;
            dgvFinalResults.DefaultCellStyle.Font = new System.Drawing.Font("Bahnschrift", 12);
            dgvFinalResults.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dgvFinalResults.DefaultCellStyle.Padding = new Padding(10, 0, 0, 0); // отступ слева

            dgvFinalResults.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(240, 240, 240);
            dgvFinalResults.ColumnHeadersDefaultCellStyle.ForeColor = Color.Black;
            dgvFinalResults.ColumnHeadersDefaultCellStyle.Font = new System.Drawing.Font("Bahnschrift", 12, FontStyle.Bold);
            dgvFinalResults.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;

            dgvFinalResults.EnableHeadersVisualStyles = false;
            dgvFinalResults.RowHeadersVisible = false;  // Убираем левый заголовок строк
            dgvFinalResults.AllowUserToResizeRows = false;

            dgvFinalResults.GridColor = Color.Gainsboro; // Тонкие линии сетки

            dgvFinalResults.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvFinalResults.DefaultCellStyle.SelectionBackColor = Color.FromArgb(0, 223, 130);
            dgvFinalResults.DefaultCellStyle.SelectionForeColor = Color.Black;

            // Убираем выделение заголовков столбцов при выборе ячейки
            dgvFinalResults.ColumnHeadersDefaultCellStyle.SelectionBackColor = dgvFinalResults.ColumnHeadersDefaultCellStyle.BackColor;
            dgvFinalResults.ColumnHeadersDefaultCellStyle.SelectionForeColor = dgvFinalResults.ColumnHeadersDefaultCellStyle.ForeColor;

            // Убираем возможность сортировки для всех столбцов (если нужно)
            foreach (DataGridViewColumn column in dgvFinalResults.Columns)
            {
                column.SortMode = DataGridViewColumnSortMode.NotSortable;
            }
            dgvFinalResults.AllowUserToAddRows = false;

            // Синхронизация высоты заголовков
            dgvFinalResults.ColumnHeadersHeight = dgvStudents.ColumnHeadersHeight;
            dgvFinalResults.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvStudents.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;

            // Синхронизация высоты строк
            dgvFinalResults.RowTemplate.Height = dgvStudents.RowTemplate.Height;
            dgvFinalResults.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.None;
        }
        private void LoadTests()
        {
            using (var conn = new NpgsqlConnection(connectionString))
            {
                try
                {
                    conn.Open();

                    string query = "SELECT \"TestName\" FROM \"Tests\" WHERE \"isActive\" = TRUE";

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

                    string query = "SELECT \"ClassNum\" FROM \"Classes\" WHERE \"isActive\" = TRUE ORDER BY \"ClassNum\" ";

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
            dgvFinalResults.Columns.Clear();
            if (ClassComboBox.SelectedItem is not null)
            {
                LoadTable();
            }
        }

        private void InitializeFinalResultsTable()
        {
            if (dgvFinalResults.Columns.Count == 0)
            {
                var column = new DataGridViewComboBoxColumn
                {
                    Name = "FinalResult",
                    HeaderText = "Итог",
                    FlatStyle = FlatStyle.Flat,
                    DisplayStyle = DataGridViewComboBoxDisplayStyle.DropDownButton
                };

                // Добавляем варианты, если нужно заранее
                foreach (var (label, _, _) in resultRanges)
                {
                    column.Items.Add(label);
                }
                dgvFinalResults.Columns.Add(column);

                // Синхронизируем количество строк в итоговой таблице
                dgvFinalResults.Rows.Clear();
                for (int i = 0; i < dgvStudents.Rows.Count; i++)
                {
                    dgvFinalResults.Rows.Add();
                }
            }
        }

        private void LoadResultRanges(int testId)
        {
            resultRanges.Clear();

            using (var connection = new NpgsqlConnection(connectionString))
            {
                connection.Open();
                var query = "SELECT \"Label\", \"MinValue\", \"MaxValue\" FROM \"ResultRanges\" WHERE \"TestID\" = @testId";
                var command = new NpgsqlCommand(query, connection);
                command.Parameters.AddWithValue("testId", testId);
                var reader = command.ExecuteReader();

                while (reader.Read())
                {
                    var label = reader.GetString(0);
                    var min = reader.IsDBNull(1) ? double.MinValue : reader.GetDouble(1);
                    var max = reader.IsDBNull(2) ? double.MaxValue : reader.GetDouble(2);
                    resultRanges.Add((label, min, max));
                }
            }
        }

        private string GetFinalLabelFromSum(double sum)
        {
            foreach (var (Label, Min, Max) in resultRanges)
            {
                if (sum >= Min && sum <= Max)
                    return Label;
            }
            return ""; // если не найдено
        }

        //private void DgvFinalResults_EditingControlShowing(object sender, DataGridViewEditingControlShowingEventArgs e)
        //{
            //if (dgvFinalResults.CurrentCell.ColumnIndex == 1 && e.Control is ComboBox cb)
            //{
                //cb.Items.Clear();
                //foreach (var (label, _, _) in resultRanges)
                    //cb.Items.Add(label);
            //}
        //}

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

                int? sumCharId = null;
                string sumCharName = "";

                while (reader.Read())
                {
                    int characteristicId = reader.GetInt32(0);
                    string characteristicName = reader.GetString(1);

                    if (characteristicName.Trim().ToLower() == "сумма")
                    {
                        sumCharId = characteristicId;
                        sumCharName = characteristicName;
                        continue; // пока пропускаем, добавим в конце
                    }

                    characteristicIds.Add(characteristicId);
                    string columnName = $"Characteristic_{characteristicId}";
                    dgvStudents.Columns.Add(columnName, characteristicName);
                }

                // Добавляем "Сумма" в конце
                if (sumCharId.HasValue)
                {
                    characteristicIds.Add(sumCharId.Value);
                    string columnName = $"Characteristic_{sumCharId.Value}";
                    int colIndex = dgvStudents.Columns.Add(columnName, sumCharName);
                    sumCharacteristicColumnIndex = colIndex;
                    dgvStudents.Columns[colIndex].DefaultCellStyle.BackColor = Color.LightGray;
                }
                else
                {
                    sumCharacteristicColumnIndex = null;
                }
            }

            dgvStudents.CellValueChanged += DgvStudents_CellValueChanged;
            dgvStudents.EditingControlShowing += DgvStudents_EditingControlShowing;
        }

        private void DgvStudents_EditingControlShowing(object? sender, DataGridViewEditingControlShowingEventArgs e)
        {
            if (e.Control is TextBox tb)
            {
                tb.TextChanged -= TextBox_TextChanged;
                tb.TextChanged += TextBox_TextChanged;
            }
        }

        private void TextBox_TextChanged(object? sender, EventArgs e)
        {
            dgvStudents.CommitEdit(DataGridViewDataErrorContexts.Commit);
        }

        private void DgvStudents_CellValueChanged(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            double sum = 0;

            foreach (DataGridViewCell cell in dgvStudents.Rows[e.RowIndex].Cells)
            {
                var column = cell.OwningColumn;

                // Пропускаем колонку с суммой (по названию) и с ФИО
                if (column.HeaderText?.Trim().ToLower() == "сумма" ||
                    column.Name == "StudentName" ||
                    cell.ColumnIndex == 0)
                    continue;

                if (double.TryParse(Convert.ToString(cell.Value), out double val))
                {
                    sum += val;
                }
            }

            // Обновляем ячейку с "Сумма"
            foreach (DataGridViewCell cell in dgvStudents.Rows[e.RowIndex].Cells)
            {
                if (cell.OwningColumn.HeaderText?.Trim().ToLower() == "сумма")
                {
                    cell.Value = sum.ToString("0.##");
                    break;
                }
            }

            // После подсчёта суммы
            foreach (DataGridViewColumn column in dgvStudents.Columns)
            {
                if (column.HeaderText?.Trim().ToLower() == "сумма")
                {
                    var sumCell = dgvStudents.Rows[e.RowIndex].Cells[column.Index];
                    if (double.TryParse(Convert.ToString(sumCell.Value), out double sumValue))
                    {
                        string finalLabel = GetFinalLabelFromSum(sumValue);

                        // Проверка, есть ли соответствующая строка в dgvFinalResults
                        if (e.RowIndex < dgvFinalResults.Rows.Count)
                        {
                            dgvFinalResults.Rows[e.RowIndex].Cells["FinalResult"].Value = finalLabel;
                        }
                    }
                    break;
                }
            }
        }

        private void ClassComboBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            dgvFinalResults.Columns.Clear();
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
                var query = "SELECT \"StudentID\", CONCAT(\"Surname\", ' ', \"Name\", ' ', \"Patronymic\") AS \"FullName\" FROM \"Students\" WHERE \"ClassID\" = @classId ORDER BY \"Surname\"";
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

            if (!dgvStudents.Columns.Contains("RowNumber"))
            {
                var numberColumn = new DataGridViewTextBoxColumn
                {
                    Name = "RowNumber",
                    HeaderText = "№",
                    ReadOnly = true,
                };

                dgvStudents.Columns.Insert(0, numberColumn);
            }

            for (int i = 0; i < dgvStudents.Rows.Count; i++)
            {
                dgvStudents.Rows[i].Cells["RowNumber"].Value = (i + 1).ToString();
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
            LoadResultRanges(TestID);
            LoadStudents(ClassID);
            dgvStudents.AllowUserToAddRows = false;
            InitializeFinalResultsTable();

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

                            string finalResult = dgvFinalResults.Rows[studentIndex].Cells["FinalResult"].Value?.ToString();
                            string insertResultQuery = "INSERT INTO \"Results\" (\"StudentID\", \"ConductedTestID\", \"Result\") VALUES (@studentId, @conductedTestId, @result) RETURNING \"ResultID\"";
                            int resultId;
                            using (var cmd = new NpgsqlCommand(insertResultQuery, connection))
                            {
                                cmd.Parameters.AddWithValue("studentId", studentId);
                                cmd.Parameters.AddWithValue("conductedTestId", conductedTestId);
                                cmd.Parameters.AddWithValue("result", finalResult ?? (object)DBNull.Value);
                                resultId = (int)cmd.ExecuteScalar();
                            }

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

        }

        private void ClearForm()
        {
            TestComboBox.SelectedIndex = 0;
            ClassComboBox.SelectedIndex = 0;
            DateOfPassDateTimePicker.Value = DateTime.Now;
            CommentTextBox.Clear();
            dgvStudents.Columns.Clear();
            dgvFinalResults.Columns.Clear();
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            base.OnFormClosed(e);
            // Вызов события при закрытии формы
            AddConTestFormClosed?.Invoke(this, EventArgs.Empty);
        }

        private void AddConTestForm_Load(object sender, EventArgs e)
        {
            ApplyButtonStyle(this);
        }

        private void ApplyButtonStyle(Control parent)
        {
            foreach (Control ctrl in parent.Controls)
            {
                if (ctrl is Button btn)
                {
                    btn.FlatStyle = FlatStyle.Flat;
                    btn.FlatAppearance.BorderSize = 0;
                    btn.ForeColor = Color.White;
                    btn.Font = new Font("Segoe UI", 12, FontStyle.Bold);
                    btn.Cursor = Cursors.Hand;
                    btn.FlatAppearance.MouseOverBackColor = Color.FromArgb(65, 65, 65); // Серый при наведении
                    btn.FlatAppearance.MouseDownBackColor = Color.FromArgb(85, 85, 85); // Серый при нажатии
                }

                // Если есть вложенные элементы (панели, группы и т. д.)
                if (ctrl.HasChildren)
                {
                    ApplyButtonStyle(ctrl);
                }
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
