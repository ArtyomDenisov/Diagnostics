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
using System.Xml.Linq;
using LiveChartsCore;
using LiveChartsCore.SkiaSharpView;
using LiveChartsCore.SkiaSharpView.WinForms;
using LiveChartsCore.SkiaSharpView.Painting;
using SkiaSharp;
using LiveChartsCore.Measure;
using Xceed.Words.NET;
using Xceed.Document.NET;
using System.Reflection.Metadata;
using System.Drawing.Imaging;
using ClosedXML.Excel;
using System.Reflection.PortableExecutable;

namespace Diagnostics
{
    public partial class UpdateConTestForm : Form
    {
        private Panel titleBar;
        private Button closeButton;
        private Button minimizeButton;
        private PictureBox appIcon;
        private Label titleLabel;
        private Point lastPoint;

        public event EventHandler UpdateConTestFormClosed;

        private string connectionString = "Server=localhost;Port=5432;Database=Diagnostics;UserId=postgres;Password=PastFutur27;";
        private int conductedTestId;
        private DataTable characteristics;
        //private CartesianChart chart;

        public UpdateConTestForm(int conductedTestId)
        {
            InitializeComponent();
            this.Font = new System.Drawing.Font("Bahnschrift", 12, FontStyle.Regular);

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
                Image = new Bitmap(System.Drawing.Image.FromFile(Path.Combine(Application.StartupPath, "Resources", "test.png")), new Size(48, 48)),
                Size = new Size(48, 48),
                SizeMode = PictureBoxSizeMode.StretchImage,
                Location = new Point(5, 5)
            };
            titleBar.Controls.Add(appIcon);

            // Текст рядом с иконкой
            titleLabel = new Label
            {
                Text = "Редактирование пройденного теста",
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
            minimizeButton.Image = new Bitmap(System.Drawing.Image.FromFile(Path.Combine(Application.StartupPath, "Resources", "minimize.png")), new Size(16, 16));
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
            closeButton.Image = new Bitmap(System.Drawing.Image.FromFile(Path.Combine(Application.StartupPath, "Resources", "close.png")), new Size(16, 16));
            closeButton.ImageAlign = ContentAlignment.MiddleCenter;
            closeButton.Click += (s, e) => this.Close();
            titleBar.Controls.Add(closeButton);

            lblTestName.MaximumSize = new Size(250, 100);

            // Перемещение окна
            titleBar.MouseDown += TitleBar_MouseDown;
            titleBar.MouseMove += TitleBar_MouseMove;

            this.conductedTestId = conductedTestId;

            CustomizeTestsGridView();
            LoadConductedTestDetails();
            //SetupChart();
            BuildFinalResultsChart();
            pieChart.Visible = false;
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

        private void LoadConductedTestDetails()
        {
            using (var connection = new NpgsqlConnection(connectionString))
            {
                connection.Open();

                // Загрузка основных данных проведённого теста
                var query = "SELECT \"Tests\".\"TestName\", \"Classes\".\"ClassNum\", \"Classes\".\"Year\", \"ConductedTests\".\"Comment\", \"ConductedTests\".\"DateOfPass\" FROM \"ConductedTests\" JOIN \"Tests\" ON \"ConductedTests\".\"TestID\" = \"Tests\".\"TestID\" JOIN \"Classes\" ON \"ConductedTests\".\"ClassID\" = \"Classes\".\"ClassID\" WHERE \"ConductedTests\".\"ConductedTestID\" = @conductedTestId";
                using (var command = new NpgsqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("conductedTestId", conductedTestId);
                    using (var reader = command.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            lblTestName.Text = reader.GetString(0);
                            lblClassName.Text = reader.GetString(1);
                            CommentTextBox.Text = reader.GetString(3);
                        }

                        if (!reader.IsDBNull(4))
                        {
                            DateOfPassDateTimePicker.Value = reader.GetDateTime(4);
                        }

                    }
                }

                // Загрузка характеристик теста
                query = "SELECT \"CharacteristicID\", \"CharacteristicName\" FROM \"TestCharacteristics\" WHERE \"TestID\" = (SELECT \"TestID\" FROM \"ConductedTests\" WHERE \"ConductedTestID\" = @conductedTestId)";
                using (var cmd = new NpgsqlCommand(query, connection))
                {
                    cmd.Parameters.AddWithValue("conductedTestId", conductedTestId);
                    var adapter = new NpgsqlDataAdapter(cmd);
                    characteristics = new DataTable();
                    adapter.Fill(characteristics);
                }

                LoadResults();
            }
        }

