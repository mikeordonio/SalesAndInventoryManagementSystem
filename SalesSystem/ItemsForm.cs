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
    public partial class ItemsForm : Form
    {
        MySqlConnection con = new MySqlConnection(@"datasource=localhost;port=3306;username=root;password=;database=salesystem;");
        MySqlCommand cm = new MySqlCommand();
        MySqlDataReader dr;
        
        public ItemsForm()
        {
            InitializeComponent();
            LoadProduct();
        }
        public void LoadProduct()
        {
            int i = 0;
            itemList.Rows.Clear();
            cm = new MySqlCommand("SELECT * FROM items WHERE CONCAT(productID,item, Category, Description, Price, instock) LIKE '%" + txtSearch.Text + "%'", con);
            con.Open();
            dr = cm.ExecuteReader();
            while (dr.Read())
            {
                i++;
                itemList.Rows.Add(i, dr[0].ToString(), dr[1].ToString(), dr[2].ToString(), dr[3].ToString(), dr[4].ToString(), dr[5].ToString());
            }
            dr.Close();
            con.Close();
        }
        private void ItemsForm_Load(object sender, EventArgs e)
        {
            LoadProduct();
        }
        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            LoadProduct();
        }
        private void itemList_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            string colName = itemList.Columns[e.ColumnIndex].Name;
            if (colName == "Edit")
            {
                if (MessageBox.Show("Are you sure you want to update this product?", "Update Record", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    AddItemsForm productModule = new AddItemsForm();
                    productModule.itemID.Text = itemList.Rows[e.RowIndex].Cells[1].Value.ToString();
                    productModule.txtItemName.Text = itemList.Rows[e.RowIndex].Cells[2].Value.ToString();
                    productModule.comboItemCat.Text = itemList.Rows[e.RowIndex].Cells[3].Value.ToString();
                    productModule.txtItemDes.Text = itemList.Rows[e.RowIndex].Cells[4].Value.ToString();
                    productModule.txtItemPrice.Text = itemList.Rows[e.RowIndex].Cells[5].Value.ToString();
                    productModule.txtInStock.Text = itemList.Rows[e.RowIndex].Cells[6].Value.ToString();

                    productModule.btnSave.Enabled = false;
                    productModule.btnUpdate.Enabled = true;
                    productModule.ShowDialog();
                }
            }
            else if (colName == "Delete")
            {
                if (MessageBox.Show("Are you sure you want to delete this product?", "Delete Record", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    con.Open();
                    cm = new MySqlCommand("DELETE FROM items WHERE ProductID LIKE '" + itemList.Rows[e.RowIndex].Cells[1].Value.ToString() + "'", con);
                    cm.ExecuteNonQuery();
                    con.Close();
                    MessageBox.Show("Record has been successfully deleted!");
                }
            }
            LoadProduct();
        }
        private void addItem_Click_1(object sender, EventArgs e)
        {
            AddItemsForm addItems = new AddItemsForm();
            addItems.btnSave.Enabled = true;
            addItems.btnUpdate.Enabled = false;
            addItems.ShowDialog();
            LoadProduct();
        }
    }
}
