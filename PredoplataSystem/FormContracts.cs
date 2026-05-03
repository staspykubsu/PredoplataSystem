using Npgsql;
using System;
using System.Data;
using System.Windows.Forms;

namespace PredoplataSystem
{
    public partial class FormContracts : Form
    {
        private NpgsqlConnection connection;
        private DataTable contractsTable = new DataTable();
        private DataTable itemsTable = new DataTable();

        public FormContracts(NpgsqlConnection con)
        {
            InitializeComponent();
            this.connection = con;
            LoadContracts();
        }

        private void LoadContracts()
        {
            string sql = @"SELECT ct.id, cl.full_name AS ""Клиент"", ct.contract_date AS ""Дата договора"", 
                          st.name AS ""Статус"", ct.total_amount AS ""Сумма договора"",
                          COALESCE(p.sum_paid, 0) AS ""Оплачено""
                          FROM contracts ct 
                          JOIN clients cl ON ct.client_id = cl.id 
                          JOIN contract_statuses st ON ct.status_id = st.id
                          LEFT JOIN (SELECT contract_id, SUM(amount) as sum_paid FROM payments GROUP BY contract_id) p 
                          ON ct.id = p.contract_id
                          ORDER BY ct.id DESC";

            NpgsqlDataAdapter da = new NpgsqlDataAdapter(sql, connection);
            contractsTable.Clear();
            da.Fill(contractsTable);
            dgvContracts.DataSource = contractsTable;

            if (dgvContracts.Columns["id"] != null)
                dgvContracts.Columns["id"].Visible = false;
        }

        private void dgvContracts_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0) LoadContractItems();
        }

        private void LoadContractItems()
        {
            if (dgvContracts.CurrentRow == null) return;
            int contractId = Convert.ToInt32(dgvContracts.CurrentRow.Cells["id"].Value);

            string sql = @"SELECT ci.id, p.name AS ""Товар"", p.unit AS ""Ед.изм."", 
                          ci.quantity AS ""Законтрактовано"", ci.price AS ""Цена"",
                          ci.quantity * ci.price AS ""Сумма"",
                          ci.shipped_quantity AS ""Отгружено"",
                          ci.quantity - ci.shipped_quantity AS ""Осталось отгрузить""
                          FROM contract_items ci 
                          JOIN products p ON ci.product_id = p.id 
                          WHERE ci.contract_id = @id";

            NpgsqlDataAdapter da = new NpgsqlDataAdapter(sql, connection);
            da.SelectCommand.Parameters.AddWithValue("@id", contractId);
            itemsTable.Clear();
            da.Fill(itemsTable);
            dgvItems.DataSource = itemsTable;

            if (dgvItems.Columns["id"] != null)
                dgvItems.Columns["id"].Visible = false;
        }

        private void addContractToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FormContractEdit f = new FormContractEdit(connection, -1);
            if (f.ShowDialog() == DialogResult.OK)
            {
                LoadContracts();
                LoadContractItems();
            }
        }

        private void editContractToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (dgvContracts.CurrentRow == null) return;
            int contractId = Convert.ToInt32(dgvContracts.CurrentRow.Cells["id"].Value);

            FormContractEdit f = new FormContractEdit(connection, contractId);
            if (f.ShowDialog() == DialogResult.OK)
            {
                LoadContracts();
                LoadContractItems();
            }
        }

        private void addPaymentToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (dgvContracts.CurrentRow == null) return;
            int contractId = Convert.ToInt32(dgvContracts.CurrentRow.Cells["id"].Value);

            FormPaymentEdit f = new FormPaymentEdit(connection, contractId);
            if (f.ShowDialog() == DialogResult.OK) LoadContracts();
        }
    }
}