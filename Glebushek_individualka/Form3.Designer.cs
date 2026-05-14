namespace TechStoreApp
{
    partial class Form3
    {
        private System.ComponentModel.IContainer components = null;

        public System.Windows.Forms.ComboBox cmbProducts;
        public System.Windows.Forms.NumericUpDown numQuantity;
        public System.Windows.Forms.NumericUpDown numPrice;
        public System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Label lblProd;
        private System.Windows.Forms.Label lblQty;
        private System.Windows.Forms.Label lblPrice;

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
            this.cmbProducts = new System.Windows.Forms.ComboBox();
            this.numQuantity = new System.Windows.Forms.NumericUpDown();
            this.numPrice = new System.Windows.Forms.NumericUpDown();
            this.btnSave = new System.Windows.Forms.Button();
            this.lblProd = new System.Windows.Forms.Label();
            this.lblQty = new System.Windows.Forms.Label();
            this.lblPrice = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.numQuantity)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numPrice)).BeginInit();
            this.SuspendLayout();

            // lblProd
            this.lblProd.Text = "Выберите товар:";
            this.lblProd.Location = new System.Drawing.Point(12, 10);

            // cmbProducts
            this.cmbProducts.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbProducts.Location = new System.Drawing.Point(12, 26);
            this.cmbProducts.Size = new System.Drawing.Size(260, 21);

            // lblQty
            this.lblQty.Text = "Количество:";
            this.lblQty.Location = new System.Drawing.Point(12, 60);

            // numQuantity
            this.numQuantity.Location = new System.Drawing.Point(12, 76);
            this.numQuantity.Maximum = new decimal(new int[] { 10000, 0, 0, 0 });

            // lblPrice
            this.lblPrice.Text = "Цена закупки за ед.:";
            this.lblPrice.Location = new System.Drawing.Point(140, 60);

            // numPrice
            this.numPrice.Location = new System.Drawing.Point(140, 76);
            this.numPrice.Maximum = new decimal(new int[] { 1000000, 0, 0, 0 });

            // btnSave
            this.btnSave.DialogResult = System.Windows.Forms.DialogResult.OK;
            this.btnSave.Text = "Добавить в чек";
            this.btnSave.Location = new System.Drawing.Point(170, 115);
            this.btnSave.Size = new System.Drawing.Size(100, 30);

            // Form3
            this.ClientSize = new System.Drawing.Size(284, 160);
            this.Controls.AddRange(new System.Windows.Forms.Control[] {
                this.lblProd, this.cmbProducts, this.lblQty, this.numQuantity, this.lblPrice, this.numPrice, this.btnSave
            });
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Добавление товара";
            ((System.ComponentModel.ISupportInitialize)(this.numQuantity)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numPrice)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}