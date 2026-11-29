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
using static System.Windows.Forms.VisualStyles.VisualStyleElement.Header;

namespace SalesSystem
{
    public partial class deleteUser : Form
    {
        MySqlConnection conn = new MySqlConnection(@"datasource=localhost;port=3306;username=root;password=;database=salesystem;");
        MySqlCommand cm = new MySqlCommand();
        MySqlDataReader dr;
        public deleteUser()
        {
            InitializeComponent();
            LoadUser();
        }
        private void txtSearchUser_TextChanged(object sender, EventArgs e)
        {
            LoadUser();
        }
        void LoadUser()
        {
                userList.Rows.Clear(); 
                cm = new MySqlCommand("SELECT * FROM userinfo WHERE CONCAT(ID, Firstname, lastname, gender, email, username, lastlogin, usertype) LIKE @Search", conn);
                cm.Parameters.AddWithValue("@Search", "%" + txtSearchUser.Text + "%");
                conn.Open();
                dr = cm.ExecuteReader();

                while (dr.Read())
                {
                    userList.Rows.Add(
                        dr["ID"].ToString(),
                        dr["Firstname"].ToString(),
                        dr["Lastname"].ToString(),
                        dr["Gender"].ToString(),
                        dr["Email"].ToString(),
                        dr["Username"].ToString(),
                        dr["LastLogin"].ToString(),
                        dr["Usertype"].ToString());
                }
                dr.Close();
                conn.Close();
            
        }
        private void addUser_Click_1(object sender, EventArgs e)
        {
            if (MessageBox.Show("Are you sure you want to add new User?", "Add Record", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                AddUser addUser = new AddUser();
                if (addUser.ShowDialog() == DialogResult.OK)
                {
                    LoadUser();
                }
            }

        }
        private void editUser_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Are you sure you want to update this User?", "Update Record", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                try
                {
                    if (userList.SelectedCells.Count > 0)
                    {
                        int selectedRowIndex = userList.SelectedCells[0].RowIndex;
                        // Get the selected row based on the row index
                        DataGridViewRow selectedRow = userList.Rows[selectedRowIndex];
                        int userId = Convert.ToInt32(selectedRow.Cells["ID"].Value);
                        // Create an instance of the EditUser form
                        EditUser editUserForm = new EditUser(userId);
                        editUserForm.FirstName = selectedRow.Cells["Firstname"].Value.ToString();
                        editUserForm.LastName = selectedRow.Cells["Lastname"].Value.ToString();
                        editUserForm.Gender = selectedRow.Cells["Gender"].Value.ToString();
                        editUserForm.Email = selectedRow.Cells["Email"].Value.ToString();
                        editUserForm.Username = selectedRow.Cells["Username"].Value.ToString();
                        editUserForm.UserType = selectedRow.Cells["Usertype"].Value.ToString();
                        // Show the EditUser form as a dialog
                        editUserForm.ShowDialog();
                        LoadUser();
                    }
                    else
                    {
                        MessageBox.Show("Please select a user from the list.", "No Selection", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error: {ex.Message}", "Edit User", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
        private void delUser_Click(object sender, EventArgs e)
        {
            if (userList.CurrentCell != null)
            {
                int selectedRowIndex = userList.CurrentCell.RowIndex;
                DataGridViewRow selectedRow = userList.Rows[selectedRowIndex];

                string username = selectedRow.Cells["Username"].Value.ToString();

                if (MessageBox.Show("Are you sure you want to delete this user?", "Delete Record", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    conn.Open();
                    string query = "DELETE FROM userinfo WHERE Username = @Username";
                    MySqlCommand command = new MySqlCommand(query, conn);
                    command.Parameters.AddWithValue("@Username", username);
                    command.ExecuteNonQuery();


                    userList.Rows.Remove(selectedRow);
                    MessageBox.Show("Record has been successfully deleted!");
                    conn.Close();
                }
            }
            else
            {
                MessageBox.Show("Please select a row to delete.", "No Row Selected", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
    }
    
}
