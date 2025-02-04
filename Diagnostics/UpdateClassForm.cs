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
        // Событие для уведомления о закрытии формы
        public event EventHandler UpdateClassFormClosed;

        string connString = "Server=localhost;Port=5432;Database=Diagnostics;UserId=postgres;Password=PastFutur27;";
        int ClassID;
        public UpdateClassForm(object classId, object classNum, object year)
        {
            InitializeComponent();
            this.Font = new Font("Segoe UI", 10, FontStyle.Regular);

            ClassID = Convert.ToInt32(classId);
            ClassNumTextBox.Text = classNum.ToString();
            YearComboBox.Text = year.ToString();
        }

        private void UpdateClassButton_Click(object sender, EventArgs e)
        {
            var conn = new NpgsqlConnection(connString);

            string ClassNum = ClassNumTextBox.Text;
            string Year = YearComboBox.Text;

            NpgsqlCommand command = new NpgsqlCommand($"UPDATE \"Classes\" SET \"ClassNum\" = @ClassNum,\"Year\" = @Year WHERE \"ClassID\" = @ClassID", conn);
            command.Parameters.AddWithValue("@ClassID", ClassID);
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
            UpdateClassFormClosed?.Invoke(this, EventArgs.Empty);
        }

    }
}
