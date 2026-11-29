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

namespace SalesSystem
{
    

    public partial class EditUser : Form
    {
        MySqlConnection conn = new MySqlConnection(@"datasource=localhost;port=3306;username=root;password=;database=salesystem;");
        MySqlCommand cm = new MySqlCommand();
        private int userId;
        public string FirstName
        {
            get { return txtFName.Text; }
            set { txtFName.Text = value; }
        }
        public string LastName
        {
            get { return txtLName.Text; }
            set { txtLName.Text = value; }
        }
        public string Gender
        {
            get { return cboGender.Text; }
            set { cboGender.Text = value; }
        }
        public string Email
        {
            get { return txtEmail.Text; }
            set { txtEmail.Text = value; }
        }
        public string Username
        {
            get { return txtUsername.Text; }
            set { txtUsername.Text = value; }
        }
        public string UserType
        {
            get { return cmbUserType.Text; }
            set { cmbUserType.Text = value; }
        }
        public EditUser(int id)
        {
            InitializeComponent();
            userId = id;
        }
        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
            
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtFName.Text) || string.IsNullOrEmpty(txtLName.Text) || string.IsNullOrEmpty(cboGender.Text) ||
                string.IsNullOrEmpty(txtEmail.Text) || string.IsNullOrEmpty(txtUsername.Text) ||
                string.IsNullOrEmpty(txtPassword.Text) || string.IsNullOrEmpty(txtCPassword.Text))
            {
                MessageBox.Show("Please fill out all information!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (!this.txtEmail.Text.Contains('@') || !this.txtEmail.Text.Contains('.'))
            {
                MessageBox.Show("Please Enter A Valid Email", "Invalid Email", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            if (txtPassword.Text != txtCPassword.Text)
            {
                MessageBox.Show("Passwords do not match!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            try
            {
                conn.Open();
                string checkQuery = "SELECT COUNT(*) FROM userinfo WHERE (Email = @Email OR Username = @Username) AND ID != @UserId";
                cm = new MySqlCommand(checkQuery, conn);
                cm.Parameters.AddWithValue("@Email", txtEmail.Text);
                cm.Parameters.AddWithValue("@Username", txtUsername.Text);
                cm.Parameters.AddWithValue("@UserId", userId); 

                int duplicateCount = Convert.ToInt32(cm.ExecuteScalar());
                if (duplicateCount > 0)
                {
                    MessageBox.Show("Email or Username already exists! Please use a different one.", "Duplicate Entry", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                string updateQuery = "UPDATE userinfo SET Firstname = @Firstname, Lastname = @Lastname, Gender = @Gender, Email = @Email, Username = @Username, Password = @Password, Usertype = @Usertype WHERE ID = @UserId";

                cm = new MySqlCommand(updateQuery, conn);
                cm.Parameters.AddWithValue("@Firstname", txtFName.Text);
                cm.Parameters.AddWithValue("@Lastname", txtLName.Text);
                cm.Parameters.AddWithValue("@Gender", cboGender.Text);
                cm.Parameters.AddWithValue("@Email", txtEmail.Text);
                cm.Parameters.AddWithValue("@Username", txtUsername.Text.Trim());
                cm.Parameters.AddWithValue("@Password", txtPassword.Text.Trim());  
                cm.Parameters.AddWithValue("@Usertype", cmbUserType.Text);
                cm.Parameters.AddWithValue("@UserId", userId); 

                int rowsAffected = cm.ExecuteNonQuery();
                if (rowsAffected > 0)
                {
                    MessageBox.Show("User information updated successfully!", "Update Successful", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    this.Close(); 
                }
                else
                {
                    MessageBox.Show("No changes were made or user not found!", "Update Failed", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"An error occurred: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                
                if (conn.State == ConnectionState.Open)
                {
                    conn.Close();
                }
            }
        }
        void Clear()
        {
            txtFName.Text = "";
            txtLName.Text = "";
            cboGender.Text = "";
            txtEmail.Text = "";
            txtUsername.Text = "";
            txtPassword.Text = ""; 
            cmbUserType.Text = "";
        }
        private void btnClear_Click(object sender, EventArgs e)
        {
            Clear();
        }
    }
}
