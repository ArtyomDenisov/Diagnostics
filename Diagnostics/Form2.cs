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

        }

        private void CustomizeClassesGridView()
        {
            // Растягиваем столбцы и строки на всё поле
            ClassesGridView.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            ClassesGridView.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;

            // Устанавливаем стиль текста
            ClassesGridView.DefaultCellStyle.Font = new Font("Arial", 12, FontStyle.Regular);
            ClassesGridView.ColumnHeadersDefaultCellStyle.Font = new Font("Arial", 12, FontStyle.Bold);
            ClassesGridView.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;

            // Изменяем стиль заголовков столбцов
            ClassesGridView.ColumnHeadersDefaultCellStyle.BackColor = Color.LightGreen;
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
            StudentsGridView.DefaultCellStyle.Font = new Font("Arial", 12, FontStyle.Regular);
            StudentsGridView.ColumnHeadersDefaultCellStyle.Font = new Font("Arial", 12, FontStyle.Bold);
            StudentsGridView.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;

            // Изменяем стиль заголовков столбцов
            StudentsGridView.ColumnHeadersDefaultCellStyle.BackColor = Color.Violet;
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

        private void ViewClassButton_Click(object sender, EventArgs e)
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
    }
}


