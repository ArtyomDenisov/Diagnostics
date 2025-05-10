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
        private Panel titleBar;
        private Button closeButton;
        private Button minimizeButton;
        private PictureBox appIcon;
        private Label titleLabel;
        private Point lastPoint;

        public event EventHandler AddTestFormClosed;

        private List<string> characteristics = new List<string>();

        private List<OutcomeRange> outcomeRanges = new();

        public AddTestForm()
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
                Text = "Создание теста",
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

                        if (sumCharacteristicCheckBox.Checked)
                        {
                            using (var cmd = new NpgsqlCommand(insertCharacteristicQuery, connection))
                            {
                                cmd.Parameters.AddWithValue("testId", testId);
                                cmd.Parameters.AddWithValue("characteristicName", "Сумма");
                                cmd.ExecuteNonQuery();
                            }
                        }

                        if (outcomeRanges.Count > 0)
                        {
                            string insertRangeQuery = "INSERT INTO \"ResultRanges\" (\"TestID\", \"Label\", \"MinValue\", \"MaxValue\") " +
                          "VALUES (@testId, @label, @min, @max)";

                            foreach (var range in outcomeRanges)
                            {
                                using (var cmd = new NpgsqlCommand(insertRangeQuery, connection))
                                {
                                    cmd.Parameters.AddWithValue("testId", testId);
                                    cmd.Parameters.AddWithValue("label", range.Label);
                                    cmd.Parameters.AddWithValue("min", (object?)range.Min ?? DBNull.Value);
                                    cmd.Parameters.AddWithValue("max", (object?)range.Max ?? DBNull.Value);
                                    cmd.ExecuteNonQuery();
                                }
                            }

                            // Автоматически добавляем "Итог" как характеристику:
                            //using (var cmd = new NpgsqlCommand("INSERT INTO \"TestCharacteristics\" (\"TestID\", \"CharacteristicName\") VALUES (@testId, @name)", connection))
                            //{
                            //cmd.Parameters.AddWithValue("testId", testId);
                            //cmd.Parameters.AddWithValue("name", "Итог");
                            //cmd.ExecuteNonQuery();
                            //}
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

        private void AddTestForm_Load(object sender, EventArgs e)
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

        private void DeliteCharacteristicButton_Click(object sender, EventArgs e)
        {
            if (CraracteristicsListBox.SelectedIndex >= 0)
            {
                string selectedCharacteristic = CraracteristicsListBox.SelectedItem.ToString();
                CraracteristicsListBox.Items.Remove(selectedCharacteristic);
                characteristics.Remove(selectedCharacteristic);
            }
            else
            {
                MessageBox.Show("Выберите характеристику для удаления.");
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

    public class OutcomeRange
    {
        public string Label { get; set; }
        public double? Min { get; set; }
        public double? Max { get; set; }

        public override string ToString()
        {
            return (Min.HasValue && Max.HasValue) ?
                   $"{Label}: {Min}-{Max}" :
                   $"{Label}";
        }
    }
}

