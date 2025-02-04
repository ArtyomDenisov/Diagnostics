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
    public partial class MainForm : Form
    {
        string connString = "Server=localhost;Port=5432;Database=Diagnostics;UserId=postgres;Password=PastFutur27;";
        public MainForm()
        {
            InitializeComponent();
            this.Font = new Font("Segoe UI", 10, FontStyle.Regular);

            var conn = new NpgsqlConnection(connString);
            conn.Open();

            var query1 = "SELECT * FROM \"Classes\" ORDER BY \"ClassNum\"";
            var command1 = new NpgsqlCommand(query1, conn);
            var adapter1 = new NpgsqlDataAdapter(command1);
            var dataSet = new DataSet();
            adapter1.Fill(dataSet, "Classes");
            ClassesGridView.DataSource = dataSet.Tables["Classes"];

            // Скрываем первую колонку
            if (ClassesGridView.Columns.Count > 0)
            {
                ClassesGridView.Columns[0].Visible = false;
            }

            // Устанавливаем собственные названия столбцов
            if (ClassesGridView.Columns["ClassNum"] != null)
                ClassesGridView.Columns["ClassNum"].HeaderText = "Номер класса";

            if (ClassesGridView.Columns["Year"] != null)
                ClassesGridView.Columns["Year"].HeaderText = "Год";

            // Запрещаем добавление новых строк пользователем
            ClassesGridView.AllowUserToAddRows = false;

            // Настройка внешнего вида таблицы
            CustomizeClassesGridView();

            query1 = "SELECT * FROM \"Tests\"";
            command1 = new NpgsqlCommand(query1, conn);
            adapter1 = new NpgsqlDataAdapter(command1);
            dataSet = new DataSet();
            adapter1.Fill(dataSet, "Tests");
            TestsGridView.DataSource = dataSet.Tables["Tests"];

            // Скрываем первую колонку
            if (TestsGridView.Columns.Count > 0)
            {
                TestsGridView.Columns[0].Visible = false;
            }

            // Устанавливаем собственные названия столбцов
            if (TestsGridView.Columns["TestName"] != null)
                TestsGridView.Columns["TestName"].HeaderText = "Название теста";

            if (TestsGridView.Columns["TestDescription"] != null)
                TestsGridView.Columns["TestDescription"].HeaderText = "Описание";

            // Запрещаем добавление новых строк пользователем
            TestsGridView.AllowUserToAddRows = false;

            // Настройка внешнего вида таблицы
            CustomizeTestsGridView();

            query1 = "SELECT ct.*,c.\"ClassNum\",t.\"TestName\" FROM \"ConductedTests\" ct JOIN \"Classes\" c ON ct.\"ClassID\" = c.\"ClassID\" JOIN \"Tests\" t ON ct.\"TestID\" = t.\"TestID\"";
            command1 = new NpgsqlCommand(query1, conn);
            adapter1 = new NpgsqlDataAdapter(command1);
            dataSet = new DataSet();
            adapter1.Fill(dataSet, "ConductedTests");
            ConTestsGridView.DataSource = dataSet.Tables["ConductedTests"];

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

            // Запрещаем добавление новых строк пользователем
            ConTestsGridView.AllowUserToAddRows = false;

            // Настройка внешнего вида таблицы
            CustomizeConTestsGridView();
        }

        private void CustomizeClassesGridView()
        {
            // Растягиваем столбцы и строки на всё поле
            ClassesGridView.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            ClassesGridView.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;

            // Устанавливаем стиль текста
            ClassesGridView.DefaultCellStyle.Font = new Font("Segoe UI", 12, FontStyle.Regular);
            ClassesGridView.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 12, FontStyle.Bold);
            ClassesGridView.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;

            // Изменяем стиль заголовков столбцов
            ClassesGridView.ColumnHeadersDefaultCellStyle.BackColor = Color.PaleGreen;
            ClassesGridView.ColumnHeadersDefaultCellStyle.ForeColor = Color.Black;
            ClassesGridView.EnableHeadersVisualStyles = false; // Отключаем системные стили заголовков

            // Задаём стиль для строк
            ClassesGridView.DefaultCellStyle.BackColor = Color.White;
            ClassesGridView.AlternatingRowsDefaultCellStyle.BackColor = Color.LightGray;

            // Увеличиваем высоту строк
            ClassesGridView.RowTemplate.Height = 30;

            // Убираем горизонтальные линии
            ClassesGridView.CellBorderStyle = DataGridViewCellBorderStyle.None;

            // Устанавливаем белый цвет для пустого пространства
            ClassesGridView.BackgroundColor = Color.White;

            // Задаём границы ячеек
            ClassesGridView.CellBorderStyle = DataGridViewCellBorderStyle.Single;
            ClassesGridView.GridColor = Color.Gray;

            // Отключаем выделение всего ряда при клике (по желанию)
            ClassesGridView.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            ClassesGridView.MultiSelect = false;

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
            StudentsGridView.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;

            // Устанавливаем стиль текста
            StudentsGridView.DefaultCellStyle.Font = new Font("Segoe UI", 12, FontStyle.Regular);
            StudentsGridView.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 12, FontStyle.Bold);
            StudentsGridView.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;

            // Изменяем стиль заголовков столбцов
            StudentsGridView.ColumnHeadersDefaultCellStyle.BackColor = Color.PaleGreen;
            StudentsGridView.ColumnHeadersDefaultCellStyle.ForeColor = Color.Black;
            StudentsGridView.EnableHeadersVisualStyles = false; // Отключаем системные стили заголовков

            // Задаём стиль для строк
            StudentsGridView.DefaultCellStyle.BackColor = Color.White;
            StudentsGridView.AlternatingRowsDefaultCellStyle.BackColor = Color.LightGray;

            // Увеличиваем высоту строк
            StudentsGridView.RowTemplate.Height = 30;

            // Устанавливаем белый цвет для пустого пространства
            StudentsGridView.BackgroundColor = Color.White;

            // Задаём границы ячеек
            StudentsGridView.CellBorderStyle = DataGridViewCellBorderStyle.Single;
            StudentsGridView.GridColor = Color.Gray;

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
            // Растягиваем столбцы и строки на всё поле
            TestsGridView.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            TestsGridView.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;

            // Устанавливаем стиль текста
            TestsGridView.DefaultCellStyle.Font = new Font("Segoe UI", 12, FontStyle.Regular);
            TestsGridView.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 12, FontStyle.Bold);
            TestsGridView.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;

            // Изменяем стиль заголовков столбцов
            TestsGridView.ColumnHeadersDefaultCellStyle.BackColor = Color.PaleGreen;
            TestsGridView.ColumnHeadersDefaultCellStyle.ForeColor = Color.Black;
            TestsGridView.EnableHeadersVisualStyles = false; // Отключаем системные стили заголовков

            // Задаём стиль для строк
            TestsGridView.DefaultCellStyle.BackColor = Color.White;
            TestsGridView.AlternatingRowsDefaultCellStyle.BackColor = Color.LightGray;

            // Увеличиваем высоту строк
            TestsGridView.RowTemplate.Height = 30;

            // Убираем горизонтальные линии
            TestsGridView.CellBorderStyle = DataGridViewCellBorderStyle.None;

            // Устанавливаем белый цвет для пустого пространства
            TestsGridView.BackgroundColor = Color.White;

            // Задаём границы ячеек
            TestsGridView.CellBorderStyle = DataGridViewCellBorderStyle.Single;
            TestsGridView.GridColor = Color.Gray;

            // Отключаем выделение всего ряда при клике (по желанию)
            TestsGridView.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            TestsGridView.MultiSelect = false;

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
            // Растягиваем столбцы и строки на всё поле
            ConTestsGridView.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            ConTestsGridView.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;

            // Устанавливаем стиль текста
            ConTestsGridView.DefaultCellStyle.Font = new Font("Segoe UI", 12, FontStyle.Regular);
            ConTestsGridView.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 12, FontStyle.Bold);
            ConTestsGridView.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;

            // Изменяем стиль заголовков столбцов
            ConTestsGridView.ColumnHeadersDefaultCellStyle.BackColor = Color.PaleGreen;
            ConTestsGridView.ColumnHeadersDefaultCellStyle.ForeColor = Color.Black;
            ConTestsGridView.EnableHeadersVisualStyles = false; // Отключаем системные стили заголовков

            // Задаём стиль для строк
            ConTestsGridView.DefaultCellStyle.BackColor = Color.White;
            ConTestsGridView.AlternatingRowsDefaultCellStyle.BackColor = Color.LightGray;

            // Увеличиваем высоту строк
            ConTestsGridView.RowTemplate.Height = 30;

            // Убираем горизонтальные линии
            ConTestsGridView.CellBorderStyle = DataGridViewCellBorderStyle.None;

            // Устанавливаем белый цвет для пустого пространства
            ConTestsGridView.BackgroundColor = Color.White;

            // Задаём границы ячеек
            ConTestsGridView.CellBorderStyle = DataGridViewCellBorderStyle.Single;
            TestsGridView.GridColor = Color.Gray;

            // Отключаем выделение всего ряда при клике (по желанию)
            ConTestsGridView.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            ConTestsGridView.MultiSelect = false;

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
                //MessageBox.Show($"Выбранный ID класса: {classId}", "Информация");
                using (var conn = new NpgsqlConnection(connString))
                {
                    try
                    {
                        conn.Open();

                        using (var command = new NpgsqlCommand("DELETE FROM \"Classes\" WHERE \"ClassID\" = @classId", conn))
                        {
                            command.Parameters.AddWithValue("@classId", classId);
                            command.ExecuteNonQuery();
                        }

                        MessageBox.Show("Класс был удалён", "Информация");

                        var query1 = "SELECT * FROM \"Classes\"";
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
                        MessageBox.Show($"Произошла ошибка: {ex.Message}", "Ошибка выполнения запроса");
                    }
                }
            }
            else
            {
                MessageBox.Show("Пожалуйста, выберите класс в таблице.", "Ошибка");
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

                    var query1 = "SELECT * FROM \"Classes\" ORDER BY \"ClassNum\"";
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
                    MessageBox.Show($"Произошла ошибка: {ex.Message}", "Ошибка выполнения запроса");
                }
            }
        }

        //Просмотр учеников класса
        private void ClassesGridView_CellClick(object sender, DataGridViewCellEventArgs e)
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

                        // Запрос для получения студентов, принадлежащих выбранному классу
                        var query = "SELECT * FROM \"Students\" WHERE \"ClassID\" = @classId";
                        using (var command = new NpgsqlCommand(query, conn))
                        {
                            command.Parameters.AddWithValue("@classId", classId);

                            var adapter = new NpgsqlDataAdapter(command);
                            var dataSet = new DataSet();

                            adapter.Fill(dataSet, "Students");
                            StudentsGridView.DataSource = dataSet.Tables["Students"];

                            // Скрываем первую колонку
                            if (StudentsGridView.Columns.Count > 0)
                            {
                                StudentsGridView.Columns[0].Visible = false;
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

                            // Настройка таблицы студентов (если требуется)
                            CustomizeStudentsGridView();
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Произошла ошибка: {ex.Message}", "Ошибка выполнения запроса");
                    }
                }
            }
            else
            {
                MessageBox.Show("Пожалуйста, выберите класс в таблице.", "Ошибка");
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
                MessageBox.Show("Пожалуйста, выберите класс для редактирования.", "Ошибка");
            }
        }

        private void UpdateClassForm_UpdateClassFormClosed(object? sender, EventArgs e)
        {
            using (var conn = new NpgsqlConnection(connString))
            {
                try
                {
                    conn.Open();

                    var query1 = "SELECT * FROM \"Classes\" ORDER BY \"ClassNum\"";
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
                    MessageBox.Show($"Произошла ошибка: {ex.Message}", "Ошибка выполнения запроса");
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

                        var query1 = "SELECT * FROM \"Students\" WHERE \"ClassID\" = @ClassID";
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
                        MessageBox.Show($"Произошла ошибка: {ex.Message}", "Ошибка выполнения запроса");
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
                MessageBox.Show("Пожалуйста, выберите ученика для редактирования.", "Ошибка");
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

                        var query1 = "SELECT * FROM \"Students\" WHERE \"ClassID\" = @ClassID";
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
                        MessageBox.Show($"Произошла ошибка: {ex.Message}", "Ошибка выполнения запроса");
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
                        conn.Open();

                        using (var command = new NpgsqlCommand("DELETE FROM \"Students\" WHERE \"StudentID\" = @studentId", conn))
                        {
                            command.Parameters.AddWithValue("@studentId", studentId);
                            command.ExecuteNonQuery();
                        }

                        MessageBox.Show("Ученик был удалён", "Информация");


                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Произошла ошибка: {ex.Message}", "Ошибка выполнения запроса");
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

                            var query1 = "SELECT * FROM \"Students\" WHERE \"ClassID\" = @ClassID";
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
                            MessageBox.Show($"Произошла ошибка: {ex.Message}", "Ошибка выполнения запроса");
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
                MessageBox.Show("Пожалуйста, выберите класс для редактирования.", "Ошибка");
            }
        }

        private void UpdateTestForm_UpdateTestFormClosed(object? sender, EventArgs e)
        {
            using (var conn = new NpgsqlConnection(connString))
            {
                try
                {
                    conn.Open();

                    var query1 = "SELECT * FROM \"Tests\"";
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
                    MessageBox.Show($"Произошла ошибка: {ex.Message}", "Ошибка выполнения запроса");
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

                    var query1 = "SELECT * FROM \"Tests\"";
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
                    MessageBox.Show($"Произошла ошибка: {ex.Message}", "Ошибка выполнения запроса");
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
                        conn.Open();

                        // Удаляем характеристики, связанные с тестом
                        using (var deleteCharacteristicsCommand = new NpgsqlCommand("DELETE FROM \"TestCharacteristics\" WHERE \"TestID\" = @testId", conn))
                        {
                            deleteCharacteristicsCommand.Parameters.AddWithValue("@testId", testId);
                            deleteCharacteristicsCommand.ExecuteNonQuery();
                        }

                        using (var command = new NpgsqlCommand("DELETE FROM \"Tests\" WHERE \"TestID\" = @testId", conn))
                        {
                            command.Parameters.AddWithValue("@testId", testId);
                            command.ExecuteNonQuery();
                        }

                        MessageBox.Show("Тест был удалён", "Информация");

                        var query1 = "SELECT * FROM \"Tests\"";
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
                        MessageBox.Show($"Произошла ошибка: {ex.Message}", "Ошибка выполнения запроса");
                    }
                }
            }
            else
            {
                MessageBox.Show("Пожалуйста, выберите тест в таблице.", "Ошибка");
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
                    MessageBox.Show($"Произошла ошибка: {ex.Message}", "Ошибка выполнения запроса");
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
                MessageBox.Show("Пожалуйста, выберите класс для редактирования.", "Ошибка");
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
                    MessageBox.Show($"Произошла ошибка: {ex.Message}", "Ошибка выполнения запроса");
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
                                MessageBox.Show("Проведённый тест успешно удалён.", "Успех");

                                // Обновление таблицы после удаления
                                LoadConductedTests();
                            }
                            catch (Exception ex)
                            {
                                transaction.Rollback();
                                MessageBox.Show($"Произошла ошибка при удалении: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            }
                        }
                    }
                }
            }
            else
            {
                MessageBox.Show("Пожалуйста, выберите тест в таблице.", "Ошибка");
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
                    MessageBox.Show($"Произошла ошибка: {ex.Message}", "Ошибка выполнения запроса");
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
                MessageBox.Show("Пожалуйста, выберите ученика для просмотра.", "Ошибка");
            }
        }
    }

}