        private void LoadResults()
        {
            using (var connection = new NpgsqlConnection(connectionString))
            {
                connection.Open();

                var query = "SELECT \"Students\".\"StudentID\", " +
                            "CONCAT(\"Students\".\"Surname\", ' ', \"Students\".\"Name\", ' ', \"Students\".\"Patronymic\") AS \"StudentName\", " +
                            "\"Results\".\"ResultID\", \"Results\".\"Result\" " +
                            "FROM \"Students\" " +
                            "JOIN \"Results\" ON \"Students\".\"StudentID\" = \"Results\".\"StudentID\" " +
                            "WHERE \"Results\".\"ConductedTestID\" = @conductedTestId";

                using (var command = new NpgsqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("conductedTestId", conductedTestId);
                    var adapter = new NpgsqlDataAdapter(command);
                    var studentResultsTable = new DataTable();
                    adapter.Fill(studentResultsTable);

                    dgvResults.Columns.Clear();
                    dgvResults.Rows.Clear();

                    dgvFinalResults.Columns.Clear();
                    dgvFinalResults.Rows.Clear();

                    dgvResults.Columns.Add("ResultID", "ResultID");
                    dgvResults.Columns["ResultID"].Visible = false;

                    dgvResults.Columns.Add("StudentName", "ФИО");

                    Dictionary<int, string> characteristicColumns = new Dictionary<int, string>();

                    foreach (DataRow row in characteristics.Rows)
                    {
                        int characteristicId = (int)row["CharacteristicID"];
                        string characteristicName = row["CharacteristicName"].ToString();

                        string columnName = $"Characteristic_{characteristicId}";
                        dgvResults.Columns.Add(columnName, characteristicName);
                        characteristicColumns[characteristicId] = columnName;
                    }

                    dgvFinalResults.Columns.Add("FinalResult", "Итог");

                    foreach (DataRow row in studentResultsTable.Rows)
                    {
                        int studentId = row.Field<int>("StudentID");
                        string studentName = row.Field<string>("StudentName");
                        int resultId = row.Field<int>("ResultID");
                        object result = row["Result"];

                        object[] values = new object[dgvResults.Columns.Count];
                        values[0] = resultId;
                        values[1] = studentName;

                        var charQuery = "SELECT \"CharacteristicID\", \"Value\" FROM \"CharacteristicValues\" WHERE \"ResultID\" = @resultId";
                        using (var charCmd = new NpgsqlCommand(charQuery, connection))
                        {
                            charCmd.Parameters.AddWithValue("resultId", resultId);
                            using (var reader = charCmd.ExecuteReader())
                            {
                                while (reader.Read())
                                {
                                    int characteristicId = reader.GetInt32(0);
                                    string value = reader.IsDBNull(1) ? "" : reader.GetString(1);

                                    if (characteristicColumns.ContainsKey(characteristicId))
                                    {
                                        int columnIndex = dgvResults.Columns[characteristicColumns[characteristicId]].Index;
                                        values[columnIndex] = value;
                                    }
                                }
                            }
                        }

                        dgvResults.Rows.Add(values);
                        dgvFinalResults.Rows.Add(result);
                    }
                }
            }

            dgvResults.AllowUserToAddRows = false;
            dgvFinalResults.AllowUserToAddRows = false;

            // Синхронизация высоты заголовков
            dgvFinalResults.ColumnHeadersHeight = dgvResults.ColumnHeadersHeight;
            dgvFinalResults.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvResults.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;

            // Синхронизация высоты строк
            dgvFinalResults.RowTemplate.Height = dgvResults.RowTemplate.Height;
            dgvFinalResults.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.None;

        }


