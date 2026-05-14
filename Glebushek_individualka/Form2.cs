using System;
using System.Data;
using System.Windows.Forms;
using Npgsql;

namespace TechStoreApp
{
    public partial class Form2 : Form
    {
        private string connString = "Host=localhost;Username=postgres;Password=1234;Database=glebushek";

        public Form2()
        {
            InitializeComponent();
            LoadSuppliers();
        }

        private void LoadSuppliers()
        {
            using (NpgsqlConnection conn = new NpgsqlConnection(connString))
            {
                try
                {
                    conn.Open();
                    string sql = "SELECT supplier_id, name FROM Suppliers";
                    NpgsqlDataAdapter da = new NpgsqlDataAdapter(sql, conn);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    cmbSuppliers.DataSource = dt;
                    cmbSuppliers.DisplayMember = "name";       // Что видит пользователь
                    cmbSuppliers.ValueMember = "supplier_id";  // Что реально сохраняем в БД
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Ошибка загрузки поставщиков: " + ex.Message);
                }
            }
        }
    }
}