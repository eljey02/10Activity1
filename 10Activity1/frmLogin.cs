using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace _10Activity1
{
    public partial class frmLogin : Form
    {
        Administrator admin;

        public frmLogin()
        {
            InitializeComponent();

            // Load credentials from Settings (Option 2 persistence)
            string savedUser = Properties.Settings.Default.Username;
            string savedPass = Properties.Settings.Default.Password;

            admin = new Administrator("Admin", savedUser, savedPass);
        }

        private void btnLogin_Click_1(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtUsername.Text) || string.IsNullOrWhiteSpace(txtPassword.Text))
            {
                MessageBox.Show("Please fill in both Username and Password!", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (admin.verifyLogin(txtUsername.Text, txtPassword.Text))
            {
                frmLoginDash dashboard = new frmLoginDash(admin);
                dashboard.Show();
                this.Hide();
            }
            else
            {
                MessageBox.Show("Invalid username or password!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
