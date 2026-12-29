namespace LoginRegisterGui;

partial class LoginForm
{
    /// <summary>
    ///  Required designer variable.
    /// </summary>
    private System.ComponentModel.IContainer components = null;

    /// <summary>
    ///  Clean up any resources being used.
    /// </summary>
    /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
        {
            components.Dispose();
        }
        base.Dispose(disposing);
    }

    #region Windows Form Designer generated code

    /// <summary>
    ///  Required method for Designer support - do not modify
    ///  the contents of this method with the code editor.
    /// </summary>
    private void InitializeComponent()
    {
        System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(LoginForm));
        pnlSidebar = new Panel();
        lblTagline = new Label();
        lblBrand = new Label();
        pnlAccent = new Panel();
        lblClose = new Label();
        lblTitle = new Label();
        lblSubtitle = new Label();
        lblUsername = new Label();
        txtUsername = new TextBox();
        lblPassword = new Label();
        txtPassword = new TextBox();
        chkPassword = new CheckBox();
        btnLogin = new Button();
        lnkRegister = new LinkLabel();
        pictureBox1 = new PictureBox();
        pnlSidebar.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
        SuspendLayout();
        // 
        // pnlSidebar
        // 
        pnlSidebar.BackColor = Color.FromArgb(15, 23, 42);
        pnlSidebar.Controls.Add(pictureBox1);
        pnlSidebar.Controls.Add(lblTagline);
        pnlSidebar.Controls.Add(lblBrand);
        pnlSidebar.Controls.Add(pnlAccent);
        pnlSidebar.Location = new Point(0, 0);
        pnlSidebar.Name = "pnlSidebar";
        pnlSidebar.Size = new Size(340, 520);
        pnlSidebar.TabIndex = 0;
        // 
        // lblTagline
        // 
        lblTagline.Font = new Font("Segoe UI", 9.5F);
        lblTagline.ForeColor = Color.FromArgb(203, 213, 225);
        lblTagline.Location = new Point(44, 280);
        lblTagline.Name = "lblTagline";
        lblTagline.Size = new Size(245, 75);
        lblTagline.TabIndex = 2;
        lblTagline.Text = "Take control of your income, spending, and savings.";
        // 
        // lblBrand
        // 
        lblBrand.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
        lblBrand.ForeColor = Color.White;
        lblBrand.Location = new Point(44, 175);
        lblBrand.Name = "lblBrand";
        lblBrand.Size = new Size(250, 110);
        lblBrand.TabIndex = 1;
        lblBrand.Text = "Expense Tracker";
        // 
        // pnlAccent
        // 
        pnlAccent.BackColor = Color.FromArgb(16, 185, 129);
        pnlAccent.Location = new Point(44, 155);
        pnlAccent.Name = "pnlAccent";
        pnlAccent.Size = new Size(44, 4);
        pnlAccent.TabIndex = 0;
        // 
        // lblClose
        // 
        lblClose.AutoSize = true;
        lblClose.Cursor = Cursors.Hand;
        lblClose.Font = new Font("Segoe UI", 14F);
        lblClose.ForeColor = Color.FromArgb(100, 116, 139);
        lblClose.Location = new Point(782, 16);
        lblClose.Name = "lblClose";
        lblClose.Size = new Size(30, 38);
        lblClose.TabIndex = 1;
        lblClose.Text = "x";
        lblClose.Click += lblClose_Click;
        // 
        // lblTitle
        // 
        lblTitle.AutoSize = true;
        lblTitle.Font = new Font("Segoe UI", 22F, FontStyle.Bold, GraphicsUnit.Point, 0);
        lblTitle.ForeColor = Color.FromArgb(15, 23, 32);
        lblTitle.Location = new Point(365, 56);
        lblTitle.Name = "lblTitle";
        lblTitle.Size = new Size(326, 60);
        lblTitle.TabIndex = 2;
        lblTitle.Text = "Welcome back";
        // 
        // lblSubtitle
        // 
        lblSubtitle.AutoSize = true;
        lblSubtitle.Font = new Font("Segoe UI", 9.5F);
        lblSubtitle.ForeColor = Color.FromArgb(100, 116, 139);
        lblSubtitle.Location = new Point(367, 106);
        lblSubtitle.Name = "lblSubtitle";
        lblSubtitle.Size = new Size(398, 25);
        lblSubtitle.TabIndex = 3;
        lblSubtitle.Text = "Sign in to manage your income and expenses.";
        // 
        // lblUsername
        // 
        lblUsername.AutoSize = true;
        lblUsername.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
        lblUsername.ForeColor = Color.FromArgb(51, 65, 85);
        lblUsername.Location = new Point(367, 166);
        lblUsername.Name = "lblUsername";
        lblUsername.Size = new Size(97, 25);
        lblUsername.TabIndex = 4;
        lblUsername.Text = "Username";
        // 
        // txtUsername
        // 
        txtUsername.BackColor = Color.FromArgb(248, 250, 252);
        txtUsername.BorderStyle = BorderStyle.FixedSingle;
        txtUsername.Font = new Font("Segoe UI", 10F);
        txtUsername.Location = new Point(367, 188);
        txtUsername.Name = "txtUsername";
        txtUsername.Size = new Size(390, 34);
        txtUsername.TabIndex = 5;
        // 
        // lblPassword
        // 
        lblPassword.AutoSize = true;
        lblPassword.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
        lblPassword.ForeColor = Color.FromArgb(51, 65, 85);
        lblPassword.Location = new Point(367, 238);
        lblPassword.Name = "lblPassword";
        lblPassword.Size = new Size(92, 25);
        lblPassword.TabIndex = 6;
        lblPassword.Text = "Password";
        // 
        // txtPassword
        // 
        txtPassword.BackColor = Color.FromArgb(248, 250, 252);
        txtPassword.BorderStyle = BorderStyle.FixedSingle;
        txtPassword.Font = new Font("Segoe UI", 10F);
        txtPassword.Location = new Point(367, 260);
        txtPassword.Name = "txtPassword";
        txtPassword.Size = new Size(390, 34);
        txtPassword.TabIndex = 7;
        txtPassword.UseSystemPasswordChar = true;
        // 
        // chkPassword
        // 
        chkPassword.AutoSize = true;
        chkPassword.Font = new Font("Segoe UI", 8.5F);
        chkPassword.ForeColor = Color.FromArgb(71, 85, 105);
        chkPassword.Location = new Point(367, 302);
        chkPassword.Name = "chkPassword";
        chkPassword.Size = new Size(153, 27);
        chkPassword.TabIndex = 8;
        chkPassword.Text = "Show password";
        chkPassword.UseVisualStyleBackColor = true;
        chkPassword.CheckedChanged += chkPassword_CheckedChanged;
        // 
        // btnLogin
        // 
        btnLogin.BackColor = Color.FromArgb(16, 185, 129);
        btnLogin.Cursor = Cursors.Hand;
        btnLogin.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
        btnLogin.ForeColor = Color.White;
        btnLogin.Location = new Point(367, 342);
        btnLogin.Name = "btnLogin";
        btnLogin.Size = new Size(390, 42);
        btnLogin.TabIndex = 9;
        btnLogin.Text = "Sign In";
        btnLogin.UseVisualStyleBackColor = false;
        btnLogin.Click += btnLogin_Click;
        // 
        // lnkRegister
        // 
        lnkRegister.AutoSize = true;
        lnkRegister.Cursor = Cursors.Hand;
        lnkRegister.LinkBehavior = LinkBehavior.NeverUnderline;
        lnkRegister.LinkColor = Color.FromArgb(16, 185, 129);
        lnkRegister.Location = new Point(367, 398);
        lnkRegister.Name = "lnkRegister";
        lnkRegister.Size = new Size(287, 25);
        lnkRegister.TabIndex = 10;
        lnkRegister.TabStop = true;
        lnkRegister.Text = "Don't have an account? Create one";
        lnkRegister.LinkClicked += lnkRegister_LinkClicked;
        // 
        // pictureBox1
        // 
        pictureBox1.BackColor = Color.Transparent;
        pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
        pictureBox1.Location = new Point(36, 60);
        pictureBox1.Name = "pictureBox1";
        pictureBox1.Size = new Size(64, 64);
        pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
        pictureBox1.TabIndex = 3;
        pictureBox1.TabStop = false;
        // 
        // LoginForm
        // 
        AutoScaleDimensions = new SizeF(10F, 25F);
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = Color.White;
        ClientSize = new Size(820, 520);
        Controls.Add(lnkRegister);
        Controls.Add(btnLogin);
        Controls.Add(chkPassword);
        Controls.Add(txtPassword);
        Controls.Add(lblPassword);
        Controls.Add(txtUsername);
        Controls.Add(lblUsername);
        Controls.Add(lblSubtitle);
        Controls.Add(lblTitle);
        Controls.Add(lblClose);
        Controls.Add(pnlSidebar);
        Icon = (Icon)resources.GetObject("$this.Icon");
        MaximizeBox = false;
        Name = "LoginForm";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Login page";
        pnlSidebar.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
        ResumeLayout(false);
        PerformLayout();
    }

    #endregion

    private Panel pnlSidebar;
    private Panel pnlAccent;
    private Label lblBrand;
    private Label lblTagline;
    private Label lblClose;
    private Label lblTitle;
    private Label lblSubtitle;
    private Label lblUsername;
    private TextBox txtUsername;
    private Label lblPassword;
    private TextBox txtPassword;
    private CheckBox chkPassword;
    private Button btnLogin;
    private LinkLabel lnkRegister;
    private PictureBox pictureBox1;
}
