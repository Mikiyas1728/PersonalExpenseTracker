namespace LoginRegisterGui;

public partial class LoginForm : Form
{
    public LoginForm()
    {
        InitializeComponent();
    }

    private void chkPassword_CheckedChanged(object sender, EventArgs e)
    {
        txtPassword.UseSystemPasswordChar = !chkPassword.Checked;
    }

    private void btnLogin_Click(object sender, EventArgs e)
    {
        string username = txtUsername.Text.Trim();
        string password = txtPassword.Text;

        if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
        {
            MessageBox.Show("Please enter both username and password.", "Missing Info",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        MessageBox.Show($"Welcome, {username}!", "Login",
            MessageBoxButtons.OK, MessageBoxIcon.Information);
    }

    private void lnkRegister_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
    {
        using var registerForm = new RegisterForm();
        this.Hide();
        registerForm.ShowDialog();
        this.Show();
    }

    private void lblClose_Click(object sender, EventArgs e)
    {
        this.Close();
    }
}
