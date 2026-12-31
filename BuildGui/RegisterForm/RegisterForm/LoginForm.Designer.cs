namespace RegisterForm
{
    partial class LoginForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(LoginForm));
            lnklbl_login_create = new LinkLabel();
            lblsubtitle_dont = new Label();
            btnlogin_signin = new Button();
            chklogin_showpass = new CheckBox();
            txtlogin_pass = new TextBox();
            lbllogin_pass = new Label();
            txtlogin_username = new TextBox();
            lblsubtitle_signin = new Label();
            lbllogin_close = new Label();
            lbltitle_welcome = new Label();
            lblregister_subtitle_take = new Label();
            lblregister_title = new Label();
            register_picbox = new PictureBox();
            lbllogin_username = new Label();
            panel1 = new Panel();
            ((System.ComponentModel.ISupportInitialize)register_picbox).BeginInit();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // lnklbl_login_create
            // 
            lnklbl_login_create.ActiveLinkColor = Color.FromArgb(15, 118, 110);
            lnklbl_login_create.AutoSize = true;
            lnklbl_login_create.Cursor = Cursors.Hand;
            lnklbl_login_create.LinkBehavior = LinkBehavior.NeverUnderline;
            lnklbl_login_create.LinkColor = Color.FromArgb(13, 148, 136);
            lnklbl_login_create.Location = new Point(435, 348);
            lnklbl_login_create.Margin = new Padding(2, 0, 2, 0);
            lnklbl_login_create.Name = "lnklbl_login_create";
            lnklbl_login_create.Size = new Size(83, 20);
            lnklbl_login_create.TabIndex = 27;
            lnklbl_login_create.TabStop = true;
            lnklbl_login_create.Text = "Create One";
            lnklbl_login_create.LinkClicked += lnklbl_login_create_LinkClicked;
            // 
            // lblsubtitle_dont
            // 
            lblsubtitle_dont.AutoSize = true;
            lblsubtitle_dont.ForeColor = Color.FromArgb(100, 116, 139);
            lblsubtitle_dont.Location = new Point(283, 348);
            lblsubtitle_dont.Margin = new Padding(2, 0, 2, 0);
            lblsubtitle_dont.Name = "lblsubtitle_dont";
            lblsubtitle_dont.Size = new Size(163, 20);
            lblsubtitle_dont.TabIndex = 26;
            lblsubtitle_dont.Text = "Don't have an account?";
            // 
            // btnlogin_signin
            // 
            btnlogin_signin.BackColor = Color.FromArgb(13, 148, 136);
            btnlogin_signin.Cursor = Cursors.Hand;
            btnlogin_signin.FlatAppearance.BorderSize = 0;
            btnlogin_signin.FlatAppearance.MouseDownBackColor = Color.FromArgb(13, 148, 136);
            btnlogin_signin.FlatAppearance.MouseOverBackColor = Color.FromArgb(13, 148, 136);
            btnlogin_signin.FlatStyle = FlatStyle.Flat;
            btnlogin_signin.Font = new Font("Segoe UI", 11F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnlogin_signin.ForeColor = Color.White;
            btnlogin_signin.Location = new Point(283, 300);
            btnlogin_signin.Margin = new Padding(2);
            btnlogin_signin.Name = "btnlogin_signin";
            btnlogin_signin.Size = new Size(294, 35);
            btnlogin_signin.TabIndex = 25;
            btnlogin_signin.Text = "Sign In";
            btnlogin_signin.UseVisualStyleBackColor = false;
            btnlogin_signin.Click += btnlogin_signin_Click;
            // 
            // chklogin_showpass
            // 
            chklogin_showpass.AutoSize = true;
            chklogin_showpass.ForeColor = Color.FromArgb(100, 116, 139);
            chklogin_showpass.Location = new Point(282, 262);
            chklogin_showpass.Margin = new Padding(2);
            chklogin_showpass.Name = "chklogin_showpass";
            chklogin_showpass.Size = new Size(132, 24);
            chklogin_showpass.TabIndex = 24;
            chklogin_showpass.Text = "Show Password";
            chklogin_showpass.UseVisualStyleBackColor = true;
            chklogin_showpass.CheckedChanged += chklogin_showpass_CheckedChanged;
            // 
            // txtlogin_pass
            // 
            txtlogin_pass.BackColor = Color.FromArgb(241, 245, 249);
            txtlogin_pass.BorderStyle = BorderStyle.FixedSingle;
            txtlogin_pass.Cursor = Cursors.IBeam;
            txtlogin_pass.Font = new Font("Segoe UI", 11F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtlogin_pass.Location = new Point(282, 228);
            txtlogin_pass.Margin = new Padding(2);
            txtlogin_pass.Name = "txtlogin_pass";
            txtlogin_pass.Size = new Size(295, 32);
            txtlogin_pass.TabIndex = 21;
            txtlogin_pass.TextChanged += txtlogin_pass_TextChanged;
            // 
            // lbllogin_pass
            // 
            lbllogin_pass.AutoSize = true;
            lbllogin_pass.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lbllogin_pass.Location = new Point(282, 205);
            lbllogin_pass.Margin = new Padding(2, 0, 2, 0);
            lbllogin_pass.Name = "lbllogin_pass";
            lbllogin_pass.Size = new Size(76, 20);
            lbllogin_pass.TabIndex = 20;
            lbllogin_pass.Text = "Password";
            // 
            // txtlogin_username
            // 
            txtlogin_username.BackColor = Color.FromArgb(241, 245, 249);
            txtlogin_username.BorderStyle = BorderStyle.FixedSingle;
            txtlogin_username.Cursor = Cursors.IBeam;
            txtlogin_username.Font = new Font("Segoe UI", 11F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtlogin_username.Location = new Point(282, 163);
            txtlogin_username.Margin = new Padding(2);
            txtlogin_username.Name = "txtlogin_username";
            txtlogin_username.Size = new Size(295, 32);
            txtlogin_username.TabIndex = 19;
            txtlogin_username.TextChanged += txtlogin_username_TextChanged;
            // 
            // lblsubtitle_signin
            // 
            lblsubtitle_signin.AutoSize = true;
            lblsubtitle_signin.Font = new Font("Segoe UI", 9.5F);
            lblsubtitle_signin.ForeColor = Color.FromArgb(100, 116, 139);
            lblsubtitle_signin.Location = new Point(274, 89);
            lblsubtitle_signin.Margin = new Padding(2, 0, 2, 0);
            lblsubtitle_signin.Name = "lblsubtitle_signin";
            lblsubtitle_signin.Size = new Size(327, 21);
            lblsubtitle_signin.TabIndex = 17;
            lblsubtitle_signin.Text = "Sign in to manage your income and expenses.";
            // 
            // lbllogin_close
            // 
            lbllogin_close.AutoSize = true;
            lbllogin_close.Cursor = Cursors.Hand;
            lbllogin_close.Font = new Font("Arial Rounded MT Bold", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lbllogin_close.Location = new Point(607, 9);
            lbllogin_close.Margin = new Padding(2, 0, 2, 0);
            lbllogin_close.Name = "lbllogin_close";
            lbllogin_close.Size = new Size(22, 23);
            lbllogin_close.TabIndex = 16;
            lbllogin_close.Text = "X";
            lbllogin_close.Click += lbllogin_close_Click;
            // 
            // lbltitle_welcome
            // 
            lbltitle_welcome.AutoSize = true;
            lbltitle_welcome.Font = new Font("Segoe UI", 22F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lbltitle_welcome.Location = new Point(301, 39);
            lbltitle_welcome.Margin = new Padding(2, 0, 2, 0);
            lbltitle_welcome.Name = "lbltitle_welcome";
            lbltitle_welcome.Size = new Size(276, 50);
            lbltitle_welcome.TabIndex = 15;
            lbltitle_welcome.Text = "Welcome back";
            // 
            // lblregister_subtitle_take
            // 
            lblregister_subtitle_take.AutoSize = true;
            lblregister_subtitle_take.Font = new Font("Segoe UI", 9.5F);
            lblregister_subtitle_take.ForeColor = Color.FromArgb(203, 213, 225);
            lblregister_subtitle_take.Location = new Point(32, 300);
            lblregister_subtitle_take.Margin = new Padding(2, 0, 2, 0);
            lblregister_subtitle_take.Name = "lblregister_subtitle_take";
            lblregister_subtitle_take.Size = new Size(165, 63);
            lblregister_subtitle_take.TabIndex = 2;
            lblregister_subtitle_take.Text = "Take control of your\r\nincome, spending, and\r\nsavings.";
            // 
            // lblregister_title
            // 
            lblregister_title.AutoSize = true;
            lblregister_title.Font = new Font("Segoe UI", 20F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblregister_title.ForeColor = Color.White;
            lblregister_title.Location = new Point(32, 208);
            lblregister_title.Margin = new Padding(2, 0, 2, 0);
            lblregister_title.Name = "lblregister_title";
            lblregister_title.Size = new Size(150, 92);
            lblregister_title.TabIndex = 1;
            lblregister_title.Text = "Expense\r\nTracker";
            // 
            // register_picbox
            // 
            register_picbox.Image = (Image)resources.GetObject("register_picbox.Image");
            register_picbox.Location = new Point(32, 63);
            register_picbox.Margin = new Padding(2);
            register_picbox.Name = "register_picbox";
            register_picbox.Size = new Size(176, 144);
            register_picbox.SizeMode = PictureBoxSizeMode.Zoom;
            register_picbox.TabIndex = 0;
            register_picbox.TabStop = false;
            // 
            // lbllogin_username
            // 
            lbllogin_username.AutoSize = true;
            lbllogin_username.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lbllogin_username.Location = new Point(282, 140);
            lbllogin_username.Margin = new Padding(2, 0, 2, 0);
            lbllogin_username.Name = "lbllogin_username";
            lbllogin_username.Size = new Size(80, 20);
            lbllogin_username.TabIndex = 18;
            lbllogin_username.Text = "Username";
            // 
            // panel1
            // 
            panel1.BackColor = Color.FromArgb(15, 23, 42);
            panel1.Controls.Add(lblregister_subtitle_take);
            panel1.Controls.Add(lblregister_title);
            panel1.Controls.Add(register_picbox);
            panel1.Dock = DockStyle.Left;
            panel1.Location = new Point(0, 0);
            panel1.Margin = new Padding(2);
            panel1.Name = "panel1";
            panel1.Size = new Size(264, 430);
            panel1.TabIndex = 14;
            // 
            // LoginForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(640, 430);
            Controls.Add(lnklbl_login_create);
            Controls.Add(lblsubtitle_dont);
            Controls.Add(btnlogin_signin);
            Controls.Add(chklogin_showpass);
            Controls.Add(txtlogin_pass);
            Controls.Add(lbllogin_pass);
            Controls.Add(txtlogin_username);
            Controls.Add(lblsubtitle_signin);
            Controls.Add(lbllogin_close);
            Controls.Add(lbltitle_welcome);
            Controls.Add(lbllogin_username);
            Controls.Add(panel1);
            FormBorderStyle = FormBorderStyle.None;
            Margin = new Padding(2);
            Name = "LoginForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Login";
            ((System.ComponentModel.ISupportInitialize)register_picbox).EndInit();
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private LinkLabel lnklbl_login_create;
        private Label lblsubtitle_dont;
        private Button btnlogin_signin;
        private CheckBox chklogin_showpass;
        private TextBox txtlogin_pass;
        private Label lbllogin_pass;
        private TextBox txtlogin_username;
        private Label lblsubtitle_signin;
        private Label lbllogin_close;
        private Label lbltitle_welcome;
        private Label lblregister_subtitle_take;
        private Label lblregister_title;
        private PictureBox register_picbox;
        private Label lbllogin_username;
        private Panel panel1;
    }
}