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

namespace Diagnostics
{
    public partial class UpdateTestForm : Form
    {

        // Событие для уведомления о закрытии формы
        public event EventHandler UpdateTestFormClosed;

        string connString = "Server=localhost;Port=5432;Database=Diagnostics;UserId=postgres;Password=PastFutur27;";
        int TestID;

        public UpdateTestForm(object testId, object testName, object testDescription)
        {
            InitializeComponent();
            this.Font = new Font("Segoe UI", 10, FontStyle.Regular);

            TestID = Convert.ToInt32(testId);
            NameTextBox.Text = testName.ToString();
            DescriptionTextBox.Text = testDescription.ToString();

            LoadTestCharacteristics(); // Загрузка характеристик при инициализации формы


        }

        private void LoadTestCharacteristics()
        {
            using (var conn = new NpgsqlConnection(connString))
            {
                try
                {
                    conn.Open();

                    string query = "SELECT \"CharacteristicID\", \"CharacteristicName\" FROM \"TestCharacteristics\" WHERE \"TestID\" = @testId";
                    using (var command = new NpgsqlCommand(query, conn))
                    {
                        command.Parameters.AddWithValue("@testId", TestID);

                        using (var reader = command.ExecuteReader())
                        {
                            // Создаем список для характеристик
                            var characteristics = new List<KeyValuePair<int, string>>();

                            while (reader.Read())
                            {
                                characteristics.Add(new KeyValuePair<int, string>(
                                    reader.GetInt32(0), // CharacteristicID
                                    reader.GetString(1) // CharacteristicName
                                ));
                            }

                            // Привязываем список к ListBox
                            CharacteristicsListBox.DataSource = characteristics;
                            CharacteristicsListBox.DisplayMember = "Value"; // Отображаем только имя характеристики
                            CharacteristicsListBox.ValueMember = "Key";   // Храним ID характеристики
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка при загрузке характеристик: {ex.Message}", "Ошибка");
                }
            }
        }

        private void AddCharacteristicButton_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(CharacteristicTextBox.Text))
            {
                MessageBox.Show("Введите название характеристики.", "Ошибка");
                return;
            }

            using (var conn = new NpgsqlConnection(connString))
            {
                try
                {
                    conn.Open();

                    string query = "INSERT INTO \"TestCharacteristics\" (\"TestID\", \"CharacteristicName\") VALUES (@testId, @name)";
                    using (var command = new NpgsqlCommand(query, conn))
                    {
                        command.Parameters.AddWithValue("@testId", TestID);
                        command.Parameters.AddWithValue("@name", CharacteristicTextBox.Text);

                        command.ExecuteNonQuery();

                        CharacteristicTextBox.Clear();
                        LoadTestCharacteristics(); // Обновляем список характеристик
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка при добавлении характеристики: {ex.Message}", "Ошибка");
                }
            }
        }

        private void DeliteCharacteristicButton_Click(object sender, EventArgs e)
        {
            if (CharacteristicsListBox.SelectedItem == null)
            {
                MessageBox.Show("Выберите характеристику для удаления.", "Ошибка");
                return;
            }

            var selectedCharacteristic = (KeyValuePair<int, string>)CharacteristicsListBox.SelectedItem;

            using (var conn = new NpgsqlConnection(connString))
            {
                try
                {
                    conn.Open();

                    string query = "DELETE FROM \"TestCharacteristics\" WHERE \"CharacteristicID\" = @characteristicId";
                    using (var command = new NpgsqlCommand(query, conn))
                    {
                        command.Parameters.AddWithValue("@characteristicId", selectedCharacteristic.Key);

                        command.ExecuteNonQuery();

                        LoadTestCharacteristics(); // Обновляем список характеристик
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка при удалении характеристики: {ex.Message}", "Ошибка");
                }
            }
        }

        private void UpdateTestButton_Click(object sender, EventArgs e)
        {
            var conn = new NpgsqlConnection(connString);

            string testName = NameTextBox.Text;
            string testDescription = DescriptionTextBox.Text;

            NpgsqlCommand command = new NpgsqlCommand($"UPDATE \"Tests\" SET \"TestName\" = @TestName,\"TestDescription\" = @TestDescription WHERE \"TestID\" = @TestID", conn);
            command.Parameters.AddWithValue("@TestID", TestID);
            command.Parameters.AddWithValue("@TestName", testName);
            command.Parameters.AddWithValue("@TestDescription", testDescription);

            conn.Open();
            command.ExecuteNonQuery();
            conn.Close();

            this.Close();
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            base.OnFormClosed(e);
            // Вызов события при закрытии формы
            UpdateTestFormClosed?.Invoke(this, EventArgs.Empty);
        }
    }
}
