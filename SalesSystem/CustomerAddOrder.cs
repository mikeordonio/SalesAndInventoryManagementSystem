using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.Header;

namespace SalesSystem
{
    public partial class CustomerAddOrder : Form
    {
        private int _userId;
        private string _firstName;
        private string _lastName;
        public string ItemList = "";
        public float TotalPrice = 0;
        int qty = 0;

        MySqlConnection con = new MySqlConnection(@"datasource=localhost;port=3306;username=root;password=;database=salesystem;");
        MySqlCommand cm = new MySqlCommand();
        MySqlDataReader dr;
        
        public CustomerAddOrder(int userId, string firstName, string lastName)
        {
            InitializeComponent();
            _userId = userId;
            _firstName = firstName;
            _lastName = lastName;
            LoadProduct();
            lblUser.Text = $"Hello, {_firstName} {_lastName}!";
            UserDetail userDetail = new UserDetail();
           _firstName = userDetail.getUname();
        }
        public void LoadProduct()
        {
            dgvProduct.Rows.Clear();
            cm = new MySqlCommand("SELECT productid, item, instock, price, description, Category FROM items WHERE CONCAT(productid, item, price, description, Category) LIKE '%" + txtSearchProd.Text + "%'", con);
            con.Open();
            dr = cm.ExecuteReader();

            int i = 0;
            while (dr.Read())
            {
                i++;
                dgvProduct.Rows.Add(
                    i,
                    dr["productid"].ToString(),
                    dr["item"].ToString(),
                    dr["instock"].ToString(),
                    Convert.ToDecimal(dr["price"]),
                    dr["description"].ToString(),
                    dr["Category"].ToString()
                );
            }
            dr.Close();
            con.Close();
        }
        private void dgvProduct_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
        public void GetQty()
        {
            cm = new MySqlCommand("SELECT instock FROM items WHERE productid='" + txtPid.Text + "'", con);
            con.Open();
            dr = cm.ExecuteReader();
            while (dr.Read())
            {
                qty = Convert.ToInt32(dr[0].ToString());
            }
            dr.Close();
            con.Close();
        }

        private void UDQty_ValueChanged(object sender, EventArgs e)
        {

            GetQty();
            if (Convert.ToDouble(UDQty.Value) > qty)
            {
                MessageBox.Show("Instock quantity is not enough!", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                UDQty.Value = UDQty.Value - 1;
                return;
            }
            if (Convert.ToDouble(UDQty.Value) > 0)
            {
                double total = Convert.ToDouble(txtPrice.Text) * Convert.ToDouble(UDQty.Value);
                txtTotal.Text = total.ToString("F2");
            }
        }

        private void btnInsert_Click(object sender, EventArgs e)
        {
            try
            {
                if (txtPid.Text == "")
                {
                    MessageBox.Show("Please select a product!", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }
                if (UDQty.Value <= 0)
                {
                    MessageBox.Show("Please input a valid quantity!", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                // Update ItemList and TotalPrice
                ItemList += $"{txtPName.Text} - Qty: {UDQty.Value} - Price: {txtPrice.Text}! {Environment.NewLine}";
                TotalPrice += float.Parse(UDQty.Value.ToString()) * float.Parse(txtPrice.Text);

                // Add the selected product to the Cart (dgvCart)
                dgvCart.Rows.Add(dgvCart.Rows.Count + 1, txtPid.Text, txtPName.Text, UDQty.Value, txtPrice.Text, txtTotal.Text);

                // Clear the input fields for the next product
                txtPid.Clear();
                txtPName.Clear();
                txtPrice.Clear();
                txtTotal.Clear();
                UDQty.Value = 0;

                MessageBox.Show("Product added to cart!", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnCheckout_Click_1(object sender, EventArgs e)
        {
            try
            {
                con.Open();

                // Insert the order into the allorders table
                string query = "INSERT INTO allorders (orderdate, name, details, totalprice) VALUES (@date, @name, @details, @totalprice)";
                MySqlCommand cmd = new MySqlCommand(query, con);
                cmd.Parameters.AddWithValue("@date", DateTime.Now);
                cmd.Parameters.AddWithValue("@name", _firstName);
                cmd.Parameters.AddWithValue("@details", ItemList);
                cmd.Parameters.AddWithValue("@totalprice", TotalPrice);
                cmd.ExecuteNonQuery();

                // Update product quantities in the items table
                foreach (DataGridViewRow row in dgvCart.Rows)
                {
                    if (row.Cells[0].Value != null) // Check if the row is not empty
                    {
                        int productId = Convert.ToInt32(row.Cells[1].Value); // Assuming column 1 holds the product ID
                        int quantitySold = Convert.ToInt32(row.Cells[3].Value); // Assuming column 3 holds the quantity sold

                        string updateQuery = "UPDATE items SET instock = instock - @qty WHERE productid = @productid";
                        MySqlCommand updateCmd = new MySqlCommand(updateQuery, con);
                        updateCmd.Parameters.AddWithValue("@qty", quantitySold);
                        updateCmd.Parameters.AddWithValue("@productid", productId);
                        updateCmd.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("Order successfully completed, and product quantities updated!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

                // Clear the cart
                dgvCart.Rows.Clear();

                // Reset ItemList and TotalPrice
                ItemList = "";
                TotalPrice = 0;

                // Reload product list to reflect updated stock levels
               
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                con.Close();
            }
            LoadProduct();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            DialogResult DR = MessageBox.Show("Are you sure you want to Exit to Login Page?", "Exit", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2);
            if (DR == DialogResult.Yes)
            {
                this.Dispose();
                LoginForm login = new LoginForm();
                login.ShowDialog();
            }
            
        }
        private void btnDelete_Click(object sender, EventArgs e)
        {
            
            if (dgvCart.CurrentCell != null)
            {
                int rowIndex = dgvCart.CurrentCell.RowIndex; 

             
                if (MessageBox.Show("Are you sure you want to remove this item from the cart?", "Delete Record", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    if (rowIndex >= 0 && rowIndex < dgvCart.Rows.Count)
                    {
                        dgvCart.Rows.RemoveAt(rowIndex); 
                        MessageBox.Show("Product has been removed from the cart.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    else
                    {
                        MessageBox.Show("Invalid row selection.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
            else
            {
                MessageBox.Show("Please select a product to delete.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
        private void txtSearchProd_TextChanged(object sender, EventArgs e)
        {
            LoadProduct();
        }
        private void dgvProduct_CellContentClick_2(object sender, DataGridViewCellEventArgs e)
        {
            txtPid.Text = dgvProduct.Rows[e.RowIndex].Cells[1].Value.ToString();
            txtPName.Text = dgvProduct.Rows[e.RowIndex].Cells[2].Value.ToString();
            txtPrice.Text = dgvProduct.Rows[e.RowIndex].Cells[4].Value.ToString();
            txtPDes.Text = dgvProduct.Rows[e.RowIndex].Cells[5].Value.ToString();
        }
        void Clear()
        {
            txtPid.Text = "";
            txtPName.Text = "";
            txtPrice.Text = "";

        }
        private void btnClear_Click(object sender, EventArgs e)
        {
            Clear();
        }
    } 
}
