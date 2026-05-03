namespace PredoplataSystem
{
    partial class FormContracts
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
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.addContractToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.editContractToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.addPaymentToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.labelContracts = new System.Windows.Forms.Label();
            this.labelItems = new System.Windows.Forms.Label();
            this.dgvContracts = new System.Windows.Forms.DataGridView();
            this.dgvItems = new System.Windows.Forms.DataGridView();
            this.menuStrip1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvContracts)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvItems)).BeginInit();
            this.SuspendLayout();

            // menuStrip1
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
                this.addContractToolStripMenuItem,
                this.editContractToolStripMenuItem,
                this.addPaymentToolStripMenuItem});
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Size = new System.Drawing.Size(800, 24);

            // addContractToolStripMenuItem
            this.addContractToolStripMenuItem.Text = "Добавить договор";
            this.addContractToolStripMenuItem.Click += new System.EventHandler(this.addContractToolStripMenuItem_Click);

            // editContractToolStripMenuItem
            this.editContractToolStripMenuItem.Text = "Изменить договор";
            this.editContractToolStripMenuItem.Click += new System.EventHandler(this.editContractToolStripMenuItem_Click);

            // addPaymentToolStripMenuItem
            this.addPaymentToolStripMenuItem.Text = "Внести оплату";
            this.addPaymentToolStripMenuItem.Click += new System.EventHandler(this.addPaymentToolStripMenuItem_Click);

            // labelContracts
            this.labelContracts.AutoSize = true;
            this.labelContracts.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold);
            this.labelContracts.Location = new System.Drawing.Point(12, 35);
            this.labelContracts.Text = "ДОГОВОРЫ";

            // dgvContracts
            this.dgvContracts.Location = new System.Drawing.Point(12, 55);
            this.dgvContracts.Size = new System.Drawing.Size(776, 150);
            this.dgvContracts.ReadOnly = true;
            this.dgvContracts.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvContracts.MultiSelect = false;
            this.dgvContracts.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvContracts_CellClick);

            // labelItems
            this.labelItems.AutoSize = true;
            this.labelItems.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold);
            this.labelItems.Location = new System.Drawing.Point(12, 215);
            this.labelItems.Text = "СОДЕРЖИМОЕ ДОГОВОРА";

            // dgvItems
            this.dgvItems.Location = new System.Drawing.Point(12, 240);
            this.dgvItems.Size = new System.Drawing.Size(776, 198);
            this.dgvItems.ReadOnly = true;

            // FormContracts
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.dgvItems);
            this.Controls.Add(this.labelItems);
            this.Controls.Add(this.dgvContracts);
            this.Controls.Add(this.labelContracts);
            this.Controls.Add(this.menuStrip1);
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Управление договорами";
            this.menuStrip1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvContracts)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvItems)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem addContractToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem editContractToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem addPaymentToolStripMenuItem;
        private System.Windows.Forms.Label labelContracts;
        private System.Windows.Forms.Label labelItems;
        private System.Windows.Forms.DataGridView dgvContracts;
        private System.Windows.Forms.DataGridView dgvItems;
    }
}