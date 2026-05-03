using Npgsql;
using System;
using System.Data;
using System.Windows.Forms;

namespace PredoplataSystem
{
    public partial class FormReportRatio : Form
    {
        private NpgsqlConnection connection;

        public FormReportRatio(NpgsqlConnection con)
        {
            InitializeComponent();
            this.connection = con;
            dtpFrom.Value = DateTime.Now.AddMonths(-1);
            dtpTo.Value = DateTime.Now;
            SetupGrid();
        }

        private void SetupGrid()
        {
            dgvReport.ReadOnly = true;
            dgvReport.AllowUserToAddRows = false;
        }

        private void btnGenerate_Click(object sender, EventArgs e)
        {
            string sql = @"SELECT p.name AS ""Товар"", p.unit AS ""Ед.изм."",
                          SUM(ci.quantity) AS ""Законтрактовано"",
                          SUM(ci.shipped_quantity) AS ""Отгружено"",
                          CASE WHEN SUM(ci.quantity) > 0 
                               THEN ROUND(SUM(ci.shipped_quantity)::numeric / SUM(ci.quantity) * 100, 1)
                               ELSE 0 
                          END AS ""% выполнения""
                          FROM contract_items ci 
                          JOIN products p ON ci.product_id = p.id 
                          JOIN contracts ct ON ci.contract_id = ct.id
                          WHERE ct.contract_date BETWEEN @from AND @to
                          GROUP BY p.id, p.name, p.unit
                          ORDER BY ""% выполнения"" ASC";

            NpgsqlCommand cmd = new NpgsqlCommand(sql, connection);
            cmd.Parameters.AddWithValue("@from", dtpFrom.Value);
            cmd.Parameters.AddWithValue("@to", dtpTo.Value);
            NpgsqlDataAdapter da = new NpgsqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            da.Fill(dt);
            dgvReport.DataSource = dt;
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
            sheet.Name = "Соотношение";

            for (int i = 0; i < dgvReport.Columns.Count; i++)
                sheet.Cells[1, i + 1] = dgvReport.Columns[i].HeaderText;

            for (int i = 0; i < dgvReport.Rows.Count; i++)
                for (int j = 0; j < dgvReport.Columns.Count; j++)
                    sheet.Cells[i + 2, j + 1] = dgvReport.Rows[i].Cells[j].Value?.ToString() ?? "";

            MessageBox.Show("Отчёт экспортирован в Excel!");
        }
    }
}