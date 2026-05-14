namespace TechStoreApp
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.TabControl tabControl1;
        private System.Windows.Forms.TabPage tabPageInvoices, tabPageSuppliers, tabPageProducts;
        private System.Windows.Forms.DataGridView dgvInvoices, dgvItems, dgvSuppliers, dgvProducts;
        private System.Windows.Forms.ToolStrip tsInvoices, tsItems, tsSuppliers, tsProducts;
        private System.Windows.Forms.ToolStripButton btnAdd, btnDelete, btnExportExcel, btnAddItem, btnExportWord, btnAddSupplier, btnDeleteSupplier, btnAddProduct, btnDeleteProduct;
        private System.Windows.Forms.SplitContainer splitContainer1;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.tabControl1 = new System.Windows.Forms.TabControl();
            this.tabPageInvoices = new System.Windows.Forms.TabPage();
            this.tabPageSuppliers = new System.Windows.Forms.TabPage();
            this.tabPageProducts = new System.Windows.Forms.TabPage();
            this.dgvInvoices = new System.Windows.Forms.DataGridView();
            this.dgvItems = new System.Windows.Forms.DataGridView();
            this.dgvSuppliers = new System.Windows.Forms.DataGridView();
            this.dgvProducts = new System.Windows.Forms.DataGridView();
            this.tsInvoices = new System.Windows.Forms.ToolStrip();
            this.tsItems = new System.Windows.Forms.ToolStrip();
            this.tsSuppliers = new System.Windows.Forms.ToolStrip();
            this.tsProducts = new System.Windows.Forms.ToolStrip();
            this.btnAdd = new System.Windows.Forms.ToolStripButton();
            this.btnDelete = new System.Windows.Forms.ToolStripButton();
            this.btnExportExcel = new System.Windows.Forms.ToolStripButton();
            this.btnAddItem = new System.Windows.Forms.ToolStripButton();
            this.btnExportWord = new System.Windows.Forms.ToolStripButton();
            this.btnAddSupplier = new System.Windows.Forms.ToolStripButton();
            this.btnDeleteSupplier = new System.Windows.Forms.ToolStripButton();
            this.btnAddProduct = new System.Windows.Forms.ToolStripButton();
            this.btnDeleteProduct = new System.Windows.Forms.ToolStripButton();
            this.splitContainer1 = new System.Windows.Forms.SplitContainer();

            this.tabControl1.SuspendLayout();
            this.tabPageInvoices.SuspendLayout();
            this.tabPageSuppliers.SuspendLayout();
            this.tabPageProducts.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer1)).BeginInit();
            this.splitContainer1.Panel1.SuspendLayout();
            this.splitContainer1.Panel2.SuspendLayout();
            this.splitContainer1.SuspendLayout();
            this.SuspendLayout();

            this.tabControl1.Controls.Add(this.tabPageInvoices);
            this.tabControl1.Controls.Add(this.tabPageSuppliers);
            this.tabControl1.Controls.Add(this.tabPageProducts);
            this.tabControl1.Dock = System.Windows.Forms.DockStyle.Fill;

            // Накладные
            this.splitContainer1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitContainer1.Orientation = System.Windows.Forms.Orientation.Horizontal;
            this.splitContainer1.SplitterDistance = 250;
            this.splitContainer1.Panel1.Controls.Add(this.dgvInvoices);
            this.splitContainer1.Panel1.Controls.Add(this.tsInvoices);
            this.splitContainer1.Panel2.Controls.Add(this.dgvItems);
            this.splitContainer1.Panel2.Controls.Add(this.tsItems);

            this.tsInvoices.Items.AddRange(new System.Windows.Forms.ToolStripItem[] { this.btnAdd, this.btnDelete, this.btnExportExcel });
            this.tsItems.Items.AddRange(new System.Windows.Forms.ToolStripItem[] { this.btnAddItem, this.btnExportWord });

            this.btnAdd.Text = "➕ Новая накладная";
            this.btnDelete.Text = "❌ Удалить накладную";
            this.btnExportExcel.Text = "📊 Отчет Excel";
            this.btnAddItem.Text = "📦 Добавить товар";
            this.btnExportWord.Text = "📝 Скачать Word";

            this.tabPageInvoices.Controls.Add(this.splitContainer1);
            this.tabPageInvoices.Text = "Документы";

            // Поставщики
            this.tsSuppliers.Items.AddRange(new System.Windows.Forms.ToolStripItem[] { this.btnAddSupplier, this.btnDeleteSupplier });
            this.btnAddSupplier.Text = "👤 Добавить поставщика";
            this.btnDeleteSupplier.Text = "🗑 Удалить";
            this.tabPageSuppliers.Controls.Add(this.dgvSuppliers);
            this.tabPageSuppliers.Controls.Add(this.tsSuppliers);
            this.tabPageSuppliers.Text = "Контрагенты";

            // Товары
            this.tsProducts.Items.AddRange(new System.Windows.Forms.ToolStripItem[] { this.btnAddProduct, this.btnDeleteProduct });
            this.btnAddProduct.Text = "📺 Регистрация техники";
            this.btnDeleteProduct.Text = "🗑 Удалить";
            this.tabPageProducts.Controls.Add(this.dgvProducts);
            this.tabPageProducts.Controls.Add(this.tsProducts);
            this.tabPageProducts.Text = "Склад";

            foreach (var dgv in new[] { dgvInvoices, dgvItems, dgvSuppliers, dgvProducts })
            {
                dgv.Dock = System.Windows.Forms.DockStyle.Fill;
                dgv.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
                dgv.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
                dgv.AllowUserToAddRows = false;
                dgv.ReadOnly = true;
            }

            this.ClientSize = new System.Drawing.Size(1000, 650);
            this.Controls.Add(this.tabControl1);
            this.Name = "Form1";
            this.Text = "TechStore Management System";

            this.tabControl1.ResumeLayout(false);
            this.tabPageInvoices.ResumeLayout(false);
            this.tabPageSuppliers.ResumeLayout(false);
            this.tabPageSuppliers.PerformLayout();
            this.tabPageProducts.ResumeLayout(false);
            this.tabPageProducts.PerformLayout();
            this.splitContainer1.Panel1.ResumeLayout(false);
            this.splitContainer1.Panel1.PerformLayout();
            this.splitContainer1.Panel2.ResumeLayout(false);
            this.splitContainer1.Panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer1)).EndInit();
            this.splitContainer1.ResumeLayout(false);
            this.ResumeLayout(false);
        }
    }
}