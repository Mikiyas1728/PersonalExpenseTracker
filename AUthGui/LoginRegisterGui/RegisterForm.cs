using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace LoginRegisterGui
{
    public partial class RegisterForm : Form
    {
        public RegisterForm()
        {
            InitializeComponent();
        }

        private void RegisterForm_Load(object sender, EventArgs e)
        {

        }

        private void panelSidebar_Paint(object sender, PaintEventArgs e)
        {

        }

        private void chkShowPassword_CheckedChanged(object sender, EventArgs e)
        {
            bool show = chkShowPassword.Checked;
            txtPassword.UseSystemPasswordChar = !show;
            txtConfirmPassword.UseSystemPasswordChar = !show;
        }

        private void btnRegister_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string email = txtEmail.Text.Trim();
            string password = txtPassword.Text;
            string confirmPassword = txtConfirmPassword.Text;

            txtUsername.BackColor = Color.FromArgb(248, 250, 252);
            txtEmail.BackColor = Color.FromArgb(248, 250, 252);
            txtPassword.BackColor = Color.FromArgb(248, 250, 252);
            txtConfirmPassword.BackColor = Color.FromArgb(248, 250, 252);

            if (string.IsNullOrWhiteSpace(username) || username.Length < 3)
            {
                txtUsername.BackColor = Color.FromArgb(254, 242, 242);
                txtUsername.Focus();
                MessageBox.Show("Please enter a username (at least 3 characters).", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (string.IsNullOrWhiteSpace(email) || !email.Contains("@"))
            {
                txtEmail.BackColor = Color.FromArgb(254, 242, 242);
                txtEmail.Focus();
                MessageBox.Show("Please enter a valid email address.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (password.Length < 6)
            {
                txtPassword.BackColor = Color.FromArgb(254, 242, 242);
                txtPassword.Focus();
                MessageBox.Show("Password must be at least 6 characters.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (password != confirmPassword)
            {
                txtConfirmPassword.BackColor = Color.FromArgb(254, 242, 242);
                txtConfirmPassword.Focus();
                MessageBox.Show("Passwords do not match.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            MessageBox.Show($"Account ready for {username}.", "Registration", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void lnkLogin_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            var login = new LoginForm();
            login.StartPosition = FormStartPosition.Manual;
            login.Location = this.Location;
            login.FormClosed += (s, args) => this.Close();
            login.Show();
            this.Hide();
        }

        private void lblClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
