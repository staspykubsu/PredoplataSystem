using Npgsql;
using System;
using System.Data;
using System.Windows.Forms;

namespace PredoplataSystem
{
    public partial class FormReportDelivery : Form
    {
        private NpgsqlConnection connection;

        public FormReportDelivery(NpgsqlConnection con)
        {
            InitializeComponent();
            this.connection = con;
            dtpDate.Value = DateTime.Now;
            LoadClients();
            SetupGrid();
        }

        private void SetupGrid()
        {
            dgvReport.ReadOnly = true;
            dgvReport.AllowUserToAddRows = false;
            dgvReport.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        }

        private void LoadClients()
        {
            string sql = "SELECT id, full_name FROM clients ORDER BY full_name";
            NpgsqlDataAdapter da = new NpgsqlDataAdapter(sql, connection);
            DataTable dt = new DataTable();
            da.Fill(dt);

            clbClients.DataSource = dt;
            clbClients.DisplayMember = "full_name";
            clbClients.ValueMember = "id";
        }

        private void btnGenerate_Click(object sender, EventArgs e)
        {
            System.Collections.Generic.List<int> selectedIds = new System.Collections.Generic.List<int>();
            foreach (object item in clbClients.CheckedItems)
            {
                selectedIds.Add(Convert.ToInt32(((DataRowView)item)["id"]));
            }

            if (selectedIds.Count == 0)
            {
                MessageBox.Show("Выберите хотя бы одного клиента!");
                return;
            }

            string sql = @"SELECT p.name AS ""Товар"", p.unit AS ""Ед.изм."", 
                          SUM(ci.quantity) AS ""Законтрактовано"", 
                          SUM(ci.shipped_quantity) AS ""Отгружено"",
                          SUM(ci.quantity - ci.shipped_quantity) AS ""К отгрузке"",
                          SUM((ci.quantity - ci.shipped_quantity) * ci.price) AS ""Сумма к отгрузке""
                          FROM contract_items ci 
                          JOIN products p ON ci.product_id = p.id 
                          JOIN contracts ct ON ci.contract_id = ct.id
                          WHERE ct.client_id = ANY(@clientIds)
                          AND ci.quantity > ci.shipped_quantity
                          GROUP BY p.id, p.name, p.unit
                          ORDER BY p.name";

            NpgsqlCommand cmd = new NpgsqlCommand(sql, connection);
            cmd.Parameters.AddWithValue("@clientIds", selectedIds.ToArray());
            NpgsqlDataAdapter da = new NpgsqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            da.Fill(dt);
            dgvReport.DataSource = dt;

            lblTotal.Text = $"Всего позиций: {dt.Rows.Count}";
        }

        private void btnExport_Click(object sender, EventArgs e)
        {
            if (dgvReport.Rows.Count == 0)
            {
                MessageBox.Show("Сначала сформируйте отчёт!");
                return;
            }

            Microsoft.Office.Interop.Excel.Application excel = new Microsoft.Office.Interop.Excel.Application();
            excel.Visible = true;
            Microsoft.Office.Interop.Excel.Workbook workbook = excel.Workbooks.Add();
            Microsoft.Office.Interop.Excel.Worksheet sheet = workbook.Sheets[1];
            sheet.Name = "Товары к отгрузке";

            for (int i = 0; i < dgvReport.Columns.Count; i++)
                sheet.Cells[1, i + 1] = dgvReport.Columns[i].HeaderText;

            for (int i = 0; i < dgvReport.Rows.Count; i++)
                for (int j = 0; j < dgvReport.Columns.Count; j++)
                    sheet.Cells[i + 2, j + 1] = dgvReport.Rows[i].Cells[j].Value?.ToString() ?? "";

            MessageBox.Show("Отчёт экспортирован в Excel!");
        }
    }
}