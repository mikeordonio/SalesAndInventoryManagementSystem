using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace SalesSystem
{
    public partial class LoginForm : Form
    {
        MySqlConnection connection = new MySqlConnection("datasource=localhost;port=3306;username=root;password=");
        MySqlCommand command;
        MySqlDataReader mdr;

        public LoginForm()
        {
            InitializeComponent();
            
        }
        private void label4_Click(object sender, EventArgs e)
        {
            this.Hide();
            CreateAccountForm frm3 = new CreateAccountForm();
            frm3.ShowDialog();
        }
        private void btnClose_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
        private void btnLogin_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtUsername.Text) || string.IsNullOrEmpty(txtPassword.Text))
            {
                MessageBox.Show("Please input Username and Password", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            try
            {
                connection.Open();
                string selectQuery = "SELECT ID, Username, Usertype, FirstName, LastName FROM salesystem.userinfo WHERE Username = @Username AND Password = @Password;";
                command = new MySqlCommand(selectQuery, connection);
                command.Parameters.AddWithValue("@Username", txtUsername.Text);
                command.Parameters.AddWithValue("@Password", txtPassword.Text);

                mdr = command.ExecuteReader();

                if (mdr.Read())
                {
                    int userId = Convert.ToInt32(mdr["ID"]); 
                    string userType = mdr["Usertype"].ToString();
                    string userName = mdr["Username"].ToString();
                    string firstName = mdr["FirstName"].ToString();
                    string lastName = mdr["LastName"].ToString();
                  
                    UserDetail user = new UserDetail();
                    user.setUname((string)mdr["Firstname"].ToString());
                    mdr.Close();

                    string updateQuery = "UPDATE salesystem.userinfo SET LastLogin = @LastLogin WHERE Username = @Username;";
                    MySqlCommand updateCommand = new MySqlCommand(updateQuery, connection);
                    updateCommand.Parameters.AddWithValue("@LastLogin", DateTime.Now);
                    updateCommand.Parameters.AddWithValue("@Username", userName);
                    updateCommand.ExecuteNonQuery();

                    MessageBox.Show($"Welcome, {firstName} {lastName}!", "Login Successful", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    this.Hide(); 
                    Form nextForm;

                    if (userType.Equals("Member", StringComparison.OrdinalIgnoreCase))
                    {
                        nextForm = new CustomerAddOrder(userId, firstName, lastName); 
                    }
                    else if (userType.Equals("Manager", StringComparison.OrdinalIgnoreCase))
                    {
                        nextForm = new ManagerHome(); 
                    }
                    else if (userType.Equals("Admin", StringComparison.OrdinalIgnoreCase))
                    {
                        nextForm = new MainformForm(); 
                    }
                    else
                    {
                        MessageBox.Show("Invalid user type.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        this.Show(); 
                        return;
                    }
                    nextForm.ShowDialog(); 
                    this.Close(); 
                }
                else
                {
                    MessageBox.Show("Incorrect Login Information! Please, try again.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"An error occurred: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                if (connection.State == ConnectionState.Open)
                {
                    connection.Close();
                }
            }
        }
    }
}
