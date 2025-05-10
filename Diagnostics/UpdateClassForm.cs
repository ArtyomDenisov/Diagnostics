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
    public partial class UpdateClassForm : Form
    {
        private Panel titleBar;
        private Button closeButton;
        private Button minimizeButton;
        private PictureBox appIcon;
        private Label titleLabel;
        private Point lastPoint;

        public event EventHandler UpdateClassFormClosed;

        string connString = "Server=localhost;Port=5432;Database=Diagnostics;UserId=postgres;Password=PastFutur27;";
        int ClassID;
        public UpdateClassForm(object classId, object classNum, object year)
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
                Image = new Bitmap(Image.FromFile(Path.Combine(Application.StartupPath, "Resources", "classroom.png")), new Size(48, 48)),
                Size = new Size(48, 48),
                SizeMode = PictureBoxSizeMode.StretchImage,
                Location = new Point(5, 5) 
            };
            titleBar.Controls.Add(appIcon);

            // Текст рядом с иконкой
            titleLabel = new Label
            {
                Text = "Редактирование класса",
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

            ClassID = Convert.ToInt32(classId);
            ClassNumTextBox.Text = classNum.ToString();
            YearComboBox.Text = year.ToString();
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

        private void UpdateClassButton_Click(object sender, EventArgs e)
        {
            var conn = new NpgsqlConnection(connString);

            string ClassNum = ClassNumTextBox.Text;
            string Year = YearComboBox.Text;

            if (string.IsNullOrWhiteSpace(ClassNum) || string.IsNullOrWhiteSpace(Year))
            {
                MessageBox.Show("Пожалуйста, заполните все обязательные поля.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            NpgsqlCommand command = new NpgsqlCommand($"UPDATE \"Classes\" SET \"ClassNum\" = @ClassNum,\"Year\" = @Year WHERE \"ClassID\" = @ClassID", conn);
            command.Parameters.AddWithValue("@ClassID", ClassID);
            command.Parameters.AddWithValue("@ClassNum", ClassNum);
            command.Parameters.AddWithValue("@Year", Year);

            conn.Open();
            command.ExecuteNonQuery();
            MessageBox.Show("Класс успешно редактирован.", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
            conn.Close();

            //this.Close();
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            base.OnFormClosed(e);
            // Вызов события при закрытии формы
            UpdateClassFormClosed?.Invoke(this, EventArgs.Empty);
        }

        private void UpdateClassForm_Load(object sender, EventArgs e)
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
