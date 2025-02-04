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
    public partial class UpdateStudentForm : Form
    {
        // Событие для уведомления о закрытии формы
        public event EventHandler UpdateStudentFormClosed;

        string connString = "Server=localhost;Port=5432;Database=Diagnostics;UserId=postgres;Password=PastFutur27;";
        int StudentID;

        public UpdateStudentForm(object studentID, object name, object surname, object patronymic, object dateOfBirth, object classID)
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

                string getClassNumQuery = "SELECT \"ClassNum\" FROM \"Classes\" WHERE \"ClassID\" = @ClassID";
                using (var getClassNumCommand = new NpgsqlCommand(getClassNumQuery, conn))
                {
                    getClassNumCommand.Parameters.AddWithValue("@ClassID", Convert.ToInt32(classID));

                    var classNumResult = getClassNumCommand.ExecuteScalar();
                    if (classNumResult != null)
                    {
                        string classNum = classNumResult.ToString();
                        ClassComboBox.SelectedItem = classNum; 
                    }
                }
            }

            StudentID = Convert.ToInt32(studentID);
            NameTextBox.Text = name.ToString();
            SurnameTextBox.Text = surname.ToString();
            PatronymicTextBox.Text = patronymic.ToString();
            DateOfBirthDateTimePicker.Text = dateOfBirth.ToString();

        }       

        private void UpdateStudentButton_Click(object sender, EventArgs e)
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

                    // Изменение нового ученика
                    string updateStudentQuery = "UPDATE \"Students\" SET \"Name\" = @Name,\"Surname\" = @Surname,\"Patronymic\" = @Patronymic,\"DateOfBirth\" = @DateOfBirth,\"ClassID\" = @ClassID WHERE \"StudentID\" = @StudentID";
                    
                    using (var command = new NpgsqlCommand(updateStudentQuery, conn))
                    {
                        command.Parameters.AddWithValue("@Name", Name);
                        command.Parameters.AddWithValue("@Surname", Surname);
                        command.Parameters.AddWithValue("@Patronymic", Patronymic);
                        command.Parameters.AddWithValue("@DateOfBirth", DateOfBirth);
                        command.Parameters.AddWithValue("@ClassID", ClassID);
                        command.Parameters.AddWithValue("@StudentID", StudentID);

                        command.ExecuteNonQuery();
                    }

                    
                    conn.Close();

                    
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка при изменении данных ученика: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }

            this.Close();
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            base.OnFormClosed(e);
            // Вызов события при закрытии формы
            UpdateStudentFormClosed?.Invoke(this, EventArgs.Empty);
        }
    }
}
