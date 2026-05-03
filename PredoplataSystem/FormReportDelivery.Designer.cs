namespace PredoplataSystem
{
    partial class FormReportDelivery
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.labelClients = new System.Windows.Forms.Label();
            this.clbClients = new System.Windows.Forms.CheckedListBox();
            this.labelDate = new System.Windows.Forms.Label();
            this.dtpDate = new System.Windows.Forms.DateTimePicker();
            this.btnGenerate = new System.Windows.Forms.Button();
            this.btnExport = new System.Windows.Forms.Button();
            this.dgvReport = new System.Windows.Forms.DataGridView();
            this.lblTotal = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dgvReport)).BeginInit();
            this.SuspendLayout();

            // labelClients
            this.labelClients.AutoSize = true;
            this.labelClients.Location = new System.Drawing.Point(15, 15);
            this.labelClients.Text = "Выберите клиентов:";

            // clbClients
            this.clbClients.Location = new System.Drawing.Point(15, 35);
            this.clbClients.Size = new System.Drawing.Size(250, 150);
            this.clbClients.CheckOnClick = true;

            // labelDate
            this.labelDate.AutoSize = true;
            this.labelDate.Location = new System.Drawing.Point(280, 15);
            this.labelDate.Text = "На дату:";

            // dtpDate
            this.dtpDate.Location = new System.Drawing.Point(280, 35);
            this.dtpDate.Size = new System.Drawing.Size(200, 20);

            // btnGenerate
            this.btnGenerate.Location = new System.Drawing.Point(280, 70);
            this.btnGenerate.Size = new System.Drawing.Size(200, 30);
            this.btnGenerate.Text = "Сформировать отчёт";
            this.btnGenerate.Click += new System.EventHandler(this.btnGenerate_Click);

            // btnExport
            this.btnExport.Location = new System.Drawing.Point(280, 110);
            this.btnExport.Size = new System.Drawing.Size(200, 30);
            this.btnExport.Text = "Экспорт в Excel";
            this.btnExport.Click += new System.EventHandler(this.btnExport_Click);

            // dgvReport
            this.dgvReport.Location = new System.Drawing.Point(15, 195);
            this.dgvReport.Size = new System.Drawing.Size(650, 250);
            this.dgvReport.ReadOnly = true;

            // lblTotal
            this.lblTotal.AutoSize = true;
            this.lblTotal.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold);
            this.lblTotal.Location = new System.Drawing.Point(15, 455);

            // FormReportDelivery
            this.ClientSize = new System.Drawing.Size(680, 480);
            this.Controls.Add(this.labelClients);
            this.Controls.Add(this.clbClients);
            this.Controls.Add(this.labelDate);
            this.Controls.Add(this.dtpDate);
            this.Controls.Add(this.btnGenerate);
            this.Controls.Add(this.btnExport);
            this.Controls.Add(this.dgvReport);
            this.Controls.Add(this.lblTotal);
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Отчёт: Товары к отгрузке";
            ((System.ComponentModel.ISupportInitialize)(this.dgvReport)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private System.Windows.Forms.Label labelClients;
        private System.Windows.Forms.CheckedListBox clbClients;
        private System.Windows.Forms.Label labelDate;
        private System.Windows.Forms.DateTimePicker dtpDate;
        private System.Windows.Forms.Button btnGenerate;
        private System.Windows.Forms.Button btnExport;
        private System.Windows.Forms.DataGridView dgvReport;
        private System.Windows.Forms.Label lblTotal;
    }
}