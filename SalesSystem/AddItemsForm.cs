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

namespace SalesSystem
{
    public partial class AddItemsForm : Form
    {
        MySqlConnection con = new MySqlConnection(@"datasource=localhost;port=3306;username=root;password=;database=salesystem;");
        MySqlCommand cm = new MySqlCommand();
        MySqlDataReader dr;
        public AddItemsForm()
        {
            InitializeComponent();
            LoadCategory();
        }
        public void LoadCategory()
        {
            comboItemCat.Items.Clear();
            cm = new MySqlCommand("SELECT CategoryName FROM Category", con);
            con.Open();
            dr = cm.ExecuteReader();
            while (dr.Read())
            {
                comboItemCat.Items.Add(dr[0].ToString());
            }
            dr.Close();
            con.Close();
        }
        private void btnSave_Click(object sender, EventArgs e)
        {
            if(txtItemName.Text == "" || txtItemDes.Text == "" || txtItemPrice.Text == "" || txtInStock.Text == "" )
            {
                MessageBox.Show("Please complete all blank fields" , "Information", MessageBoxButtons.OK);
                return;
            }
            try
            {
                if (MessageBox.Show("Are you sure you want to save this product?", "Saving Record", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {

                    cm = new MySqlCommand("INSERT INTO items (item,category,description,price,instock)VALUES(@item, @category, @description, @price, @instock)", con);
                    cm.Parameters.AddWithValue("@item", txtItemName.Text);
                    cm.Parameters.AddWithValue("@category", comboItemCat.Text);
                    cm.Parameters.AddWithValue("@description", txtItemDes.Text);
                    cm.Parameters.AddWithValue("@price", Convert.ToDouble(txtItemPrice.Text));
                    cm.Parameters.AddWithValue("@instock", Convert.ToInt32(txtInStock.Text));
                 
                    con.Open();
                    cm.ExecuteNonQuery();
                    con.Close();
                    MessageBox.Show("Product has been successfully saved.");
                    this.Close();
                    
                }
            }
            catch (Exception ex)
            { 
                MessageBox.Show(ex.Message);
            }
        }
        public void Clear()
        {
            txtItemName.Clear();
            comboItemCat.Text = "";
            txtItemDes.Clear();
            txtItemPrice.Clear();
            txtInStock.Clear();
        }
        private void btnClear_Click(object sender, EventArgs e)
        {
            Clear();
            btnSave.Enabled = true;
            btnUpdate.Enabled = false;
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            try
            {

                if (MessageBox.Show("Are you sure you want to update this product?", "Updating Record", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {

                    cm = new MySqlCommand("UPDATE items SET item = @item, Category=@category, description = @description, Price=@price, instock=@instock WHERE ProductID LIKE '" + itemID.Text + "' ", con);
                    cm.Parameters.AddWithValue("@item", txtItemName.Text);
                    cm.Parameters.AddWithValue("@category", comboItemCat.Text);
                    cm.Parameters.AddWithValue("@description", txtItemDes.Text);
                    cm.Parameters.AddWithValue("@price", Convert.ToDouble(txtItemPrice.Text));
                    cm.Parameters.AddWithValue("@instock", Convert.ToInt32(txtInStock.Text));

                    con.Open();
                    cm.ExecuteNonQuery();
                    con.Close();
                    MessageBox.Show("Product has been successfully updated.");
                    this.Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
        private void pictureBox1_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
