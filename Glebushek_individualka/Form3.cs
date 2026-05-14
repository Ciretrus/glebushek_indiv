using System;
using System.Data;
using System.Windows.Forms;
using Npgsql;

namespace TechStoreApp
{
    public partial class Form3 : Form
    {
        private string connString = "Host=localhost;Username=postgres;Password=1234;Database=glebushek";

        public Form3()
        {
            InitializeComponent();
            LoadProducts();
        }

        private void LoadProducts()
        {
            using (NpgsqlConnection conn = new NpgsqlConnection(connString))
            {
                try
                {
                    conn.Open();
                    string sql = "SELECT product_id, name FROM Products";
                    NpgsqlDataAdapter da = new NpgsqlDataAdapter(sql, conn);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    cmbProducts.DataSource = dt;
                    cmbProducts.DisplayMember = "name";
                    cmbProducts.ValueMember = "product_id";
                }
                catch (Exception ex) { MessageBox.Show("Ошибка: " + ex.Message); }
            }
        }
    }
}