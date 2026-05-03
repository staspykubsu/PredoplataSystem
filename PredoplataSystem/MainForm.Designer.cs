namespace PredoplataSystem
{
    partial class MainForm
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
            this.btnClients = new System.Windows.Forms.Button();
            this.btnProducts = new System.Windows.Forms.Button();
            this.btnContracts = new System.Windows.Forms.Button();
            this.btnPayments = new System.Windows.Forms.Button();
            this.btnReportDelivery = new System.Windows.Forms.Button();
            this.btnReportRatio = new System.Windows.Forms.Button();
            this.labelTitle = new System.Windows.Forms.Label();
            this.SuspendLayout();

            // btnClients
            this.btnClients.Location = new System.Drawing.Point(175, 100);
            this.btnClients.Name = "btnClients";
            this.btnClients.Size = new System.Drawing.Size(250, 40);
            this.btnClients.TabIndex = 0;
            this.btnClients.Text = "Клиенты";
            this.btnClients.UseVisualStyleBackColor = true;
            this.btnClients.Click += new System.EventHandler(this.btnClients_Click);

            // btnProducts
            this.btnProducts.Location = new System.Drawing.Point(175, 150);
            this.btnProducts.Name = "btnProducts";
            this.btnProducts.Size = new System.Drawing.Size(250, 40);
            this.btnProducts.TabIndex = 1;
            this.btnProducts.Text = "Товары";
            this.btnProducts.UseVisualStyleBackColor = true;
            this.btnProducts.Click += new System.EventHandler(this.btnProducts_Click);

            // btnContracts
            this.btnContracts.Location = new System.Drawing.Point(175, 200);
            this.btnContracts.Name = "btnContracts";
            this.btnContracts.Size = new System.Drawing.Size(250, 40);
            this.btnContracts.TabIndex = 2;
            this.btnContracts.Text = "Договоры";
            this.btnContracts.UseVisualStyleBackColor = true;
            this.btnContracts.Click += new System.EventHandler(this.btnContracts_Click);

            // btnPayments
            this.btnPayments.Location = new System.Drawing.Point(175, 250);
            this.btnPayments.Name = "btnPayments";
            this.btnPayments.Size = new System.Drawing.Size(250, 40);
            this.btnPayments.TabIndex = 3;
            this.btnPayments.Text = "Оплаты";
            this.btnPayments.UseVisualStyleBackColor = true;
            this.btnPayments.Click += new System.EventHandler(this.btnPayments_Click);

            // btnReportDelivery
            this.btnReportDelivery.Location = new System.Drawing.Point(175, 310);
            this.btnReportDelivery.Name = "btnReportDelivery";
            this.btnReportDelivery.Size = new System.Drawing.Size(250, 40);
            this.btnReportDelivery.TabIndex = 4;
            this.btnReportDelivery.Text = "Товары к отгрузке";
            this.btnReportDelivery.UseVisualStyleBackColor = true;
            this.btnReportDelivery.Click += new System.EventHandler(this.btnReportDelivery_Click);

            // btnReportRatio
            this.btnReportRatio.Location = new System.Drawing.Point(175, 360);
            this.btnReportRatio.Name = "btnReportRatio";
            this.btnReportRatio.Size = new System.Drawing.Size(250, 40);
            this.btnReportRatio.TabIndex = 5;
            this.btnReportRatio.Text = "Соотношение отгрузок";
            this.btnReportRatio.UseVisualStyleBackColor = true;
            this.btnReportRatio.Click += new System.EventHandler(this.btnReportRatio_Click);

            // labelTitle
            this.labelTitle.AutoSize = true;
            this.labelTitle.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Bold);
            this.labelTitle.Location = new System.Drawing.Point(170, 40);
            this.labelTitle.Name = "labelTitle";
            this.labelTitle.Size = new System.Drawing.Size(260, 24);
            this.labelTitle.TabIndex = 6;
            this.labelTitle.Text = "Учёт предоплаты и отгрузки";

            // MainForm
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(600, 480);
            this.Controls.Add(this.labelTitle);
            this.Controls.Add(this.btnReportRatio);
            this.Controls.Add(this.btnReportDelivery);
            this.Controls.Add(this.btnPayments);
            this.Controls.Add(this.btnContracts);
            this.Controls.Add(this.btnProducts);
            this.Controls.Add(this.btnClients);
            this.Name = "MainForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Главное меню";
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private System.Windows.Forms.Button btnClients;
        private System.Windows.Forms.Button btnProducts;
        private System.Windows.Forms.Button btnContracts;
        private System.Windows.Forms.Button btnPayments;
        private System.Windows.Forms.Button btnReportDelivery;
        private System.Windows.Forms.Button btnReportRatio;
        private System.Windows.Forms.Label labelTitle;
    }
}