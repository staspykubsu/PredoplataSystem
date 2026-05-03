using Npgsql;
using System;
using System.Data;
using System.Windows.Forms;

namespace PredoplataSystem
{
    public partial class FormContractEdit : Form
    {
        private int contractId;
        private NpgsqlConnection connection;

        public FormContractEdit(NpgsqlConnection con, int contractId)
        {
            InitializeComponent();
            this.connection = con;
            this.contractId = contractId;
            LoadClients();
            LoadStatuses();
            LoadProducts();
            SetupGrid();

            if (contractId == -1)
            {
                this.Text = "Новый договор";
                dtpDate.Value = DateTime.Now;
            }
            else
            {
                this.Text = "Изменить договор";
                LoadContractData();
            }
        }

        private void SetupGrid()
        {
            dgvItems.AllowUserToAddRows = false;
            dgvItems.ReadOnly = false;
            dgvItems.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvItems.MultiSelect = false;
            dgvItems.Columns.Clear();

            dgvItems.Columns.Add("product_id", "ID товара");
            dgvItems.Columns["product_id"].Visible = false;
            dgvItems.Columns.Add("product_name", "Товар");
            dgvItems.Columns["product_name"].ReadOnly = true;
            dgvItems.Columns.Add("price", "Цена");
            dgvItems.Columns["price"].DefaultCellStyle.Format = "N2";
            dgvItems.Columns.Add("quantity", "Количество");
            dgvItems.Columns.Add("sum", "Сумма");
            dgvItems.Columns["sum"].ReadOnly = true;
            dgvItems.Columns["sum"].DefaultCellStyle.Format = "N2";
            dgvItems.Columns.Add("shipped", "Отгружено");

            // Кнопка удаления
            DataGridViewButtonColumn btn = new DataGridViewButtonColumn();
            btn.Name = "delete_btn";
            btn.HeaderText = "";
            btn.Text = "X";
            btn.UseColumnTextForButtonValue = true;
            dgvItems.Columns.Add(btn);

            dgvItems.CellClick += dgvItems_CellClick;
            dgvItems.CellEndEdit += dgvItems_CellEndEdit;
        }

