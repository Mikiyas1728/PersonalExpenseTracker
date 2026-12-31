using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace RegisterForm
{
    public partial class LoginForm : Form
    {
        public LoginForm()
        {
            InitializeComponent();
        }

        private void lbllogin_close_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void txtlogin_username_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtlogin_pass_TextChanged(object sender, EventArgs e)
        {

        }

        private void chklogin_showpass_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void btnlogin_signin_Click(object sender, EventArgs e)
        {

        }

        private void lnklbl_login_create_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            Register registerForm = new Register();
            registerForm.Show();
            this.Hide();
        }
    }
}
