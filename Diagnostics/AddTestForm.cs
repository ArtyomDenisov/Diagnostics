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
    public partial class AddTestForm : Form
    {
        // Событие для уведомления о закрытии формы
        public event EventHandler AddTestFormClosed;

        private List<string> characteristics = new List<string>();

        public AddTestForm()
        {
            InitializeComponent();
            this.Font = new Font("Segoe UI", 10, FontStyle.Regular);
        }

        private void AddCharacteristicButton_Click(object sender, EventArgs e)
        {
            string characteristic = CharacteristicTextBox.Text.Trim();
            if (!string.IsNullOrEmpty(characteristic))
            {
                characteristics.Add(characteristic);
                CraracteristicsListBox.Items.Add(characteristic);
                CharacteristicTextBox.Clear();
            }
            else
            {
                MessageBox.Show("Введите характеристику.");
            }
        }

        private void AddNewTestButton_Click(object sender, EventArgs e)
        {
            string testName = NameTextBox.Text.Trim();
            string testDescription = DescriptionTextBox.Text.Trim();

            if (string.IsNullOrEmpty(testName))
            {
                MessageBox.Show("Название теста обязательно.");
                return;
            }

            string connString = "Server=localhost;Port=5432;Database=Diagnostics;UserId=postgres;Password=PastFutur27;";

            using (var connection = new NpgsqlConnection(connString))
            {
                connection.Open();
                using (var transaction = connection.BeginTransaction())
                {
                    try
                    {
                        // Вставляем тест
                        string insertTestQuery = "INSERT INTO \"Tests\" (\"TestName\", \"TestDescription\") VALUES (@testName, @testDescription) RETURNING \"TestID\"";
                        int testId;
                        using (var cmd = new NpgsqlCommand(insertTestQuery, connection))
                        {
                            cmd.Parameters.AddWithValue("testName", testName);
                            cmd.Parameters.AddWithValue("testDescription", testDescription);
                            testId = (int)cmd.ExecuteScalar();
                        }

                        // Вставляем характеристики
                        string insertCharacteristicQuery = "INSERT INTO \"TestCharacteristics\" (\"TestID\", \"CharacteristicName\") VALUES (@testId, @characteristicName)";
                        foreach (string characteristic in characteristics)
                        {
                            using (var cmd = new NpgsqlCommand(insertCharacteristicQuery, connection))
                            {
                                cmd.Parameters.AddWithValue("testId", testId);
                                cmd.Parameters.AddWithValue("characteristicName", characteristic);
                                cmd.ExecuteNonQuery();
                            }
                        }

                        transaction.Commit();
                        MessageBox.Show("Тест успешно сохранен.");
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
            NameTextBox.Clear();
            DescriptionTextBox.Clear();
            CharacteristicTextBox.Clear();
            CraracteristicsListBox.Items.Clear();
            characteristics.Clear();
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            base.OnFormClosed(e);
            // Вызов события при закрытии формы
            AddTestFormClosed?.Invoke(this, EventArgs.Empty);
        }

    }


}
