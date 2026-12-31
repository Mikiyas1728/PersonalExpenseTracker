namespace RegisterForm
{
    partial class Register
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Register));
            panel1 = new Panel();
            lblregister_subtitle_take = new Label();
            lblregister_title = new Label();
            register_picbox = new PictureBox();
            lbltitle_create = new Label();
            lblclose = new Label();
            lblsubtitle_start = new Label();
            lblregister_username = new Label();
            txtregister_username = new TextBox();
            lblregister_pass = new Label();
            txtregister_pass = new TextBox();
            lblregister_cpass = new Label();
            txtregister_cpass = new TextBox();
            chkregister_showpass = new CheckBox();
            btnregister_create = new Button();
            lblsubtitle_already = new Label();
            lnklbl_register_signin = new LinkLabel();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)register_picbox).BeginInit();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BackColor = Color.FromArgb(15, 23, 42);
            panel1.Controls.Add(lblregister_subtitle_take);
            panel1.Controls.Add(lblregister_title);
            panel1.Controls.Add(register_picbox);
            panel1.Dock = DockStyle.Left;
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(330, 538);
            panel1.TabIndex = 0;
            // 
            // lblregister_subtitle_take
            // 
            lblregister_subtitle_take.AutoSize = true;
            lblregister_subtitle_take.Font = new Font("Segoe UI", 9.5F);
            lblregister_subtitle_take.ForeColor = Color.FromArgb(203, 213, 225);
            lblregister_subtitle_take.Location = new Point(40, 375);
            lblregister_subtitle_take.Name = "lblregister_subtitle_take";
            lblregister_subtitle_take.Size = new Size(202, 75);
            lblregister_subtitle_take.TabIndex = 2;
            lblregister_subtitle_take.Text = "Take control of your\r\nincome, spending, and\r\nsavings.";
            // 
            // lblregister_title
            // 
            lblregister_title.AutoSize = true;
            lblregister_title.Font = new Font("Segoe UI", 20F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblregister_title.ForeColor = Color.White;
            lblregister_title.Location = new Point(40, 267);
            lblregister_title.Name = "lblregister_title";
            lblregister_title.Size = new Size(177, 108);
            lblregister_title.TabIndex = 1;
            lblregister_title.Text = "Expense\r\nTracker";
            // 
            // register_picbox
            // 
            register_picbox.Image = (Image)resources.GetObject("register_picbox.Image");
            register_picbox.Location = new Point(40, 79);
            register_picbox.Name = "register_picbox";
            register_picbox.Size = new Size(220, 180);
            register_picbox.SizeMode = PictureBoxSizeMode.Zoom;
            register_picbox.TabIndex = 0;
            register_picbox.TabStop = false;
            // 
            // lbltitle_create
            // 
            lbltitle_create.AutoSize = true;
            lbltitle_create.Font = new Font("Segoe UI", 22F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lbltitle_create.Location = new Point(348, 51);
            lbltitle_create.Name = "lbltitle_create";
            lbltitle_create.Size = new Size(335, 60);
            lbltitle_create.TabIndex = 1;
            lbltitle_create.Text = "Create account";
            // 
            // lblclose
            // 
            lblclose.AutoSize = true;
            lblclose.Cursor = Cursors.Hand;
            lblclose.Font = new Font("Arial Rounded MT Bold", 11F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblclose.Location = new Point(763, 9);
            lblclose.Name = "lblclose";
            lblclose.Size = new Size(25, 26);
            lblclose.TabIndex = 2;
            lblclose.Text = "X";
            lblclose.Click += lblclose_Click;
            // 
            // lblsubtitle_start
            // 
            lblsubtitle_start.AutoSize = true;
            lblsubtitle_start.Font = new Font("Segoe UI", 9.5F);
            lblsubtitle_start.ForeColor = Color.FromArgb(100, 116, 139);
            lblsubtitle_start.Location = new Point(336, 111);
            lblsubtitle_start.Name = "lblsubtitle_start";
            lblsubtitle_start.Size = new Size(390, 25);
            lblsubtitle_start.TabIndex = 3;
            lblsubtitle_start.Text = "Start tracking your daily expenses in minutes.";
            // 
            // lblregister_username
            // 
            lblregister_username.AutoSize = true;
            lblregister_username.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblregister_username.Location = new Point(348, 153);
            lblregister_username.Name = "lblregister_username";
            lblregister_username.Size = new Size(97, 25);
            lblregister_username.TabIndex = 4;
            lblregister_username.Text = "Username";
            // 
            // txtregister_username
            // 
            txtregister_username.BackColor = Color.FromArgb(241, 245, 249);
            txtregister_username.BorderStyle = BorderStyle.FixedSingle;
            txtregister_username.Font = new Font("Segoe UI", 11F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtregister_username.Location = new Point(348, 181);
            txtregister_username.Name = "txtregister_username";
            txtregister_username.Size = new Size(368, 37);
            txtregister_username.TabIndex = 5;
            // 
            // lblregister_pass
            // 
            lblregister_pass.AutoSize = true;
            lblregister_pass.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblregister_pass.Location = new Point(348, 234);
            lblregister_pass.Name = "lblregister_pass";
            lblregister_pass.Size = new Size(92, 25);
            lblregister_pass.TabIndex = 6;
            lblregister_pass.Text = "Password";
            // 
            // txtregister_pass
            // 
            txtregister_pass.BackColor = Color.FromArgb(241, 245, 249);
            txtregister_pass.BorderStyle = BorderStyle.FixedSingle;
            txtregister_pass.Font = new Font("Segoe UI", 11F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtregister_pass.Location = new Point(348, 262);
            txtregister_pass.Name = "txtregister_pass";
            txtregister_pass.Size = new Size(368, 37);
            txtregister_pass.TabIndex = 7;
            // 
            // lblregister_cpass
            // 
            lblregister_cpass.AutoSize = true;
            lblregister_cpass.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblregister_cpass.Location = new Point(348, 312);
            lblregister_cpass.Name = "lblregister_cpass";
            lblregister_cpass.Size = new Size(165, 25);
            lblregister_cpass.TabIndex = 8;
            lblregister_cpass.Text = "Confirm Password";
            // 
            // txtregister_cpass
            // 
            txtregister_cpass.BackColor = Color.FromArgb(241, 245, 249);
            txtregister_cpass.BorderStyle = BorderStyle.FixedSingle;
            txtregister_cpass.Font = new Font("Segoe UI", 11F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtregister_cpass.Location = new Point(348, 340);
            txtregister_cpass.Name = "txtregister_cpass";
            txtregister_cpass.Size = new Size(368, 37);
            txtregister_cpass.TabIndex = 9;
            // 
            // chkregister_showpass
            // 
            chkregister_showpass.AutoSize = true;
            chkregister_showpass.ForeColor = Color.FromArgb(100, 116, 139);
            chkregister_showpass.Location = new Point(348, 381);
            chkregister_showpass.Name = "chkregister_showpass";
            chkregister_showpass.Size = new Size(162, 29);
            chkregister_showpass.TabIndex = 10;
            chkregister_showpass.Text = "Show Password";
            chkregister_showpass.UseVisualStyleBackColor = true;
            // 
            // btnregister_create
            // 
            btnregister_create.BackColor = Color.FromArgb(13, 148, 136);
            btnregister_create.FlatAppearance.BorderSize = 0;
            btnregister_create.FlatAppearance.MouseDownBackColor = Color.FromArgb(13, 148, 136);
            btnregister_create.FlatAppearance.MouseOverBackColor = Color.FromArgb(13, 148, 136);
            btnregister_create.FlatStyle = FlatStyle.Flat;
            btnregister_create.Font = new Font("Segoe UI", 11F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnregister_create.ForeColor = Color.White;
            btnregister_create.Location = new Point(348, 416);
            btnregister_create.Name = "btnregister_create";
            btnregister_create.Size = new Size(368, 44);
            btnregister_create.TabIndex = 11;
            btnregister_create.Text = "Create Account";
            btnregister_create.UseVisualStyleBackColor = false;
            // 
            // lblsubtitle_already
            // 
            lblsubtitle_already.AutoSize = true;
            lblsubtitle_already.ForeColor = Color.FromArgb(100, 116, 139);
            lblsubtitle_already.Location = new Point(348, 463);
            lblsubtitle_already.Name = "lblsubtitle_already";
            lblsubtitle_already.Size = new Size(213, 25);
            lblsubtitle_already.TabIndex = 12;
            lblsubtitle_already.Text = "Already have an account?";
            // 
            // lnklbl_register_signin
            // 
            lnklbl_register_signin.ActiveLinkColor = Color.FromArgb(15, 118, 110);
            lnklbl_register_signin.AutoSize = true;
            lnklbl_register_signin.LinkBehavior = LinkBehavior.NeverUnderline;
            lnklbl_register_signin.LinkColor = Color.FromArgb(13, 148, 136);
            lnklbl_register_signin.Location = new Point(558, 463);
            lnklbl_register_signin.Name = "lnklbl_register_signin";
            lnklbl_register_signin.Size = new Size(66, 25);
            lnklbl_register_signin.TabIndex = 13;
            lnklbl_register_signin.TabStop = true;
            lnklbl_register_signin.Text = "Sign in";
            // 
            // Register
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(800, 538);
            Controls.Add(lnklbl_register_signin);
            Controls.Add(lblsubtitle_already);
            Controls.Add(btnregister_create);
            Controls.Add(chkregister_showpass);
            Controls.Add(txtregister_cpass);
            Controls.Add(lblregister_cpass);
            Controls.Add(txtregister_pass);
            Controls.Add(lblregister_pass);
            Controls.Add(txtregister_username);
            Controls.Add(lblregister_username);
            Controls.Add(lblsubtitle_start);
            Controls.Add(lblclose);
            Controls.Add(lbltitle_create);
            Controls.Add(panel1);
            FormBorderStyle = FormBorderStyle.None;
            Name = "Register";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Register page";
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)register_picbox).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel panel1;
        private PictureBox register_picbox;
        private Label lblclose;
        private Label lblregister_username;
        private TextBox txtregister_username;
        private Label lblregister_pass;
        private TextBox txtregister_pass;
        private Label lblregister_cpass;
        private TextBox txtregister_cpass;
        private CheckBox chkregister_showpass;
        private Button btnregister_create;
        private Label lblsubtitle_already;
        private LinkLabel lnklbl_register_signin;
        private Label lblregister_title;
        private Label lblregister_subtitle_take;
        private Label lbltitle_create;
        private Label lblsubtitle_start;
    }
}
