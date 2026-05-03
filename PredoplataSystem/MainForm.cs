using System;
using System.Windows.Forms;

namespace PredoplataSystem
{
    public partial class MainForm : Form
    {
        public MainForm()
        {
            InitializeComponent();
            this.StartPosition = FormStartPosition.CenterScreen;
        }

        private void btnClients_Click(object sender, EventArgs e)
        {
            try
            {
                using (var con = Database.GetConnection())
                {
                    con.Open();
                    FormEntity f = new FormEntity(con, TablesEnum.Clients);
                    f.ShowDialog();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnProducts_Click(object sender, EventArgs e)
        {
            try
            {
                using (var con = Database.GetConnection())
                {
                    con.Open();
                    FormEntity f = new FormEntity(con, TablesEnum.Products);
                    f.ShowDialog();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnContracts_Click(object sender, EventArgs e)
        {
            try
            {
                using (var con = Database.GetConnection())
                {
                    con.Open();
                    FormContracts f = new FormContracts(con);
                    f.ShowDialog();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnPayments_Click(object sender, EventArgs e)
        {
            try
            {
                using (var con = Database.GetConnection())
                {
                    con.Open();
                    FormEntity f = new FormEntity(con, TablesEnum.Payments);
                    f.ShowDialog();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnReportDelivery_Click(object sender, EventArgs e)
        {
            try
            {
                using (var con = Database.GetConnection())
                {
                    con.Open();
                    FormReportDelivery f = new FormReportDelivery(con);
                    f.ShowDialog();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnReportRatio_Click(object sender, EventArgs e)
        {
            try
            {
                using (var con = Database.GetConnection())
                {
                    con.Open();
                    FormReportRatio f = new FormReportRatio(con);
                    f.ShowDialog();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}