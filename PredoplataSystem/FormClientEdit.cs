using Npgsql;
using System;
using System.Windows.Forms;

namespace PredoplataSystem
{
    public partial class FormClientEdit : Form
    {
        private int clientId;
        private NpgsqlConnection connection;

        public FormClientEdit(NpgsqlConnection con, int clientId)
        {
            InitializeComponent();
            this.connection = con;
            this.clientId = clientId;

            if (clientId != -1)
            {
                this.Text = "Изменить клиента";
                LoadClientData();
            }
            else
            {
                this.Text = "Добавить клиента";
            }
        }

        private void LoadClientData()
        {
            string sql = "SELECT full_name, address, phone FROM clients WHERE id = @id";
            NpgsqlCommand cmd = new NpgsqlCommand(sql, connection);
            cmd.Parameters.AddWithValue("@id", clientId);
            NpgsqlDataReader reader = cmd.ExecuteReader();
            if (reader.Read())
            {
                tbName.Text = reader["full_name"].ToString();
                tbAddr.Text = reader["address"].ToString();
                tbPhone.Text = reader["phone"].ToString();
            }
            reader.Close();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(tbName.Text))
            {
                MessageBox.Show("Введите ФИО клиента!");
                return;
            }

            try
            {
                string sql;
                if (clientId == -1)
                    sql = "INSERT INTO clients (full_name, address, phone) VALUES (@name, @addr, @phone)";
                else
                    sql = "UPDATE clients SET full_name=@name, address=@addr, phone=@phone WHERE id=@id";

                NpgsqlCommand cmd = new NpgsqlCommand(sql, connection);
                cmd.Parameters.AddWithValue("@name", tbName.Text);
                cmd.Parameters.AddWithValue("@addr", tbAddr.Text);
                cmd.Parameters.AddWithValue("@phone", tbPhone.Text);
                if (clientId != -1) cmd.Parameters.AddWithValue("@id", clientId);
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