using Npgsql;
using System;
using System.Data;
using System.Windows.Forms;

namespace PredoplataSystem
{
    public partial class FormEntity : Form
    {
        private TablesEnum tableType;
        private DataTable dataTable = new DataTable();
        private NpgsqlConnection connection;

        public FormEntity(NpgsqlConnection con, TablesEnum tableType)
        {
            InitializeComponent();
            this.connection = con;
            this.tableType = tableType;
            this.Text = GetFormTitle();
            LoadData();
        }

        private string GetFormTitle()
        {
            switch (tableType)
            {
                case TablesEnum.Clients: return "Клиенты";
                case TablesEnum.Products: return "Товары";
                case TablesEnum.Payments: return "Оплаты";
                default: return "Справочник";
            }
        }

        private void LoadData()
        {
            string sql = "";
            switch (tableType)
            {
                case TablesEnum.Clients:
                    sql = "SELECT id, full_name AS \"ФИО\", address AS \"Адрес\", phone AS \"Телефон\" FROM clients ORDER BY id";
                    break;
                case TablesEnum.Products:
                    sql = "SELECT id, name AS \"Наименование\", unit AS \"Ед.изм.\", price AS \"Цена\" FROM products ORDER BY id";
                    break;
                case TablesEnum.Payments:
                    sql = "SELECT p.id, c.full_name AS \"Клиент\", p.payment_date AS \"Дата оплаты\", " +
                          "p.amount AS \"Сумма\", p.payment_type AS \"Тип оплаты\" " +
                          "FROM payments p " +
                          "JOIN contracts ct ON p.contract_id = ct.id " +
                          "JOIN clients c ON ct.client_id = c.id " +
                          "ORDER BY p.id";
                    break;
            }

            NpgsqlDataAdapter da = new NpgsqlDataAdapter(sql, connection);
            dataTable.Clear();
            da.Fill(dataTable);
            dataGridView1.DataSource = dataTable;

            if (dataGridView1.Columns["id"] != null)
                dataGridView1.Columns["id"].Visible = false;

            dataGridView1.ReadOnly = true;
            dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridView1.MultiSelect = false;
        }

        private void addToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (tableType == TablesEnum.Clients)
            {
                FormClientEdit f = new FormClientEdit(connection, -1);
                if (f.ShowDialog() == DialogResult.OK) LoadData();
            }
            else if (tableType == TablesEnum.Products)
            {
                FormProductEdit f = new FormProductEdit(connection, -1);
                if (f.ShowDialog() == DialogResult.OK) LoadData();
            }
        }

        private void editToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow == null) return;
            int id = Convert.ToInt32(dataGridView1.CurrentRow.Cells["id"].Value);

            if (tableType == TablesEnum.Clients)
            {
                FormClientEdit f = new FormClientEdit(connection, id);
                if (f.ShowDialog() == DialogResult.OK) LoadData();
            }
            else if (tableType == TablesEnum.Products)
            {
                FormProductEdit f = new FormProductEdit(connection, id);
                if (f.ShowDialog() == DialogResult.OK) LoadData();
            }
        }

        private void deleteToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow == null) return;
            int id = Convert.ToInt32(dataGridView1.CurrentRow.Cells["id"].Value);

            if (MessageBox.Show("Удалить запись?", "Подтверждение",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                string sql = "";
                switch (tableType)
                {
                    case TablesEnum.Clients:
                        sql = "DELETE FROM clients WHERE id = @id";
                        break;
                    case TablesEnum.Products:
                        sql = "DELETE FROM products WHERE id = @id";
                        break;
                    case TablesEnum.Payments:
                        sql = "DELETE FROM payments WHERE id = @id";
                        break;
                }

                NpgsqlCommand cmd = new NpgsqlCommand(sql, connection);
                cmd.Parameters.AddWithValue("@id", id);
                cmd.ExecuteNonQuery();
                LoadData();
            }
        }
    }
}