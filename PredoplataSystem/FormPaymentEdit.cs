using Npgsql;
using System;
using System.Windows.Forms;

namespace PredoplataSystem
{
    public partial class FormPaymentEdit : Form
    {
        private int contractId;
        private NpgsqlConnection connection;

        public FormPaymentEdit(NpgsqlConnection con, int contractId)
        {
            InitializeComponent();
            this.connection = con;
            this.contractId = contractId;
            dtpDate.Value = DateTime.Now;
            LoadContractInfo();
        }

        private void LoadContractInfo()
        {
            string sql = @"SELECT cl.full_name, ct.total_amount, 
                          COALESCE((SELECT SUM(amount) FROM payments WHERE contract_id = ct.id), 0) as paid
                          FROM contracts ct JOIN clients cl ON ct.client_id = cl.id 
                          WHERE ct.id = @id";
            NpgsqlCommand cmd = new NpgsqlCommand(sql, connection);
            cmd.Parameters.AddWithValue("@id", contractId);
            NpgsqlDataReader reader = cmd.ExecuteReader();
            if (reader.Read())
            {
                lblInfo.Text = $"Клиент: {reader["full_name"]}\n" +
                              $"Сумма договора: {Convert.ToDecimal(reader["total_amount"]):N2} руб.\n" +
                              $"Уже оплачено: {Convert.ToDecimal(reader["paid"]):N2} руб.\n" +
                              $"Осталось оплатить: {(Convert.ToDecimal(reader["total_amount"]) - Convert.ToDecimal(reader["paid"])):N2} руб.";
            }
            reader.Close();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                NpgsqlCommand cmd = new NpgsqlCommand(
                    "INSERT INTO payments (contract_id, payment_date, amount, payment_type) VALUES (@cid, @date, @amount, @type)",
                    connection);
                cmd.Parameters.AddWithValue("@cid", contractId);
                cmd.Parameters.AddWithValue("@date", dtpDate.Value);
                cmd.Parameters.AddWithValue("@amount", nudAmount.Value);
                cmd.Parameters.AddWithValue("@type", cmbPaymentType.Text);
                cmd.ExecuteNonQuery();

                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка: " + ex.Message);
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }
    }
}