        private void CustomizeTestsGridView()
        {
            // Растягиваем столбцы и строки на всё поле
            //dgvResults.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvResults.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
            //dgvResults.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
            dgvResults.RowTemplate.Height = 50;
            dgvResults.BorderStyle = System.Windows.Forms.BorderStyle.None;  // Убираем рамку
            dgvResults.BackgroundColor = Color.FromArgb(240, 240, 240);   // Фон таблицы
            dgvResults.DefaultCellStyle.BackColor = Color.FromArgb(161, 204, 174);
            dgvResults.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(240, 240, 240);
            dgvResults.DefaultCellStyle.ForeColor = Color.Black;
            dgvResults.DefaultCellStyle.Font = new System.Drawing.Font("Bahnschrift", 12);
            dgvResults.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dgvResults.DefaultCellStyle.Padding = new Padding(10, 0, 0, 0); // отступ слева

            dgvResults.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(240, 240, 240);
            dgvResults.ColumnHeadersDefaultCellStyle.ForeColor = Color.Black;
            dgvResults.ColumnHeadersDefaultCellStyle.Font = new System.Drawing.Font("Bahnschrift", 12, FontStyle.Bold);
            dgvResults.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;

            dgvResults.EnableHeadersVisualStyles = false;
            dgvResults.RowHeadersVisible = false;  // Убираем левый заголовок строк
            dgvResults.AllowUserToResizeRows = false;

            dgvResults.GridColor = Color.Gainsboro; // Тонкие линии сетки

            dgvResults.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvResults.DefaultCellStyle.SelectionBackColor = Color.FromArgb(0, 223, 130);
            dgvResults.DefaultCellStyle.SelectionForeColor = Color.Black;

            // Убираем выделение заголовков столбцов при выборе ячейки
            dgvResults.ColumnHeadersDefaultCellStyle.SelectionBackColor = dgvResults.ColumnHeadersDefaultCellStyle.BackColor;
            dgvResults.ColumnHeadersDefaultCellStyle.SelectionForeColor = dgvResults.ColumnHeadersDefaultCellStyle.ForeColor;

            // Убираем возможность сортировки для всех столбцов (если нужно)
            foreach (DataGridViewColumn column in dgvResults.Columns)
            {
                column.SortMode = DataGridViewColumnSortMode.NotSortable;
            }

            // Растягиваем столбцы и строки на всё поле
            dgvFinalResults.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            //dgvFinalResults.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
            //dgvFinalResults.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
            dgvFinalResults.RowTemplate.Height = 50;
            dgvFinalResults.BorderStyle = System.Windows.Forms.BorderStyle.None;  // Убираем рамку
            dgvFinalResults.BackgroundColor = Color.FromArgb(240, 240, 240);   // Фон таблицы
            dgvFinalResults.DefaultCellStyle.BackColor = Color.FromArgb(161, 204, 174);
            dgvFinalResults.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(240, 240, 240);
            dgvFinalResults.DefaultCellStyle.ForeColor = Color.Black;
            dgvFinalResults.DefaultCellStyle.Font = new System.Drawing.Font("Bahnschrift", 12);
            dgvFinalResults.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dgvFinalResults.DefaultCellStyle.Padding = new Padding(10, 0, 0, 0); // отступ слева

            dgvFinalResults.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(240, 240, 240);
            dgvFinalResults.ColumnHeadersDefaultCellStyle.ForeColor = Color.Black;
            dgvFinalResults.ColumnHeadersDefaultCellStyle.Font = new System.Drawing.Font("Bahnschrift", 12, FontStyle.Bold);
            dgvFinalResults.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;

            dgvFinalResults.EnableHeadersVisualStyles = false;
            dgvFinalResults.RowHeadersVisible = false;  // Убираем левый заголовок строк
            dgvFinalResults.AllowUserToResizeRows = false;

            dgvFinalResults.GridColor = Color.Gainsboro; // Тонкие линии сетки

            dgvFinalResults.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvFinalResults.DefaultCellStyle.SelectionBackColor = Color.FromArgb(0, 223, 130);
            dgvFinalResults.DefaultCellStyle.SelectionForeColor = Color.Black;

            // Убираем выделение заголовков столбцов при выборе ячейки
            dgvFinalResults.ColumnHeadersDefaultCellStyle.SelectionBackColor = dgvFinalResults.ColumnHeadersDefaultCellStyle.BackColor;
            dgvFinalResults.ColumnHeadersDefaultCellStyle.SelectionForeColor = dgvFinalResults.ColumnHeadersDefaultCellStyle.ForeColor;

            // Убираем возможность сортировки для всех столбцов (если нужно)
            foreach (DataGridViewColumn column in dgvFinalResults.Columns)
            {
                column.SortMode = DataGridViewColumnSortMode.NotSortable;
            }
            dgvFinalResults.AllowUserToAddRows = false;
            
        }

