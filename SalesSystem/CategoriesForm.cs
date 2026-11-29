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
    public partial class CategoriesForm : Form
    {
        MySqlConnection con = new MySqlConnection(@"datasource=localhost;port=3306;username=root;password=;database=salesystem;");
        MySqlCommand cm = new MySqlCommand();
        MySqlDataReader dr;
        public CategoriesForm()
        {
            InitializeComponent();
            LoadCategory();
        }
        public void LoadCategory()
        {
            int i = 0;
            categoryList.Rows.Clear();
            cm = new MySqlCommand("SELECT * FROM Category", con);
            con.Open();
            dr = cm.ExecuteReader();
            while (dr.Read())
            {
                i++;
                categoryList.Rows.Add(i, dr[0].ToString(), dr[1].ToString());
            }
            dr.Close();
            con.Close();
        }
        private void categoryList_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            string colName = categoryList.Columns[e.ColumnIndex].Name;
            if (colName == "Edit")
            {
                if (MessageBox.Show("Are you sure you want to update this Category?", "Update Record", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    AddCategories formModule = new AddCategories();
                    formModule.lblCatId.Text = categoryList.Rows[e.RowIndex].Cells[1].Value.ToString();
                    formModule.txtCatName.Text = categoryList.Rows[e.RowIndex].Cells[2].Value.ToString();

                    formModule.btnSave.Enabled = false;
                    formModule.btnUpdate.Enabled = true;
                    formModule.ShowDialog();
                }
            }
            else if (colName == "Delete")
            {
                if (MessageBox.Show("Are you sure you want to delete this category?", "Delete Record", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    con.Open();
                    cm = new MySqlCommand("DELETE FROM Category WHERE id LIKE '" + categoryList.Rows[e.RowIndex].Cells[1].Value.ToString() + "'", con);
                    cm.ExecuteNonQuery();
                    con.Close();
                    MessageBox.Show("Record has been successfully deleted!");
                }
            }
            LoadCategory();
        }
        private void addCat_Click_1(object sender, EventArgs e)
        {
            AddCategories formModule = new AddCategories();
            formModule.btnSave.Enabled = true;
            formModule.btnUpdate.Enabled = false;
            formModule.ShowDialog();
            LoadCategory();
        }
    }
}
