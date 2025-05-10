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
        private Panel titleBar;
        private Button closeButton;
        private Button minimizeButton;
        private PictureBox appIcon;
        private Label titleLabel;
        private Point lastPoint;

        public event EventHandler AddStudentFormClosed;

        string connString = "Server=localhost;Port=5432;Database=Diagnostics;UserId=postgres;Password=PastFutur27;";

        public AddStudentForm()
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
                Image = new Bitmap(Image.FromFile(Path.Combine(Application.StartupPath, "Resources", "user.png")), new Size(48, 48)),
                Size = new Size(48, 48),
                SizeMode = PictureBoxSizeMode.StretchImage,
                Location = new Point(5, 5) 
            };
            titleBar.Controls.Add(appIcon);

            // Текст рядом с иконкой
            titleLabel = new Label
            {
                Text = "Добавление ученика",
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

            using (var conn = new NpgsqlConnection(connString))
            {
                try
                {
                    conn.Open();

                    string query = "SELECT \"ClassNum\" FROM \"Classes\" WHERE \"isActive\" = TRUE ORDER BY \"ClassNum\"";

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

        private void AddNewClassButton_Click(object sender, EventArgs e)
        {
            string Name = NameTextBox.Text;
            string Surname = SurnameTextBox.Text;
            string Patronymic = PatronymicTextBox.Text;
            DateTime DateOfBirth = DateOfBirthDateTimePicker.Value;
            string Class = ClassComboBox.Text;

            if (string.IsNullOrWhiteSpace(Name) || string.IsNullOrWhiteSpace(Surname) || string.IsNullOrWhiteSpace(Class))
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

        private void AddStudentForm_Load(object sender, EventArgs e)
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
