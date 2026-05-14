namespace TechStoreApp
{
    partial class Form2
    {
        private System.ComponentModel.IContainer components = null;

        public System.Windows.Forms.ComboBox cmbSuppliers;
        public System.Windows.Forms.DateTimePicker dtpDate;
        public System.Windows.Forms.Button btnSave;
        public System.Windows.Forms.Button btnCancel;
        private System.Windows.Forms.Label lblSupp;
        private System.Windows.Forms.Label lblDate;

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
            this.cmbSuppliers = new System.Windows.Forms.ComboBox();
            this.dtpDate = new System.Windows.Forms.DateTimePicker();
            this.btnSave = new System.Windows.Forms.Button();
            this.btnCancel = new System.Windows.Forms.Button();
            this.lblSupp = new System.Windows.Forms.Label();
            this.lblDate = new System.Windows.Forms.Label();
            this.SuspendLayout();

            // lblSupp
            this.lblSupp.AutoSize = true;
            this.lblSupp.Location = new System.Drawing.Point(12, 15);
            this.lblSupp.Text = "Поставщик:";

            // cmbSuppliers
            this.cmbSuppliers.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbSuppliers.FormattingEnabled = true;
            this.cmbSuppliers.Location = new System.Drawing.Point(12, 31);
            this.cmbSuppliers.Size = new System.Drawing.Size(260, 21);

            // lblDate
            this.lblDate.AutoSize = true;
            this.lblDate.Location = new System.Drawing.Point(12, 65);
            this.lblDate.Text = "Дата накладной:";

            // dtpDate
            this.dtpDate.Location = new System.Drawing.Point(12, 81);
            this.dtpDate.Size = new System.Drawing.Size(260, 20);

            // btnSave
            this.btnSave.DialogResult = System.Windows.Forms.DialogResult.OK;
            this.btnSave.Location = new System.Drawing.Point(116, 120);
            this.btnSave.Size = new System.Drawing.Size(75, 23);
            this.btnSave.Text = "Сохранить";

            // btnCancel
            this.btnCancel.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnCancel.Location = new System.Drawing.Point(197, 120);
            this.btnCancel.Size = new System.Drawing.Size(75, 23);
            this.btnCancel.Text = "Отмена";

            // Form2
            this.ClientSize = new System.Drawing.Size(284, 161);
            this.Controls.Add(this.lblDate);
            this.Controls.Add(this.lblSupp);
            this.Controls.Add(this.btnCancel);
            this.Controls.Add(this.btnSave);
            this.Controls.Add(this.dtpDate);
            this.Controls.Add(this.cmbSuppliers);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "Form2";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Накладная";
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}