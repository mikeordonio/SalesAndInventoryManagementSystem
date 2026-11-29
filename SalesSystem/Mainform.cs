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
    public partial class MainformForm : Form
    {
        MySqlConnection conn = new MySqlConnection(@"datasource=localhost;port=3306;username=root;password=;database=salesystem;");
        public MainformForm()
        {
            InitializeComponent();
        }
        private Form activeForm = null;
        private void openChildForm(Form childForm)
        {
            if (activeForm != null)
                activeForm.Close();
            activeForm = childForm;
            childForm.TopLevel = false;
            childForm.FormBorderStyle = FormBorderStyle.None;
            childForm.Dock = DockStyle.Fill;
            panelMain.Controls.Add(childForm);
            panelMain.Tag = childForm;
            childForm.BringToFront();
            childForm.Show();
        }
        private void btnClose_Click(object sender, EventArgs e)
        {
                DialogResult DR = MessageBox.Show("Are you sure you want to Exit the Application?", "Exit", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2);
                if (DR == DialogResult.Yes)
                {
                    Application.Exit();
                }
        }

        private void pictureBox5_Click(object sender, EventArgs e)
        {
            DialogResult DR = MessageBox.Show("Are you sure you want to logout?", "Logout", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2);
            if (DR == DialogResult.Yes)
            {

                this.Hide();
                LoginForm login = new LoginForm();
                login.ShowDialog();
            }
        }
        private void pictureBox3_Click_1(object sender, EventArgs e)
        {
            openChildForm(new ItemsForm());
        }
        private void pictureBox2_Click_1(object sender, EventArgs e)
        {
            openChildForm(new OrderForm());
        }
        private void pictureBox4_Click_1(object sender, EventArgs e)
        {
            openChildForm(new deleteUser());
        }

        private void pictureBox1_Click_1(object sender, EventArgs e)
        {
            openChildForm(new DashboardForm());
        }
        private void btnCategories_Click(object sender, EventArgs e)
        {
            openChildForm(new CategoriesForm());
        }
    }
}
