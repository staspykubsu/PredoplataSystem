namespace PredoplataSystem
{
    partial class FormContractEdit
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
            this.labelClient = new System.Windows.Forms.Label();
            this.labelDate = new System.Windows.Forms.Label();
            this.labelStatus = new System.Windows.Forms.Label();
            this.cmbClient = new System.Windows.Forms.ComboBox();
            this.dtpDate = new System.Windows.Forms.DateTimePicker();
            this.cmbStatus = new System.Windows.Forms.ComboBox();
            this.groupBoxProduct = new System.Windows.Forms.GroupBox();
            this.labelProduct = new System.Windows.Forms.Label();
            this.labelQty = new System.Windows.Forms.Label();
            this.labelPrice = new System.Windows.Forms.Label();
            this.cmbProduct = new System.Windows.Forms.ComboBox();
            this.nudQuantity = new System.Windows.Forms.NumericUpDown();
            this.nudPrice = new System.Windows.Forms.NumericUpDown();
            this.btnAddProduct = new System.Windows.Forms.Button();
            this.dgvItems = new System.Windows.Forms.DataGridView();
            this.lblTotal = new System.Windows.Forms.Label();
            this.btnSave = new System.Windows.Forms.Button();
            this.btnCancel = new System.Windows.Forms.Button();
            this.groupBoxProduct.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudQuantity)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudPrice)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvItems)).BeginInit();
            this.SuspendLayout();

            // labelClient
            this.labelClient.AutoSize = true;
            this.labelClient.Location = new System.Drawing.Point(20, 20);
            this.labelClient.Text = "Клиент";

            // cmbClient
            this.cmbClient.Location = new System.Drawing.Point(20, 40);
            this.cmbClient.Size = new System.Drawing.Size(250, 21);

            // labelDate
            this.labelDate.AutoSize = true;
            this.labelDate.Location = new System.Drawing.Point(300, 20);
            this.labelDate.Text = "Дата";

            // dtpDate
            this.dtpDate.Location = new System.Drawing.Point(300, 40);
            this.dtpDate.Size = new System.Drawing.Size(180, 20);

            // labelStatus
            this.labelStatus.AutoSize = true;
            this.labelStatus.Location = new System.Drawing.Point(520, 20);
            this.labelStatus.Text = "Статус";

            // cmbStatus
            this.cmbStatus.Location = new System.Drawing.Point(520, 40);
            this.cmbStatus.Size = new System.Drawing.Size(150, 21);

            // groupBoxProduct
            this.groupBoxProduct.Controls.Add(this.labelProduct);
            this.groupBoxProduct.Controls.Add(this.cmbProduct);
            this.groupBoxProduct.Controls.Add(this.labelQty);
            this.groupBoxProduct.Controls.Add(this.nudQuantity);
            this.groupBoxProduct.Controls.Add(this.labelPrice);
            this.groupBoxProduct.Controls.Add(this.nudPrice);
            this.groupBoxProduct.Controls.Add(this.btnAddProduct);
            this.groupBoxProduct.Location = new System.Drawing.Point(20, 80);
            this.groupBoxProduct.Size = new System.Drawing.Size(650, 60);
            this.groupBoxProduct.Text = "Добавить товар";

            // labelProduct
            this.labelProduct.AutoSize = true;
            this.labelProduct.Location = new System.Drawing.Point(10, 25);
            this.labelProduct.Text = "Товар:";

            // cmbProduct
            this.cmbProduct.Location = new System.Drawing.Point(60, 22);
            this.cmbProduct.Size = new System.Drawing.Size(200, 21);

            // labelQty
            this.labelQty.AutoSize = true;
            this.labelQty.Location = new System.Drawing.Point(270, 25);
            this.labelQty.Text = "Кол-во:";

            // nudQuantity
            this.nudQuantity.Location = new System.Drawing.Point(320, 22);
            this.nudQuantity.Size = new System.Drawing.Size(70, 20);

            // labelPrice
            this.labelPrice.AutoSize = true;
            this.labelPrice.Location = new System.Drawing.Point(400, 25);
            this.labelPrice.Text = "Цена:";

            // nudPrice
            this.nudPrice.Location = new System.Drawing.Point(440, 22);
            this.nudPrice.Size = new System.Drawing.Size(80, 20);
            this.nudPrice.DecimalPlaces = 2;
            this.nudPrice.Maximum = 9999999;

            // btnAddProduct
            this.btnAddProduct.Location = new System.Drawing.Point(540, 20);
            this.btnAddProduct.Size = new System.Drawing.Size(100, 25);
            this.btnAddProduct.Text = "Добавить";
            this.btnAddProduct.Click += new System.EventHandler(this.btnAddProduct_Click);

            // dgvItems
            this.dgvItems.Location = new System.Drawing.Point(20, 160);
            this.dgvItems.Size = new System.Drawing.Size(650, 200);

            // lblTotal
            this.lblTotal.AutoSize = true;
            this.lblTotal.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold);
            this.lblTotal.Location = new System.Drawing.Point(20, 375);

            // btnSave
            this.btnSave.Location = new System.Drawing.Point(480, 395);
            this.btnSave.Size = new System.Drawing.Size(90, 25);
            this.btnSave.Text = "Сохранить";
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);

            // btnCancel
            this.btnCancel.Location = new System.Drawing.Point(580, 395);
            this.btnCancel.Size = new System.Drawing.Size(90, 25);
            this.btnCancel.Text = "Отмена";
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);

            // FormContractEdit
            this.ClientSize = new System.Drawing.Size(700, 440);
            this.Controls.Add(this.labelClient);
            this.Controls.Add(this.cmbClient);
            this.Controls.Add(this.labelDate);
            this.Controls.Add(this.dtpDate);
            this.Controls.Add(this.labelStatus);
            this.Controls.Add(this.cmbStatus);
            this.Controls.Add(this.groupBoxProduct);
            this.Controls.Add(this.dgvItems);
            this.Controls.Add(this.lblTotal);
            this.Controls.Add(this.btnSave);
            this.Controls.Add(this.btnCancel);
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.groupBoxProduct.ResumeLayout(false);
            this.groupBoxProduct.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudQuantity)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudPrice)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvItems)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private System.Windows.Forms.Label labelClient;
        private System.Windows.Forms.Label labelDate;
        private System.Windows.Forms.Label labelStatus;
        private System.Windows.Forms.ComboBox cmbClient;
        private System.Windows.Forms.DateTimePicker dtpDate;
        private System.Windows.Forms.ComboBox cmbStatus;
        private System.Windows.Forms.GroupBox groupBoxProduct;
        private System.Windows.Forms.Label labelProduct;
        private System.Windows.Forms.Label labelQty;
        private System.Windows.Forms.Label labelPrice;
        private System.Windows.Forms.ComboBox cmbProduct;
        private System.Windows.Forms.NumericUpDown nudQuantity;
        private System.Windows.Forms.NumericUpDown nudPrice;
        private System.Windows.Forms.Button btnAddProduct;
        private System.Windows.Forms.DataGridView dgvItems;
        private System.Windows.Forms.Label lblTotal;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Button btnCancel;
    }
}