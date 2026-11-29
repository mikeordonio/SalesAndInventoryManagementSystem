using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.Header;

namespace SalesSystem
{
    public partial class AddOrder : Form
    {
        MySqlConnection con = new MySqlConnection(@"datasource=localhost;port=3306;username=root;password=;database=salesystem;");
        MySqlCommand cm = new MySqlCommand();
        MySqlDataReader dr;
        int qty = 0;
        public string ItemList = "";
        public float TotalPrice = 0;
        public AddOrder()
        {
            InitializeComponent();
            LoadCustomer();
            LoadProduct();
        }
        public void LoadCustomer()
        {
            int i = 0;
            dgvCustomer.Rows.Clear();
            cm = new MySqlCommand("SELECT id,  CONCAT(firstname, ' ', lastname) AS fullname FROM userinfo WHERE CONCAT(id,Firstname,lastname) LIKE '%" + txtSearchCust.Text + "%'", con);
            con.Open();
            dr = cm.ExecuteReader();
            while (dr.Read())
            {
                i++;
                dgvCustomer.Rows.Add(i,dr[0].ToString(), dr[1].ToString());
            }
            dr.Close();
            con.Close();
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
            txtPid.Text = dgvProduct.Rows[e.RowIndex].Cells[1].Value.ToString();
            txtPName.Text = dgvProduct.Rows[e.RowIndex].Cells[2].Value.ToString();
            txtPrice.Text = dgvProduct.Rows[e.RowIndex].Cells[4].Value.ToString();
        }
        private void dgvCustomer_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            txtCId.Text = dgvCustomer.Rows[e.RowIndex].Cells[1].Value.ToString();
            txtCName.Text = dgvCustomer.Rows[e.RowIndex].Cells[2].Value.ToString();
        }
        public void Clear()
        {
            txtPid.Clear();
            txtPName.Clear();
            txtPrice.Clear();
            UDQty.Value = 0;
            txtTotal.Clear();
            dtOrder.Value = DateTime.Now;
        }
        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
        private void txtSearchCust_TextChanged_1(object sender, EventArgs e)
        {
            LoadCustomer();
        }
        private void txtSearchProd_TextChanged_1(object sender, EventArgs e)
        {
            LoadProduct();
        }
        private void btnInsert_Click_1(object sender, EventArgs e)
        {
            try
            {
                con.Open();

                string query = "INSERT INTO allorders (orderdate, name, details, totalprice) VALUES (@date, @name, @details, @totalprice)";
                MySqlCommand cmd = new MySqlCommand(query, con);
                cmd.Parameters.AddWithValue("@date", DateTime.Now);
                cmd.Parameters.AddWithValue("@name", txtCName.Text.ToString());
                cmd.Parameters.AddWithValue("@details", ItemList);
                cmd.Parameters.AddWithValue("@totalprice", TotalPrice);
                cmd.ExecuteNonQuery();

                foreach (DataGridViewRow row in dgvCart.Rows)
                {
                    if (row.Cells[0].Value != null)
                    {
                        int productId = Convert.ToInt32(row.Cells[1].Value);
                        int quantitySold = Convert.ToInt32(row.Cells[3].Value);

                        string updateQuery = "UPDATE items SET instock = instock - @qty WHERE productid = @productid";
                        MySqlCommand updateCmd = new MySqlCommand(updateQuery, con);
                        updateCmd.Parameters.AddWithValue("@qty", quantitySold);
                        updateCmd.Parameters.AddWithValue("@productid", productId);
                        updateCmd.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("Order successfully completed, and product quantities updated!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

                // Clear cart and reset fields
                dgvCart.Rows.Clear();
                ItemList = "";
                TotalPrice = 0;

                // Enable dgvCustomer after clearing the cart
                dgvCustomer.Enabled = true;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                con.Close();
            }

            LoadCustomer();
            LoadProduct();
        }
        private void UDQty_ValueChanged_1(object sender, EventArgs e)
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
        private void btnClear_Click(object sender, EventArgs e)
        {
            Clear();
        }
        private void btnAddtoCart_Click(object sender, EventArgs e)
        {

            try
            {
                if (txtCId.Text == "")
                {
                    MessageBox.Show("Please select a customer!", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }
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

                ItemList += $"{txtPName.Text} - Qty: {UDQty.Value} - Price: {txtPrice.Text}! {Environment.NewLine}";
                TotalPrice += float.Parse(UDQty.Value.ToString()) * float.Parse(txtPrice.Text);
                dgvCart.Rows.Add(dgvCart.Rows.Count + 1, txtPid.Text, txtPName.Text, UDQty.Value, txtPrice.Text, txtTotal.Text);

                // Disable dgvCustomer since items are in the cart
                dgvCustomer.Enabled = false;

                Clear();
                MessageBox.Show("Product added to cart!", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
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

                        // Enable dgvCustomer if dgvCart is empty
                        if (dgvCart.Rows.Count == 0)
                        {
                            dgvCustomer.Enabled = true;
                        }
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
    }
}