        private void dgvItems_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && e.ColumnIndex == dgvItems.Columns["delete_btn"].Index)
            {
                dgvItems.Rows.RemoveAt(e.RowIndex);
                UpdateTotal();
            }
        }

        private void dgvItems_CellEndEdit(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && (e.ColumnIndex == dgvItems.Columns["quantity"].Index ||
                                    e.ColumnIndex == dgvItems.Columns["price"].Index))
            {
                UpdateRowSum(e.RowIndex);
                UpdateTotal();
            }
        }

        private void UpdateRowSum(int rowIndex)
        {
            var row = dgvItems.Rows[rowIndex];
            if (row.Cells["quantity"].Value != null && row.Cells["price"].Value != null)
            {
                decimal qty = Convert.ToDecimal(row.Cells["quantity"].Value);
                decimal price = Convert.ToDecimal(row.Cells["price"].Value);
                row.Cells["sum"].Value = qty * price;
            }
        }

        private void UpdateTotal()
        {
            decimal total = 0;
            foreach (DataGridViewRow row in dgvItems.Rows)
            {
                if (row.IsNewRow) continue;
                if (row.Cells["sum"].Value != null)
                    total += Convert.ToDecimal(row.Cells["sum"].Value);
            }
            lblTotal.Text = $"Общая сумма: {total:N2} руб.";
        }

        private void LoadClients()
        {
            string sql = "SELECT id, full_name FROM clients ORDER BY full_name";
            NpgsqlDataAdapter da = new NpgsqlDataAdapter(sql, connection);
            DataTable dt = new DataTable();
            da.Fill(dt);
            cmbClient.DisplayMember = "full_name";
            cmbClient.ValueMember = "id";
            cmbClient.DataSource = dt;
        }

        private void LoadStatuses()
        {
            string sql = "SELECT id, name FROM contract_statuses ORDER BY id";
            NpgsqlDataAdapter da = new NpgsqlDataAdapter(sql, connection);
            DataTable dt = new DataTable();
            da.Fill(dt);
            cmbStatus.DisplayMember = "name";
            cmbStatus.ValueMember = "id";
            cmbStatus.DataSource = dt;
        }

        private void LoadProducts()
        {
            string sql = "SELECT id, name || ' (' || unit || ')' as display_name FROM products ORDER BY name";
            NpgsqlDataAdapter da = new NpgsqlDataAdapter(sql, connection);
            DataTable dt = new DataTable();
            da.Fill(dt);
            cmbProduct.DisplayMember = "display_name";
            cmbProduct.ValueMember = "id";
            cmbProduct.DataSource = dt;
        }

        private void LoadContractData()
        {
            string sql = "SELECT client_id, contract_date, status_id FROM contracts WHERE id = @id";
            NpgsqlCommand cmd = new NpgsqlCommand(sql, connection);
            cmd.Parameters.AddWithValue("@id", contractId);
            NpgsqlDataReader reader = cmd.ExecuteReader();
            if (reader.Read())
            {
                cmbClient.SelectedValue = reader["client_id"];
                dtpDate.Value = Convert.ToDateTime(reader["contract_date"]);
                cmbStatus.SelectedValue = reader["status_id"];
            }
            reader.Close();

            // Загружаем позиции
            sql = @"SELECT ci.product_id, p.name, ci.price, ci.quantity, ci.shipped_quantity 
                   FROM contract_items ci JOIN products p ON ci.product_id = p.id 
                   WHERE ci.contract_id = @id";
            cmd = new NpgsqlCommand(sql, connection);
            cmd.Parameters.AddWithValue("@id", contractId);
            reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                dgvItems.Rows.Add(
                    reader["product_id"],
                    reader["name"],
                    reader["price"],
                    reader["quantity"],
                    Convert.ToDecimal(reader["quantity"]) * Convert.ToDecimal(reader["price"]),
                    reader["shipped_quantity"]
                );
            }
            reader.Close();
            UpdateTotal();
        }

        private void btnAddProduct_Click(object sender, EventArgs e)
        {
            if (cmbProduct.SelectedItem == null) return;

            DataRowView product = (DataRowView)cmbProduct.SelectedItem;
            int prodId = Convert.ToInt32(product["id"]);
            string prodName = product["display_name"].ToString();

            dgvItems.Rows.Add(prodId, prodName, nudPrice.Value, nudQuantity.Value,
                            nudPrice.Value * nudQuantity.Value, 0);
            UpdateTotal();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (dgvItems.Rows.Count == 0)
            {
                MessageBox.Show("Добавьте хотя бы один товар!");
                return;
            }

            try
            {
                using (var transaction = connection.BeginTransaction())
                {
                    if (contractId == -1) // Создание
                    {
                        NpgsqlCommand cmd = new NpgsqlCommand(
                            "INSERT INTO contracts (client_id, contract_date, status_id, total_amount) VALUES (@cid, @date, @sid, @total) RETURNING id",
                            connection, transaction);
                        cmd.Parameters.AddWithValue("@cid", cmbClient.SelectedValue);
                        cmd.Parameters.AddWithValue("@date", dtpDate.Value);
                        cmd.Parameters.AddWithValue("@sid", cmbStatus.SelectedValue);
                        cmd.Parameters.AddWithValue("@total", 0);
                        contractId = Convert.ToInt32(cmd.ExecuteScalar());
                    }
                    else // Обновление
                    {
                        NpgsqlCommand cmd = new NpgsqlCommand(
                            "UPDATE contracts SET client_id=@cid, contract_date=@date, status_id=@sid WHERE id=@id",
                            connection, transaction);
                        cmd.Parameters.AddWithValue("@cid", cmbClient.SelectedValue);
                        cmd.Parameters.AddWithValue("@date", dtpDate.Value);
                        cmd.Parameters.AddWithValue("@sid", cmbStatus.SelectedValue);
                        cmd.Parameters.AddWithValue("@id", contractId);
                        cmd.ExecuteNonQuery();

                        // Удаляем старые позиции
                        cmd = new NpgsqlCommand("DELETE FROM contract_items WHERE contract_id=@id", connection, transaction);
                        cmd.Parameters.AddWithValue("@id", contractId);
                        cmd.ExecuteNonQuery();
                    }

                    // Добавляем позиции
                    decimal totalSum = 0;
                    foreach (DataGridViewRow row in dgvItems.Rows)
                    {
                        if (row.IsNewRow) continue;

                        int prodId = Convert.ToInt32(row.Cells["product_id"].Value);
                        decimal price = Convert.ToDecimal(row.Cells["price"].Value);
                        int qty = Convert.ToInt32(row.Cells["quantity"].Value);
                        int shipped = row.Cells["shipped"].Value != null ? Convert.ToInt32(row.Cells["shipped"].Value) : 0;

                        totalSum += price * qty;

                        NpgsqlCommand itemCmd = new NpgsqlCommand(
                            "INSERT INTO contract_items (contract_id, product_id, quantity, price, shipped_quantity) " +
                            "VALUES (@cid, @pid, @qty, @price, @shipped)",
                            connection, transaction);
                        itemCmd.Parameters.AddWithValue("@cid", contractId);
                        itemCmd.Parameters.AddWithValue("@pid", prodId);
                        itemCmd.Parameters.AddWithValue("@qty", qty);
                        itemCmd.Parameters.AddWithValue("@price", price);
                        itemCmd.Parameters.AddWithValue("@shipped", shipped);
                        itemCmd.ExecuteNonQuery();
                    }

                    // Обновляем общую сумму
                    NpgsqlCommand updCmd = new NpgsqlCommand(
                        "UPDATE contracts SET total_amount = @total WHERE id = @id", connection, transaction);
                    updCmd.Parameters.AddWithValue("@total", totalSum);
                    updCmd.Parameters.AddWithValue("@id", contractId);
                    updCmd.ExecuteNonQuery();

                    transaction.Commit();
                    DialogResult = DialogResult.OK;
                    Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка при сохранении: " + ex.Message);
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }
    }
}