namespace Diagnostics
{
    public partial class StartForm : Form
    {
        public StartForm()
        {
            InitializeComponent();
            this.Font = new Font("Segoe UI", 10, FontStyle.Regular);
        }

        private void button1_Click(object sender, EventArgs e)
        {
            MainForm mainForm = new MainForm();
            this.Hide(); // Скрываем текущую форму
            mainForm.ShowDialog(); // Показываем вторую форму
            this.Close(); // Закрываем текущую форму после завершения работы второй
        }
    }
}
