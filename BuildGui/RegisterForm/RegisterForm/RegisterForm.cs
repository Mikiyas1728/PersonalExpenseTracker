namespace RegisterForm
{
    public partial class Register : Form
    {
        public Register()
        {
            InitializeComponent();
        }

        private void lblclose_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void txtregister_username_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtregister_pass_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtregister_cpass_TextChanged(object sender, EventArgs e)
        {

        }

        private void chkregister_showpass_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void btnregister_create_Click(object sender, EventArgs e)
        {

        }

        private void lnklbl_register_signin_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            LoginForm loginForm = new LoginForm();
            loginForm.Show();
            this.Hide();
        }

        private void register_picbox_Click(object sender, EventArgs e)
        {

        }
    }
}
