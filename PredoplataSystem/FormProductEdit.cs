using Npgsql;
using System;
using System.Windows.Forms;

namespace PredoplataSystem
{
    public partial class FormProductEdit : Form
    {
        private int productId;
        private NpgsqlConnection connection;

        public FormProductEdit(NpgsqlConnection con, int productId)
        {
            InitializeComponent();
            this.connection = con;
            this.productId = productId;

            if (productId != -1)
            {
                this.Text = "Изменить товар";
                LoadProductData();
            }
            else
            {
                this.Text = "Добавить товар";
            }
        }

        private void LoadProductData()
        {
            string sql = "SELECT name, unit, price FROM products WHERE id = @id";
            NpgsqlCommand cmd = new NpgsqlCommand(sql, connection);
            cmd.Parameters.AddWithValue("@id", productId);
            NpgsqlDataReader reader = cmd.ExecuteReader();
            if (reader.Read())
            {
                tbName.Text = reader["name"].ToString();
                tbUnit.Text = reader["unit"].ToString();
                nudPrice.Value = Convert.ToDecimal(reader["price"]);
            }
            reader.Close();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(tbName.Text))
            {
                MessageBox.Show("Введите наименование товара!");
                return;
            }

            try
            {
                string sql;
                if (productId == -1)
                    sql = "INSERT INTO products (name, unit, price) VALUES (@name, @unit, @price)";
                else
                    sql = "UPDATE products SET name=@name, unit=@unit, price=@price WHERE id=@id";

                NpgsqlCommand cmd = new NpgsqlCommand(sql, connection);
                cmd.Parameters.AddWithValue("@name", tbName.Text);
                cmd.Parameters.AddWithValue("@unit", tbUnit.Text);
                cmd.Parameters.AddWithValue("@price", nudPrice.Value);
                if (productId != -1) cmd.Parameters.AddWithValue("@id", productId);
                cmd.ExecuteNonQuery();

                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка: " + ex.Message);
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }
    }
}