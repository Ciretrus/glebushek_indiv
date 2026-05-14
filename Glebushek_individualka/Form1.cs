using System;
using System.Data;
using System.Windows.Forms;
using System.IO;
using Npgsql;
using NPOI.XWPF.UserModel;
using NPOI.XSSF.UserModel;

namespace TechStoreApp
{
    public partial class Form1 : Form
    {
        // ПОМЕНЯЙ ПАРОЛЬ НА СВОЙ!
        private string connString = "Host=localhost;Username=postgres;Password=1234;Database=glebushek";
        private NpgsqlConnection conn;

        public Form1()
        {
            InitializeComponent();
            conn = new NpgsqlConnection(connString);

            // События Накладных
            this.btnAdd.Click += btnAddInvoice_Click;
            this.btnDelete.Click += btnDeleteInvoice_Click;
            this.btnExportExcel.Click += btnExportExcel_Click;
            this.btnAddItem.Click += btnAddItem_Click;
            this.btnExportWord.Click += btnExportWord_Click;
            this.dgvInvoices.SelectionChanged += dgvInvoices_SelectionChanged;

            // События Справочников
            this.btnAddSupplier.Click += btnAddSupplier_Click;
            this.btnDeleteSupplier.Click += (s, e) => DeleteRow(dgvSuppliers, "Suppliers", "supplier_id");
            this.btnAddProduct.Click += btnAddProduct_Click;
            this.btnDeleteProduct.Click += (s, e) => DeleteRow(dgvProducts, "Products", "product_id");

            this.tabControl1.SelectedIndexChanged += (s, e) => RefreshData();
        }

        private void Form1_Load(object sender, EventArgs e) => RefreshData();

        private void RefreshData()
        {
            if (tabControl1.SelectedIndex == 0) LoadInvoices();
            else if (tabControl1.SelectedIndex == 1) LoadSuppliers();
            else if (tabControl1.SelectedIndex == 2) LoadProducts();
        }

        #region База данных (Загрузка)
        private void LoadInvoices() => FillGrid(dgvInvoices, "SELECT i.invoice_id as \"Номер\", s.name as \"Поставщик\", i.invoice_date as \"Дата\", i.total_amount as \"Сумма\" FROM Invoices i JOIN Suppliers s ON i.supplier_id = s.supplier_id ORDER BY i.invoice_id DESC");

        private void LoadSuppliers() => FillGrid(dgvSuppliers, "SELECT supplier_id as \"ID\", name as \"Компания\" FROM Suppliers");

        private void LoadProducts() => FillGrid(dgvProducts, "SELECT product_id as \"ID\", name as \"Модель\", stock_quantity as \"Остаток\", sale_price as \"Цена (+15%)\" FROM Products");

        private void LoadInvoiceItems(int id) => FillGrid(dgvItems, $"SELECT p.name as \"Товар\", ii.quantity as \"Кол-во\", ii.purchase_price as \"Цена зак.\" FROM Invoice_Items ii JOIN Products p ON ii.product_id = p.product_id WHERE ii.invoice_id = {id}");

        private void FillGrid(DataGridView g, string sql)
        {
            try
            {
                if (conn.State == ConnectionState.Closed) conn.Open();
                NpgsqlDataAdapter da = new NpgsqlDataAdapter(sql, conn);
                DataTable dt = new DataTable();
                da.Fill(dt);
                g.DataSource = dt;
            }
            catch (Exception ex) { MessageBox.Show("Ошибка: " + ex.Message); }
            finally { conn.Close(); }
        }
        #endregion

