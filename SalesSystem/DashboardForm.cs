using MySql.Data.MySqlClient;
using System;
using System.Collections;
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
    public partial class DashboardForm : Form
    {
        MySqlConnection con = new MySqlConnection(@"datasource=localhost;port=3306;username=root;password=;database=salesystem;");
        MySqlCommand cm = new MySqlCommand();
        public DashboardForm()
        {
            InitializeComponent();
        }
        private void DashboardForm_Load(object sender, EventArgs e)
        {
            try
            {
                con.Open(); 
                cm.Connection = con; 
                cm.CommandText = @"
                    SELECT 
                        (SELECT COUNT(*) FROM userinfo) AS TotalUsers,
                        (SELECT COUNT(*) FROM allorders) AS TotalOrders,
                        (SELECT IFNULL(SUM(TotalPrice), 0) FROM allorders) AS TotalSales;
                ";
                using (MySqlDataReader dr = cm.ExecuteReader())
                {
                    if (dr.Read())
                    {
                        int totalUsers = dr.GetInt32("TotalUsers");
                        int totalOrders = dr.GetInt32("TotalOrders");
                        decimal totalSales = dr.GetDecimal("TotalSales");

                        lblUser.Text = totalUsers.ToString();
                        lblOrders.Text = totalOrders.ToString();
                        lblSales.Text = totalSales.ToString("C"); 
                    }
                } 
                con.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"An error occurred: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
