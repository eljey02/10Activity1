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
    public partial class frmLoginDash : Form
    {
        private Administrator currentAdmin;

        public frmLoginDash(Administrator admin)
        {
            InitializeComponent();
            currentAdmin = admin;
            lblWelcome.Text = "WELCOME " + currentAdmin.getAdminName();
        }

        private void btnConfirmUsername_Click_1(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtNewUsername.Text))
            {
                MessageBox.Show("New Username cannot be empty!", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            currentAdmin.updateAdminName(txtNewUsername.Text);

            // Save to Settings
            Properties.Settings.Default.Username = currentAdmin.getUserID();
            Properties.Settings.Default.Save();

            lblWelcome.Text = "WELCOME " + currentAdmin.getAdminName();
        }

        private void btnUpdatePassword_Click_1(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtNewPassword.Text) || string.IsNullOrWhiteSpace(txtConfirmPassword.Text))
            {
                MessageBox.Show("Password fields cannot be empty!", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (txtNewPassword.Text.Equals(txtConfirmPassword.Text))
            {
                currentAdmin.updatePassword(txtNewPassword.Text);

                // Save to Settings
                Properties.Settings.Default.Password = currentAdmin.getPassword();
                Properties.Settings.Default.Save();

                MessageBox.Show("Password updated successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                MessageBox.Show("Passwords do not match!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnLogout_Click_1(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show("Are you sure you want to log out?", "Confirm Logout", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                frmLogin loginForm = new frmLogin();
                loginForm.Show();
                this.Close();
            }
        }
    }
}