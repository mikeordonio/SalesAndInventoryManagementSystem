using MySql.Data.MySqlClient;
using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Printing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SalesSystem
{
    public partial class OrderForm : Form
    {
        MySqlConnection con = new MySqlConnection(@"datasource=localhost;port=3306;username=root;password=;database=salesystem;");
        MySqlCommand cm = new MySqlCommand();
        
        public OrderForm()
        {
            InitializeComponent();
            LoadOrder();
        }
        public void LoadOrder()
        {
            double total = 0;
            int i = 0;
            int selectedRowIndex = -1; 
            int currentScrollIndex = orderList.FirstDisplayedScrollingRowIndex; 

            if (orderList.CurrentCell != null)
            {
                selectedRowIndex = orderList.CurrentCell.RowIndex;
            }

            orderList.Rows.Clear();
            string query = "SELECT * FROM allorders WHERE CONCAT(orderid, orderdate, name, details, totalprice) LIKE @search";
            cm = new MySqlCommand(query, con);
            cm.Parameters.AddWithValue("@search", "%" + txtSearch.Text + "%");
            con.Open();
            using (MySqlDataReader dr = cm.ExecuteReader())
            {
                while (dr.Read())
                {
                    i++;
                    string formattedDetails = dr["details"].ToString().Replace("!", "." + Environment.NewLine);

                    orderList.Rows.Add(
                        i,dr["orderid"].ToString(),dr["orderdate"].ToString(),dr["name"].ToString(),formattedDetails,dr["totalprice"].ToString()
                    );
                    total += Convert.ToDouble(dr["totalprice"]);
                }
                dr.Close();
            }
            con.Close();

            lblQty.Text = i.ToString();
            lblTotal.Text = total.ToString("C");

            orderList.DefaultCellStyle.WrapMode = DataGridViewTriState.True;
            orderList.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;

            if (selectedRowIndex >= 0 && selectedRowIndex < orderList.Rows.Count)
            {
                orderList.CurrentCell = orderList.Rows[selectedRowIndex].Cells[0]; 
                orderList.FirstDisplayedScrollingRowIndex = currentScrollIndex;
            }
        }
        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            LoadOrder();
        }
        private void btnAddOrder_Click(object sender, EventArgs e)
        {
            AddOrder addOrder = new AddOrder();
            addOrder.ShowDialog();
            LoadOrder();
        }
        private void btnPrint_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Are you sure you want to print the receipt?", "Printing Receipt", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                DataGridView dgv = (DataGridView)this.Controls[0];
                if (dgv.SelectedRows.Count > 0)
                {
                    PrintDocument printDocument = new PrintDocument();

                    printDocument.DefaultPageSettings.PaperSize = new PaperSize("QuarterPage", 425, 550);

                    printDocument.PrintPage += (s, ev) =>
                    {
                        PrintReceipt(dgv.SelectedRows[0], ev);
                    };

                    PrintPreviewDialog previewDialog = new PrintPreviewDialog
                    {
                        Document = printDocument,
                        Width = 800,
                        Height = 600
                    };

                    if (previewDialog.ShowDialog() == DialogResult.OK)
                    {
                        printDocument.Print();
                    }
                }
            }
            else
            {
                MessageBox.Show("Please select a row to print.", "No Row Selected", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
        private void PrintReceipt(DataGridViewRow selectedRow, PrintPageEventArgs e)
        {
            // Paper size in pixels (for 1/4 bond paper: 4.25 x 5.5 inches)
            int paperWidth = 425;
            float yPos = 10; // Starting position
            float lineHeight = 15; // Spacing between lines
            // Define fonts and brushes
            Font titleFont = new Font("Arial", 12, FontStyle.Bold);
            Font companyFont = new Font("Montserrat", 14, FontStyle.Bold);
            Font font = new Font("Arial", 8);
            Font footerFont = new Font("Arial", 8, FontStyle.Italic);

            Brush brush = Brushes.Black;
            Pen linePen = new Pen(brush, 1); // For drawing lines
            // Draw Company Name - Centered
            string companyName = "Sales and Inventory";
            float companyNameWidth = e.Graphics.MeasureString(companyName, companyFont).Width;
            e.Graphics.DrawString(companyName, companyFont, brush, (paperWidth - companyNameWidth) / 2, yPos);
            yPos += 30;
            // Add a horizontal line below the company name
            e.Graphics.DrawLine(linePen, 10, yPos, paperWidth - 10, yPos);
            yPos += 20;
            // Receipt Title - Centered
            string receiptTitle = "Receipt";
            float receiptTitleWidth = e.Graphics.MeasureString(receiptTitle, titleFont).Width;
            e.Graphics.DrawString(receiptTitle, titleFont, brush, (paperWidth - receiptTitleWidth) / 2, yPos);
            yPos += 30;
            // Order Details - Left aligned
            e.Graphics.DrawString($"Order ID: {selectedRow.Cells[1].Value}", font, brush, 10, yPos);
            yPos += lineHeight;
            e.Graphics.DrawString($"Order Date: {selectedRow.Cells[2].Value}", font, brush, 10, yPos);
            yPos += lineHeight;
            e.Graphics.DrawString($"Customer Name: {selectedRow.Cells[3].Value}", font, brush, 10, yPos);
            yPos += lineHeight;
            // Add a line separator before the order details
            e.Graphics.DrawLine(linePen, 10, yPos, paperWidth - 10, yPos);
            yPos += 10;
            // Order Items
            e.Graphics.DrawString("Order Details:", font, brush, 10, yPos);
            yPos += lineHeight;
            string orderDetails = selectedRow.Cells[4].Value?.ToString() ?? "No details available";
            foreach (string line in orderDetails.Split('\n')) // Split details by line
            {
                e.Graphics.DrawString(line.Trim(), font, brush, 20, yPos); // Indent items
                yPos += lineHeight;
            }
            // Add a line separator before the total
            yPos += 10; // Spacing before total
            e.Graphics.DrawLine(linePen, 10, yPos, paperWidth - 10, yPos);
            yPos += 10;
            // Total Amount - Centered
            string totalAmount = $"Total Amount: {selectedRow.Cells[5].Value}";
            float totalAmountWidth = e.Graphics.MeasureString(totalAmount, titleFont).Width;
            e.Graphics.DrawString(totalAmount, titleFont, brush, (paperWidth - totalAmountWidth) / 2, yPos);
            yPos += lineHeight + 20;
            // Footer - Centered
            string footerMessage = "Thank you for your order!";
            float footerMessageWidth = e.Graphics.MeasureString(footerMessage, footerFont).Width;
            e.Graphics.DrawString(footerMessage, footerFont, brush, (paperWidth - footerMessageWidth) / 2, yPos);
            // Add another horizontal line at the bottom
            yPos += 20;
            e.Graphics.DrawLine(linePen, 10, yPos, paperWidth - 10, yPos);
        }
        private void orderList_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            string colName = orderList.Columns[e.ColumnIndex].Name;

            if (colName == "Delete")
            {
                if (MessageBox.Show("Are you sure you want to delete this order?", "Delete Record", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    con.Open();
                    cm = new MySqlCommand("DELETE FROM allorders WHERE orderid LIKE '" + orderList.Rows[e.RowIndex].Cells[1].Value.ToString() + "'", con);
                    cm.ExecuteNonQuery();
                    con.Close();
                    MessageBox.Show("Record has been successfully deleted!");

                    con.Open();
                    cm.ExecuteNonQuery();
                    con.Close();
                }
            }
            LoadOrder();
        }
    }
}
