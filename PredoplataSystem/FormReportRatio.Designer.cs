namespace PredoplataSystem
{
    partial class FormReportRatio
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
            this.labelFrom = new System.Windows.Forms.Label();
            this.labelTo = new System.Windows.Forms.Label();
            this.dtpFrom = new System.Windows.Forms.DateTimePicker();
            this.dtpTo = new System.Windows.Forms.DateTimePicker();
            this.btnGenerate = new System.Windows.Forms.Button();
            this.btnExport = new System.Windows.Forms.Button();
            this.dgvReport = new System.Windows.Forms.DataGridView();
            ((System.ComponentModel.ISupportInitialize)(this.dgvReport)).BeginInit();
            this.SuspendLayout();

            // labelFrom
            this.labelFrom.AutoSize = true;
            this.labelFrom.Location = new System.Drawing.Point(15, 20);
            this.labelFrom.Text = "С даты:";

            // dtpFrom
            this.dtpFrom.Location = new System.Drawing.Point(15, 40);
            this.dtpFrom.Size = new System.Drawing.Size(200, 20);

            // labelTo
            this.labelTo.AutoSize = true;
            this.labelTo.Location = new System.Drawing.Point(15, 70);
            this.labelTo.Text = "По дату:";

            // dtpTo
            this.dtpTo.Location = new System.Drawing.Point(15, 90);
            this.dtpTo.Size = new System.Drawing.Size(200, 20);

            // btnGenerate
            this.btnGenerate.Location = new System.Drawing.Point(15, 130);
            this.btnGenerate.Size = new System.Drawing.Size(200, 30);
            this.btnGenerate.Text = "Сформировать отчёт";
            this.btnGenerate.Click += new System.EventHandler(this.btnGenerate_Click);

            // btnExport
            this.btnExport.Location = new System.Drawing.Point(15, 170);
            this.btnExport.Size = new System.Drawing.Size(200, 30);
            this.btnExport.Text = "Экспорт в Excel";
            this.btnExport.Click += new System.EventHandler(this.btnExport_Click);

            // dgvReport
            this.dgvReport.Location = new System.Drawing.Point(230, 15);
            this.dgvReport.Size = new System.Drawing.Size(450, 420);
            this.dgvReport.ReadOnly = true;

            // FormReportRatio
            this.ClientSize = new System.Drawing.Size(700, 450);
            this.Controls.Add(this.labelFrom);
            this.Controls.Add(this.dtpFrom);
            this.Controls.Add(this.labelTo);
            this.Controls.Add(this.dtpTo);
            this.Controls.Add(this.btnGenerate);
            this.Controls.Add(this.btnExport);
            this.Controls.Add(this.dgvReport);
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Отчёт: Соотношение отгрузок";
            ((System.ComponentModel.ISupportInitialize)(this.dgvReport)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private System.Windows.Forms.Label labelFrom;
        private System.Windows.Forms.Label labelTo;
        private System.Windows.Forms.DateTimePicker dtpFrom;
        private System.Windows.Forms.DateTimePicker dtpTo;
        private System.Windows.Forms.Button btnGenerate;
        private System.Windows.Forms.Button btnExport;
        private System.Windows.Forms.DataGridView dgvReport;
    }
}