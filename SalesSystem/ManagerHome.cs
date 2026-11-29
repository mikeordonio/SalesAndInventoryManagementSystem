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
    public partial class ManagerHome : Form
    {
        public ManagerHome()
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
        private void inventoryBtn_Click(object sender, EventArgs e)
        {
            openChildForm(new ItemsForm());
        }
        private void salesBtn_Click(object sender, EventArgs e)
        {
            openChildForm(new OrderForm());
        }
        private void dashBtn_Click(object sender, EventArgs e)
        {
            openChildForm(new DashboardForm());
        }
        private void btnCategories_Click(object sender, EventArgs e)
        {
            openChildForm(new CategoriesForm());
        }
        private void logoutBtn_Click(object sender, EventArgs e)
        {
            DialogResult DR = MessageBox.Show("Are you sure you want to logout?", "Logout", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2);
            if (DR == DialogResult.Yes)
            {

                this.Hide();
                LoginForm login = new LoginForm();
                login.ShowDialog();
            }
        }
        private void btnClose_Click(object sender, EventArgs e)
        {
            DialogResult DR = MessageBox.Show("Are you sure you want to Exit the Application?", "Exit", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2);
            if (DR == DialogResult.Yes)
            {
                Application.Exit();
            }
        }
    }
}
