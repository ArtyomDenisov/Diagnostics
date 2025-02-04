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
    public partial class AddNewClassForm : Form
    {
        // Событие для уведомления о закрытии формы
        public event EventHandler AddNewClassFormClosed;

        string connString = "Server=localhost;Port=5432;Database=Diagnostics;UserId=postgres;Password=PastFutur27;";

        public AddNewClassForm()
        {
            InitializeComponent();
            this.Font = new Font("Segoe UI", 10, FontStyle.Regular);
        }

        private void AddNewClassButton_Click(object sender, EventArgs e)
        {
            var conn = new NpgsqlConnection(connString);

            string ClassNum = ClassNumTextBox.Text;
            string Year = YearComboBox.Text;

            NpgsqlCommand command = new NpgsqlCommand($"INSERT INTO \"Classes\" (\"ClassNum\",\"Year\") VALUES (@ClassNum,@Year)", conn);
            command.Parameters.AddWithValue("@ClassNum", ClassNum);
            command.Parameters.AddWithValue("@Year", Year);

            conn.Open();
            command.ExecuteNonQuery();
            conn.Close();

            this.Close();
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            base.OnFormClosed(e);
            // Вызов события при закрытии формы
            AddNewClassFormClosed?.Invoke(this, EventArgs.Empty);
        }
    }
}