        #region Логика кнопок
        private void dgvInvoices_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvInvoices.SelectedRows.Count > 0)
            {
                var val = dgvInvoices.SelectedRows[0].Cells["Номер"].Value;
                if (val != null && val != DBNull.Value) LoadInvoiceItems(Convert.ToInt32(val));
            }
        }

        private void btnAddInvoice_Click(object sender, EventArgs e)
        {
            Form2 f = new Form2();
            if (f.ShowDialog() == DialogResult.OK)
            {
                ExecuteNonQuery($"INSERT INTO Invoices (supplier_id, invoice_date, total_amount) VALUES ({(int)f.cmbSuppliers.SelectedValue}, '{f.dtpDate.Value:yyyy-MM-dd}', 0)");
                LoadInvoices();
            }
        }

        private void btnAddItem_Click(object sender, EventArgs e)
        {
            if (dgvInvoices.SelectedRows.Count == 0) return;
            int invId = Convert.ToInt32(dgvInvoices.SelectedRows[0].Cells["Номер"].Value);
            Form3 f = new Form3();
            if (f.ShowDialog() == DialogResult.OK)
            {
                decimal price = f.numPrice.Value;
                int pId = (int)f.cmbProducts.SelectedValue;
                int qty = (int)f.numQuantity.Value;

                ExecuteNonQuery($"INSERT INTO Invoice_Items (invoice_id, product_id, quantity, purchase_price) VALUES ({invId}, {pId}, {qty}, {price.ToString().Replace(',', '.')})");
                ExecuteNonQuery($"UPDATE Products SET sale_price = {(price * 1.15m).ToString().Replace(',', '.')}, stock_quantity = stock_quantity + {qty} WHERE product_id = {pId}");
                ExecuteNonQuery($"UPDATE Invoices SET total_amount = total_amount + {(price * qty).ToString().Replace(',', '.')} WHERE invoice_id = {invId}");

                LoadInvoices(); LoadInvoiceItems(invId);
            }
        }

        private void btnDeleteInvoice_Click(object sender, EventArgs e)
        {
            if (dgvInvoices.SelectedRows.Count > 0)
            {
                if (MessageBox.Show("Удалить накладную? Это также удалит все записи о товарах в ней.", "Внимание", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
                {
                    int id = Convert.ToInt32(dgvInvoices.SelectedRows[0].Cells["Номер"].Value);
                    ExecuteNonQuery($"DELETE FROM Invoices WHERE invoice_id = {id}");
                    LoadInvoices();
                    dgvItems.DataSource = null;
                }
            }
        }

        private void btnAddSupplier_Click(object sender, EventArgs e)
        {
            string n = Microsoft.VisualBasic.Interaction.InputBox("Название поставщика:", "Новая запись");
            if (!string.IsNullOrEmpty(n)) { ExecuteNonQuery($"INSERT INTO Suppliers (name) VALUES ('{n}')"); LoadSuppliers(); }
        }

        private void btnAddProduct_Click(object sender, EventArgs e)
        {
            string n = Microsoft.VisualBasic.Interaction.InputBox("Название товара:", "Новая запись");
            if (!string.IsNullOrEmpty(n)) { ExecuteNonQuery($"INSERT INTO Products (name, stock_quantity, sale_price) VALUES ('{n}', 0, 0)"); LoadProducts(); }
        }

        private void DeleteRow(DataGridView g, string table, string pk)
        {
            if (g.SelectedRows.Count > 0)
            {
                int id = Convert.ToInt32(g.SelectedRows[0].Cells[0].Value);
                ExecuteNonQuery($"DELETE FROM {table} WHERE {pk} = {id}");
                RefreshData();
            }
        }
        #endregion

        #region Экспорт
        private void btnExportWord_Click(object sender, EventArgs e)
        {
            if (dgvInvoices.SelectedRows.Count == 0) return;
            try
            {
                XWPFDocument doc = new XWPFDocument();
                var p = doc.CreateParagraph();
                var r = p.CreateRun();
                r.IsBold = true;
                r.FontSize = 14;
                r.SetText("НАКЛАДНАЯ №" + dgvInvoices.SelectedRows[0].Cells["Номер"].Value);

                // Создаем таблицу в Word: (строк = товары + 1 заголовок, колонок = 3)
                XWPFTable table = doc.CreateTable(dgvItems.Rows.Count + 1, 3);
                table.GetRow(0).GetCell(0).SetText("Товар");
                table.GetRow(0).GetCell(1).SetText("Кол-во");
                table.GetRow(0).GetCell(2).SetText("Цена зак.");

                for (int i = 0; i < dgvItems.Rows.Count; i++)
                {
                    table.GetRow(i + 1).GetCell(0).SetText(dgvItems.Rows[i].Cells["Товар"].Value.ToString());
                    table.GetRow(i + 1).GetCell(1).SetText(dgvItems.Rows[i].Cells["Кол-во"].Value.ToString());
                    table.GetRow(i + 1).GetCell(2).SetText(dgvItems.Rows[i].Cells["Цена зак."].Value.ToString());
                }

                using (var fs = new FileStream("Накладная.docx", FileMode.Create)) doc.Write(fs);
                MessageBox.Show("Накладная успешно сохранена в Word!");
            }
            catch (Exception ex) { MessageBox.Show("Ошибка Word: " + ex.Message); }
        }

        private void btnExportExcel_Click(object sender, EventArgs e)
        {
            try
            {
                NPOI.SS.UserModel.IWorkbook wb = new NPOI.XSSF.UserModel.XSSFWorkbook();
                NPOI.SS.UserModel.ISheet s = wb.CreateSheet("Отчет по складу");
                if (conn.State == ConnectionState.Closed) conn.Open();
                var cmd = new NpgsqlCommand("SELECT name, stock_quantity, sale_price FROM Products", conn);
                using (var reader = cmd.ExecuteReader())
                {
                    int i = 0;
                    while (reader.Read())
                    {
                        var row = s.CreateRow(i++);
                        row.CreateCell(0).SetCellValue(reader["name"].ToString());
                        row.CreateCell(1).SetCellValue(Convert.ToDouble(reader["stock_quantity"]));
                        row.CreateCell(2).SetCellValue(Convert.ToDouble(reader["sale_price"]));
                    }
                }
                using (var fs = new FileStream("Склад_Остатки.xlsx", FileMode.Create)) wb.Write(fs);
                MessageBox.Show("Excel отчет сформирован!");
            }
            catch (Exception ex) { MessageBox.Show(ex.Message); }
            finally { conn.Close(); }
        }
        #endregion

        private void ExecuteNonQuery(string sql)
        {
            try { if (conn.State == ConnectionState.Closed) conn.Open(); new NpgsqlCommand(sql, conn).ExecuteNonQuery(); }
            catch (Exception ex) { MessageBox.Show("Ошибка выполнения: " + ex.Message); }
            finally { conn.Close(); }
        }
    }
}