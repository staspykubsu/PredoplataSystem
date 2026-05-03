namespace PredoplataSystem
{
    partial class FormPaymentEdit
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
            this.lblInfo = new System.Windows.Forms.Label();
            this.labelDate = new System.Windows.Forms.Label();
            this.labelAmount = new System.Windows.Forms.Label();
            this.labelType = new System.Windows.Forms.Label();
            this.dtpDate = new System.Windows.Forms.DateTimePicker();
            this.nudAmount = new System.Windows.Forms.NumericUpDown();
            this.cmbPaymentType = new System.Windows.Forms.ComboBox();
            this.btnSave = new System.Windows.Forms.Button();
            this.btnCancel = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.nudAmount)).BeginInit();
            this.SuspendLayout();

            // lblInfo
            this.lblInfo.Location = new System.Drawing.Point(20, 20);
            this.lblInfo.Size = new System.Drawing.Size(300, 100);
            this.lblInfo.Text = "Информация о договоре";

            // labelDate
            this.labelDate.AutoSize = true;
            this.labelDate.Location = new System.Drawing.Point(20, 130);
            this.labelDate.Text = "Дата оплаты";

            // dtpDate
            this.dtpDate.Location = new System.Drawing.Point(20, 150);
            this.dtpDate.Size = new System.Drawing.Size(200, 20);

            // labelType
            this.labelType.AutoSize = true;
            this.labelType.Location = new System.Drawing.Point(20, 180);
            this.labelType.Text = "Тип оплаты";

            // cmbPaymentType
            this.cmbPaymentType.Location = new System.Drawing.Point(20, 200);
            this.cmbPaymentType.Size = new System.Drawing.Size(200, 21);
            this.cmbPaymentType.Items.AddRange(new object[] { "Наличные", "Безналичные" });
            this.cmbPaymentType.SelectedIndex = 0;

            // labelAmount
            this.labelAmount.AutoSize = true;
            this.labelAmount.Location = new System.Drawing.Point(20, 230);
            this.labelAmount.Text = "Сумма";

            // nudAmount
            this.nudAmount.Location = new System.Drawing.Point(20, 250);
            this.nudAmount.Size = new System.Drawing.Size(200, 20);
            this.nudAmount.DecimalPlaces = 2;
            this.nudAmount.Maximum = 999999999;

            // btnSave
            this.btnSave.Location = new System.Drawing.Point(20, 295);
            this.btnSave.Size = new System.Drawing.Size(90, 25);
            this.btnSave.Text = "Сохранить";
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);

            // btnCancel
            this.btnCancel.Location = new System.Drawing.Point(130, 295);
            this.btnCancel.Size = new System.Drawing.Size(90, 25);
            this.btnCancel.Text = "Отмена";
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);

            // FormPaymentEdit
            this.ClientSize = new System.Drawing.Size(250, 340);
            this.Controls.Add(this.lblInfo);
            this.Controls.Add(this.labelDate);
            this.Controls.Add(this.dtpDate);
            this.Controls.Add(this.labelType);
            this.Controls.Add(this.cmbPaymentType);
            this.Controls.Add(this.labelAmount);
            this.Controls.Add(this.nudAmount);
            this.Controls.Add(this.btnSave);
            this.Controls.Add(this.btnCancel);
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Внесение оплаты";
            ((System.ComponentModel.ISupportInitialize)(this.nudAmount)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private System.Windows.Forms.Label lblInfo;
        private System.Windows.Forms.Label labelDate;
        private System.Windows.Forms.Label labelAmount;
        private System.Windows.Forms.Label labelType;
        private System.Windows.Forms.DateTimePicker dtpDate;
        private System.Windows.Forms.NumericUpDown nudAmount;
        private System.Windows.Forms.ComboBox cmbPaymentType;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Button btnCancel;
    }
}