        private void AddNewConTestButton_Click(object sender, EventArgs e)
        {
            using (var connection = new NpgsqlConnection(connectionString))
            {
                connection.Open();
                using (var transaction = connection.BeginTransaction())
                {
                    try
                    {
                        // Обновляем комментарий
                        var updateQuery = "UPDATE \"ConductedTests\" SET \"Comment\" = @comment, \"DateOfPass\" = @dateOfPass WHERE \"ConductedTestID\" = @conductedTestId";
                        using (var cmd = new NpgsqlCommand(updateQuery, connection))
                        {
                            cmd.Parameters.AddWithValue("comment", CommentTextBox.Text);
                            cmd.Parameters.AddWithValue("dateOfPass", DateOfPassDateTimePicker.Value);
                            cmd.Parameters.AddWithValue("conductedTestId", conductedTestId);
                            cmd.ExecuteNonQuery();
                        }

                        // Обновляем результаты
                        foreach (DataGridViewRow row in dgvResults.Rows)
                        {
                            if (row.IsNewRow) continue;

                            int resultId = (int)row.Cells["ResultID"].Value;

                            foreach (DataRow characteristic in characteristics.Rows)
                            {
                                int characteristicId = (int)characteristic["CharacteristicID"];
                                string value = row.Cells[$"Characteristic_{characteristicId}"].Value?.ToString();

                                var updateCharacteristicValueQuery = "UPDATE \"CharacteristicValues\" SET \"Value\" = @value WHERE \"ResultID\" = @resultId AND \"CharacteristicID\" = @characteristicId";
                                using (var cmd = new NpgsqlCommand(updateCharacteristicValueQuery, connection))
                                {
                                    cmd.Parameters.AddWithValue("value", value ?? (object)DBNull.Value);
                                    cmd.Parameters.AddWithValue("resultId", resultId);
                                    cmd.Parameters.AddWithValue("characteristicId", characteristicId);
                                    cmd.ExecuteNonQuery();
                                }
                            }
                        }

                        transaction.Commit();
                        MessageBox.Show("Данные успешно сохранены.", "Успех");
                    }
                    catch (Exception ex)
                    {
                        transaction.Rollback();
                        MessageBox.Show($"Ошибка при сохранении: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            base.OnFormClosed(e);
            // Вызов события при закрытии формы
            UpdateConTestFormClosed?.Invoke(this, EventArgs.Empty);
        }

        private void UpdateConTestForm_Load(object sender, EventArgs e)
        {
            ApplyButtonStyle(this);
            //SetupChart();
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
                    btn.Font = new System.Drawing.Font("Segoe UI", 12, FontStyle.Bold);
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


        private Dictionary<string, int> CalculateCategoryCounts()
        {
            var categoryCounts = new Dictionary<string, int>();

            foreach (DataGridViewRow row in dgvFinalResults.Rows)
            {
                if (!row.IsNewRow && row.Cells[0].Value != null)
                {
                    string category = row.Cells[0].Value.ToString();

                    if (!string.IsNullOrEmpty(category))
                    {
                        if (!categoryCounts.ContainsKey(category))
                            categoryCounts[category] = 0;

                        categoryCounts[category]++;
                    }
                }
            }

            return categoryCounts;
        }

        private void BuildChart(Dictionary<string, int> categoryCounts)
        {
            chart.Series = new ISeries[]
            {
                new ColumnSeries<int>
                {
                    Values = categoryCounts.Values.ToArray(),
                    Name = "Количество учеников",
                    Fill = new SolidColorPaint(SKColors.SpringGreen)
                }
            };

            chart.XAxes = new LiveChartsCore.SkiaSharpView.Axis[]
            {
                new LiveChartsCore.SkiaSharpView.Axis
                {
                    Labels = categoryCounts.Keys.ToArray()
                }
            };

            chart.YAxes = new LiveChartsCore.SkiaSharpView.Axis[]
            {
                new LiveChartsCore.SkiaSharpView.Axis
                {
                    Name = "Кол-во учеников",
                    LabelsRotation = 0,
                    LabelsPaint = new SolidColorPaint(SKColors.Black),
                    Labeler = value => value.ToString("N0"),
                    MinStep = 1

                }
            };

            chart.ForeColor = Color.Red;
        }

        private void BuildPieChart(Dictionary<string, int> categoryCounts)
        {
            var pieSeriesList = new List<ISeries>();

            var colors = new List<SKColor> { SKColor.Parse("#04d59e"), SKColor.Parse("#f78c6a"), SKColor.Parse("#f04770"), SKColor.Parse("#108ab1"), SKColor.Parse("#073a4b") };
            int colorIndex = 0;

            foreach (var kvp in categoryCounts)
            {
                var pieSeries = new PieSeries<int>
                {
                    Values = new List<int> { kvp.Value },
                    Name = kvp.Key,
                    Fill = new SolidColorPaint(colors[colorIndex % colors.Count]),
                    DataLabelsPaint = new SolidColorPaint(SKColors.Black),
                    DataLabelsSize = 16,
                    DataLabelsPosition = PolarLabelsPosition.Middle,
                    DataLabelsFormatter = (chartPoint) => $"{kvp.Key}"
                };

                pieSeriesList.Add(pieSeries);
                colorIndex++;
            }

            // Теперь задаём весь список сразу
            pieChart.Series = pieSeriesList;
        }
        private void BuildFinalResultsChart()
        {
            var categoryCounts = CalculateCategoryCounts();
            BuildChart(categoryCounts);
            BuildPieChart(categoryCounts);
        }

        private void ViewPieButton_Click(object sender, EventArgs e)
        {
            chart.Visible = false;
            pieChart.Visible = true;
        }

        private void ViewCartButton_Click(object sender, EventArgs e)
        {
            pieChart.Visible = false;
            chart.Visible = true;
        }

        private void GenerateReportWordButton_Click(object sender, EventArgs e)
        {
            bool hasFinalResults = dgvFinalResults.Rows
            .Cast<DataGridViewRow>()
            .Any(row => !row.IsNewRow && row.Cells[0].Value != null && !string.IsNullOrWhiteSpace(row.Cells[0].Value.ToString()));
            
            //string filePath = DateOfPassDateTimePicker.Text + ":" + lblClassName.Text + "-" +lblTestName.Text + ".docx";

            using (SaveFileDialog saveFileDialog = new SaveFileDialog())
            {
                saveFileDialog.Filter = "Word Document (*.docx)|*.docx";
                saveFileDialog.Title = "Сохранить отчет";

                if (saveFileDialog.ShowDialog() == DialogResult.OK)
                {
                    string filePath = saveFileDialog.FileName;

                    using (var doc = DocX.Create(filePath))
                    {
                        doc.InsertParagraph("Отчет по результатам тестирования")
                            .FontSize(14)
                            .Bold()
                            .Alignment = Alignment.center;

                        doc.InsertParagraph(lblTestName.Text)
                            .FontSize(14)
                            .Alignment = Alignment.center;

                        doc.InsertParagraph("Класс: " + lblClassName.Text)
                            .FontSize(14)
                            .Alignment = Alignment.center;

                        doc.InsertParagraph("Дата: " + DateOfPassDateTimePicker.Text)
                            .FontSize(14)
                            .Alignment = Alignment.center;

                        doc.InsertParagraph(CommentTextBox.Text)
                            .FontSize(14)
                            .Alignment = Alignment.center;
                        doc.InsertParagraph(Environment.NewLine);

                        var visibleColumns = dgvResults.Columns
                        .Cast<DataGridViewColumn>()
                        .Where(c => c.Visible)
                        .ToList();

                        int rowCount = dgvResults.Rows.Count;
                        int columnCount = visibleColumns.Count + (hasFinalResults ? 1 : 0); // Добавляем "Итог" только если есть данные

                        var table = doc.AddTable(rowCount + 1, columnCount);
                        table.Design = TableDesign.MediumList1Accent3;

                        // Заголовки
                        for (int col = 0; col < visibleColumns.Count; col++)
                        {
                            table.Rows[0].Cells[col].Paragraphs[0]
                                .Append(visibleColumns[col].HeaderText)
                                .Bold();
                        }
                        if (hasFinalResults)
                            table.Rows[0].Cells[columnCount - 1].Paragraphs[0].Append("Итог").Bold();

                        // Данные
                        for (int row = 0; row < rowCount; row++)
                        {
                            if (dgvResults.Rows[row].IsNewRow) continue;

                            for (int col = 0; col < visibleColumns.Count; col++)
                            {
                                string value = dgvResults.Rows[row].Cells[visibleColumns[col].Index].Value?.ToString() ?? "";
                                table.Rows[row + 1].Cells[col].Paragraphs[0].Append(value);
                            }

                            if (hasFinalResults)
                            {
                                string finalResult = dgvFinalResults.Rows[row].Cells[0].Value?.ToString() ?? "";
                                table.Rows[row + 1].Cells[columnCount - 1].Paragraphs[0].Append(finalResult);
                            }
                        }

                        for (int r = 0; r < table.RowCount; r++)
                        {
                            for (int c = 0; c < table.Rows[r].Cells.Count; c++)
                            {
                                foreach (var p in table.Rows[r].Cells[c].Paragraphs)
                                {
                                    p.FontSize(12f);
                                }
                            }
                        }

                        doc.InsertTable(table);
                        doc.InsertParagraph(Environment.NewLine);
                        if (hasFinalResults)
                        {
                            if (chart.Visible)
                            {
                                var bitmap = new Bitmap(chart.Width, chart.Height);
                                chart.DrawToBitmap(bitmap, new Rectangle(0, 0, chart.Width, chart.Height));
                                string imagePath = Path.Combine(Path.GetTempPath(), "chart.png");
                                bitmap.Save(imagePath, ImageFormat.Png);
                                var chartImage = doc.AddImage(imagePath);
                                var picture = chartImage.CreatePicture();
                                picture.Width = 300;
                                picture.Height = 300;
                                doc.InsertParagraph().AppendPicture(picture).Alignment = Alignment.center;
                            }
                            else
                            {
                                var bitmap = new Bitmap(pieChart.Width, pieChart.Height);
                                pieChart.DrawToBitmap(bitmap, new Rectangle(0, 0, pieChart.Width, pieChart.Height));
                                string imagePath = Path.Combine(Path.GetTempPath(), "chart.png");
                                bitmap.Save(imagePath, ImageFormat.Png);
                                var chartImage = doc.AddImage(imagePath);
                                var picture = chartImage.CreatePicture();
                                picture.Width = 300;
                                picture.Height = 300;
                                doc.InsertParagraph().AppendPicture(picture).Alignment = Alignment.center;
                            }
                        }

                        // Сохраняем
                        doc.Save();
                    }

                    MessageBox.Show("Отчет успешно сохранён!", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
        }

        private void ExselButton_Click(object sender, EventArgs e)
        {
            using (SaveFileDialog saveFileDialog = new SaveFileDialog())
            {
                saveFileDialog.Filter = "Excel Workbook (*.xlsx)|*.xlsx";
                saveFileDialog.Title = "Сохранить Excel-отчёт";

                if (saveFileDialog.ShowDialog() == DialogResult.OK)
                {
                    var workbook = new XLWorkbook();
                    var worksheet = workbook.Worksheets.Add("Отчёт");

                    int currentRow = 1;
                    int currentCol = 1;

                    // Заголовки из dgvResults
                    foreach (DataGridViewColumn col in dgvResults.Columns)
                    {
                        if (col.Visible)
                        {
                            worksheet.Cell(currentRow, currentCol).Value = col.HeaderText;
                            currentCol++;
                        }
                    }

                    int resultsColumnsCount = currentCol - 1; // Кол-во видимых столбцов в dgvResults

                    // Проверка наличия непустых данных в dgvFinalResults
                        bool hasFinalResults = dgvFinalResults.Rows
                        .Cast<DataGridViewRow>()
                        .Any(row => !row.IsNewRow && row.Cells[0].Value != null && !string.IsNullOrWhiteSpace(row.Cells[0].Value.ToString()));

                    // Добавляем заголовок "Итог", если есть данные
                    int finalColStart = resultsColumnsCount + 1;
                    if (hasFinalResults)
                    {
                        worksheet.Cell(1, finalColStart).Value = dgvFinalResults.Columns[0].HeaderText;
                    }

                    // Данные строк
                    for (int i = 0; i < dgvResults.Rows.Count; i++)
                    {
                        var row = dgvResults.Rows[i];
                        if (row.IsNewRow) continue;

                        currentRow = i + 2;
                        currentCol = 1;

                        foreach (DataGridViewColumn col in dgvResults.Columns)
                        {
                            if (col.Visible)
                            {
                                worksheet.Cell(currentRow, currentCol).Value = row.Cells[col.Index].Value?.ToString();
                                currentCol++;
                            }
                        }

                        // Добавляем "Итог" только если есть данные
                        if (hasFinalResults)
                        {
                            worksheet.Cell(currentRow, finalColStart).Value = dgvFinalResults.Rows[i].Cells[0].Value?.ToString();
                        }
                    }

                    worksheet.Columns().AdjustToContents();

                    int lastRow = Math.Max(dgvResults.Rows.Count + 1, dgvFinalResults.Rows.Count + 1);
                    int lastCol = hasFinalResults ? finalColStart : resultsColumnsCount;

                    var usedRange = worksheet.Range(1, 1, lastRow, lastCol);
                    usedRange.Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
                    usedRange.Style.Border.InsideBorder = XLBorderStyleValues.Thin;

                    // Сохраняем
                    workbook.SaveAs(saveFileDialog.FileName);
                    MessageBox.Show("Отчёт успешно сохранён!", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
        }
    }



}
