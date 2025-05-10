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
        private Panel titleBar;
        private Button closeButton;
        private Button minimizeButton;
        private PictureBox appIcon;
        private Label titleLabel;
        private Point lastPoint;

        public event EventHandler UpdateTestFormClosed;

        string connString = "Server=localhost;Port=5432;Database=Diagnostics;UserId=postgres;Password=PastFutur27;";
        int TestID;

        private List<OutcomeRange> outcomeRanges = new();

        public UpdateTestForm(object testId, object testName, object testDescription)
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
                Text = "Добавление теста",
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

            TestID = Convert.ToInt32(testId);
            NameTextBox.Text = testName.ToString();
            DescriptionTextBox.Text = testDescription.ToString();

            LoadTestCharacteristics(); // Загрузка характеристик при инициализации формы
            LoadTestRanges();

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

        private void LoadTestRanges()
        {
            outcomeRanges.Clear();
            OutcomeRangesListBox.Items.Clear();

            using (var conn = new NpgsqlConnection(connString))
            {
                try
                {
                    conn.Open();

                    string query = "SELECT \"Label\", \"MinValue\", \"MaxValue\" FROM \"ResultRanges\" WHERE \"TestID\" = @testId ORDER BY \"RangeID\"";

                    using (var cmd = new NpgsqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@testId", TestID);

                        using (var reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                var label = reader.GetString(0);
                                var min = reader.IsDBNull(1) ? (double?)null : reader.GetDouble(1);
                                var max = reader.IsDBNull(2) ? (double?)null : reader.GetDouble(2);

                                var range = new OutcomeRange
                                {
                                    Label = label,
                                    Min = min,
                                    Max = max
                                };

                                outcomeRanges.Add(range);
                                OutcomeRangesListBox.Items.Add(range.ToString());
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка при загрузке категорий результата: {ex.Message}", "Ошибка");
                }
            }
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
                            var characteristics = new List<KeyValuePair<int, string>>();
                            bool hasSum = false;

                            while (reader.Read())
                            {
                                string name = reader.GetString(1);
                                if (name == "Сумма") hasSum = true;

                                characteristics.Add(new KeyValuePair<int, string>(
                                    reader.GetInt32(0), name
                                ));
                            }

                            CharacteristicsListBox.DataSource = characteristics;
                            CharacteristicsListBox.DisplayMember = "Value";
                            CharacteristicsListBox.ValueMember = "Key";

                            sumCharacteristicCheckBox.Checked = hasSum;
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

        private void SumCharacteristicCheckBox_CheckedChanged(object sender, EventArgs e)
        {
            if (!sumCharacteristicCheckBox.Checked)
            {
                var characteristics = (List<KeyValuePair<int, string>>)CharacteristicsListBox.DataSource;
                var sumCharacteristic = characteristics?.FirstOrDefault(c => c.Value == "Сумма");

                if (sumCharacteristic.HasValue)
                {
                    using (var conn = new NpgsqlConnection(connString))
                    {
                        conn.Open();
                        string deleteQuery = "DELETE FROM \"TestCharacteristics\" WHERE \"CharacteristicID\" = @id";
                        using (var cmd = new NpgsqlCommand(deleteQuery, conn))
                        {
                            cmd.Parameters.AddWithValue("@id", sumCharacteristic.Value.Key);
                            cmd.ExecuteNonQuery();
                        }
                    }

                    LoadTestCharacteristics(); 
                }
            }
            else
            {
                var characteristics = (List<KeyValuePair<int, string>>)CharacteristicsListBox.DataSource;
                bool exists = characteristics.Any(c => c.Value == "Сумма");

                if (!exists)
                {
                    using (var conn = new NpgsqlConnection(connString))
                    {
                        try
                        {
                            conn.Open();
                            string insertQuery = "INSERT INTO \"TestCharacteristics\" (\"TestID\", \"CharacteristicName\") VALUES (@testId, @name)";
                            using (var cmd = new NpgsqlCommand(insertQuery, conn))
                            {
                                cmd.Parameters.AddWithValue("@testId", TestID);
                                cmd.Parameters.AddWithValue("@name", "Сумма");
                                cmd.ExecuteNonQuery();
                            }
                        }
                        catch (Exception ex)
                        {
                            MessageBox.Show($"Ошибка при добавлении характеристики 'Сумма': {ex.Message}", "Ошибка");
                        }
                    }

                    LoadTestCharacteristics(); // Обновляем список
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
                    }

                    if (selectedCharacteristic.Value == "Сумма")
                    {
                        sumCharacteristicCheckBox.Checked = false;
                    }

                    LoadTestCharacteristics();
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка при удалении характеристики: {ex.Message}", "Ошибка");
                }
            }
        }

        private void UpdateTestButton_Click(object sender, EventArgs e)
        {
            using (var conn = new NpgsqlConnection(connString))
            {
                try
                {
                    conn.Open();

                    // Обновляем название и описание теста
                    using (var updateCmd = new NpgsqlCommand("UPDATE \"Tests\" SET \"TestName\" = @TestName, \"TestDescription\" = @TestDescription WHERE \"TestID\" = @TestID", conn))
                    {
                        updateCmd.Parameters.AddWithValue("@TestID", TestID);
                        updateCmd.Parameters.AddWithValue("@TestName", NameTextBox.Text);
                        updateCmd.Parameters.AddWithValue("@TestDescription", DescriptionTextBox.Text);
                        updateCmd.ExecuteNonQuery();
                    }

                    // Удаляем старые диапазоны
                    using (var deleteCmd = new NpgsqlCommand("DELETE FROM \"ResultRanges\" WHERE \"TestID\" = @TestID", conn))
                    {
                        deleteCmd.Parameters.AddWithValue("@TestID", TestID);
                        deleteCmd.ExecuteNonQuery();
                    }

                    // Добавляем новые диапазоны из списка outcomeRanges
                    foreach (var range in outcomeRanges)
                    {
                        using (var insertCmd = new NpgsqlCommand("INSERT INTO \"ResultRanges\" (\"TestID\", \"Label\", \"MinValue\", \"MaxValue\") VALUES (@TestID, @Label, @Min, @Max)", conn))
                        {
                            insertCmd.Parameters.AddWithValue("@TestID", TestID);
                            insertCmd.Parameters.AddWithValue("@Label", range.Label);
                            insertCmd.Parameters.AddWithValue("@Min", (object?)range.Min ?? DBNull.Value);
                            insertCmd.Parameters.AddWithValue("@Max", (object?)range.Max ?? DBNull.Value);
                            insertCmd.ExecuteNonQuery();
                        }
                    }

                    MessageBox.Show("Тест успешно обновлен.", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка при обновлении теста: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            base.OnFormClosed(e);
            // Вызов события при закрытии формы
            UpdateTestFormClosed?.Invoke(this, EventArgs.Empty);
        }

        private void UpdateTestForm_Load(object sender, EventArgs e)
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

        private void AddOutcomeRangeButton_Click(object sender, EventArgs e)
        {
            string label = outcomeLabelTextBox.Text.Trim();

            double? min = double.TryParse(minValueTextBox.Text, out var minVal) ? minVal : (double?)null;
            double? max = double.TryParse(maxValueTextBox.Text, out var maxVal) ? maxVal : (double?)null;

            if (string.IsNullOrEmpty(label))
            {
                MessageBox.Show("Введите название категории.");
                return;
            }

            outcomeRanges.Add(new OutcomeRange
            {
                Label = label,
                Min = min,
                Max = max
            });

            OutcomeRangesListBox.Items.Add(outcomeRanges.Last().ToString());

            // Очистка полей
            outcomeLabelTextBox.Clear();
            minValueTextBox.Clear();
            maxValueTextBox.Clear();
        }

        private void DeliteOutcomeRangeButton_Click(object sender, EventArgs e)
        {
            int selectedIndex = OutcomeRangesListBox.SelectedIndex;
            if (selectedIndex >= 0 && selectedIndex < outcomeRanges.Count)
            {
                outcomeRanges.RemoveAt(selectedIndex);
                OutcomeRangesListBox.Items.RemoveAt(selectedIndex);
            }
            else
            {
                MessageBox.Show("Выберите категорию для удаления.");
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
