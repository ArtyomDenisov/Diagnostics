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
    public partial class AddStudentForm : Form
    {
        // Событие для уведомления о закрытии формы
        public event EventHandler AddStudentFormClosed;

        string connString = "Server=localhost;Port=5432;Database=Diagnostics;UserId=postgres;Password=PastFutur27;";

        public AddStudentForm()
        {
            InitializeComponent();
            this.Font = new Font("Segoe UI", 10, FontStyle.Regular);

            using (var conn = new NpgsqlConnection(connString))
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

        private void AddNewClassButton_Click(object sender, EventArgs e)
        {
            string Name = NameTextBox.Text;
            string Surname = SurnameTextBox.Text;
            string Patronymic = PatronymicTextBox.Text;
            DateTime DateOfBirth = DateOfBirthDateTimePicker.Value;
            string Class = ClassComboBox.Text;

            if (string.IsNullOrWhiteSpace(Name) || string.IsNullOrWhiteSpace(Surname) || string.IsNullOrWhiteSpace(Patronymic) || string.IsNullOrWhiteSpace(Class))
            {
                MessageBox.Show("Пожалуйста, заполните все обязательные поля.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using (var conn = new NpgsqlConnection(connString))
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
                            return;
                        }
                        ClassID = Convert.ToInt32(result);
                    }

                    // Добавление нового ученика
                    string insertStudentQuery = "INSERT INTO \"Students\" (\"Name\", \"Surname\", \"Patronymic\", \"DateOfBirth\", \"ClassID\") VALUES (@Name, @Surname, @Patronymic, @DateOfBirth, @ClassID)";

                    using (var command = new NpgsqlCommand(insertStudentQuery, conn))
                    {
                        command.Parameters.AddWithValue("@Name", Name);
                        command.Parameters.AddWithValue("@Surname", Surname);
                        command.Parameters.AddWithValue("@Patronymic", Patronymic);
                        command.Parameters.AddWithValue("@DateOfBirth", DateOfBirth);
                        command.Parameters.AddWithValue("@ClassID", ClassID);

                        command.ExecuteNonQuery();
                    }

                    MessageBox.Show("Ученик успешно добавлен.", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    conn.Close();

                    // Очистка полей после успешного добавления
                    NameTextBox.Clear();
                    SurnameTextBox.Clear();
                    PatronymicTextBox.Clear();
                    DateOfBirthDateTimePicker.Value = DateTime.Now;
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка при добавлении ученика: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }

        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            base.OnFormClosed(e);
            // Вызов события при закрытии формы
            AddStudentFormClosed?.Invoke(this, EventArgs.Empty);
        }

    }
}
