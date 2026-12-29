namespace personalExpence
{
    partial class registorform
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(registorform));
            panel1 = new Panel();
            register_loginbtn = new Button();
            label6 = new Label();
            label2 = new Label();
            pictureBox1 = new PictureBox();
            register_showpass = new CheckBox();
            register_btn = new Button();
            label5 = new Label();
            register_password = new TextBox();
            register_username = new TextBox();
            label4 = new Label();
            label3 = new Label();
            close = new Label();
            label1 = new Label();
            register_cpassword = new TextBox();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BackColor = Color.DeepSkyBlue;
            panel1.Controls.Add(register_loginbtn);
            panel1.Controls.Add(label6);
            panel1.Controls.Add(label2);
            panel1.Controls.Add(pictureBox1);
            panel1.Dock = DockStyle.Left;
            panel1.Font = new Font("Tahoma", 16F, FontStyle.Regular, GraphicsUnit.Point, 0);
            panel1.ForeColor = SystemColors.ActiveCaptionText;
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(403, 534);
            panel1.TabIndex = 9;
            // 
            // register_loginbtn
            // 
            register_loginbtn.BackColor = Color.DeepSkyBlue;
            register_loginbtn.FlatAppearance.BorderColor = Color.White;
            register_loginbtn.FlatAppearance.BorderSize = 0;
            register_loginbtn.FlatAppearance.MouseDownBackColor = Color.DeepSkyBlue;
            register_loginbtn.FlatAppearance.MouseOverBackColor = Color.Aqua;
            register_loginbtn.FlatStyle = FlatStyle.Popup;
            register_loginbtn.Font = new Font("Tahoma", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            register_loginbtn.Location = new Point(12, 466);
            register_loginbtn.Name = "register_loginbtn";
            register_loginbtn.Size = new Size(349, 34);
            register_loginbtn.TabIndex = 9;
            register_loginbtn.Text = "SIGN IN";
            register_loginbtn.UseVisualStyleBackColor = false;
            register_loginbtn.Click += logon_signupbtn_Click;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Tahoma", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label6.Location = new Point(116, 426);
            label6.Name = "label6";
            label6.Size = new Size(134, 24);
            label6.TabIndex = 9;
            label6.Text = "SIGN IN HERE";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(51, 230);
            label2.Name = "label2";
            label2.Size = new Size(292, 39);
            label2.TabIndex = 1;
            label2.Text = "EXPENCE TRACKER";
            // 
            // pictureBox1
            // 
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(150, 107);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(100, 100);
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.TabIndex = 0;
            pictureBox1.TabStop = false;
            // 
            // register_showpass
            // 
            register_showpass.AutoSize = true;
            register_showpass.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            register_showpass.Location = new Point(671, 366);
            register_showpass.Name = "register_showpass";
            register_showpass.Size = new Size(162, 29);
            register_showpass.TabIndex = 17;
            register_showpass.Text = "Show Password";
            register_showpass.UseVisualStyleBackColor = true;
            register_showpass.CheckedChanged += logon_showpass_CheckedChanged;
            // 
            // register_btn
            // 
            register_btn.BackColor = Color.DeepSkyBlue;
            register_btn.FlatAppearance.BorderSize = 0;
            register_btn.FlatAppearance.MouseDownBackColor = Color.DeepSkyBlue;
            register_btn.FlatAppearance.MouseOverBackColor = Color.DeepSkyBlue;
            register_btn.Font = new Font("Tahoma", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            register_btn.Location = new Point(421, 438);
            register_btn.Name = "register_btn";
            register_btn.Size = new Size(112, 34);
            register_btn.TabIndex = 16;
            register_btn.Text = "SIGNUP";
            register_btn.UseVisualStyleBackColor = false;
            register_btn.Click += logon_btn_Click;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Tahoma", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label5.Location = new Point(421, 210);
            label5.Name = "label5";
            label5.Size = new Size(94, 24);
            label5.TabIndex = 15;
            label5.Text = "password";
            label5.Click += label5_Click;
            // 
            // register_password
            // 
            register_password.Font = new Font("Segoe UI", 14F, FontStyle.Regular, GraphicsUnit.Point, 0);
            register_password.Location = new Point(421, 237);
            register_password.Name = "register_password";
            register_password.Size = new Size(412, 45);
            register_password.TabIndex = 14;
            // 
            // register_username
            // 
            register_username.Font = new Font("Segoe UI", 14F, FontStyle.Regular, GraphicsUnit.Point, 0);
            register_username.Location = new Point(421, 150);
            register_username.Name = "register_username";
            register_username.Size = new Size(412, 45);
            register_username.TabIndex = 13;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Tahoma", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label4.Location = new Point(421, 123);
            label4.Name = "label4";
            label4.Size = new Size(98, 24);
            label4.TabIndex = 12;
            label4.Text = "username";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Tahoma", 14F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label3.Location = new Point(562, 66);
            label3.Name = "label3";
            label3.Size = new Size(142, 34);
            label3.TabIndex = 11;
            label3.Text = "REGISTER";
            // 
            // close
            // 
            close.AutoSize = true;
            close.Cursor = Cursors.Hand;
            close.Font = new Font("Arial Narrow", 11F, FontStyle.Regular, GraphicsUnit.Point, 0);
            close.Location = new Point(823, 9);
            close.Name = "close";
            close.Size = new Size(21, 26);
            close.TabIndex = 10;
            close.Text = "x";
            close.Click += close_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Tahoma", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.Location = new Point(421, 288);
            label1.Name = "label1";
            label1.Size = new Size(166, 24);
            label1.TabIndex = 19;
            label1.Text = "confirm password";
            // 
            // register_cpassword
            // 
            register_cpassword.Font = new Font("Segoe UI", 14F, FontStyle.Regular, GraphicsUnit.Point, 0);
            register_cpassword.Location = new Point(421, 315);
            register_cpassword.Name = "register_cpassword";
            register_cpassword.Size = new Size(412, 45);
            register_cpassword.TabIndex = 18;
            // 
            // registorform
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(856, 534);
            Controls.Add(label1);
            Controls.Add(register_cpassword);
            Controls.Add(panel1);
            Controls.Add(register_showpass);
            Controls.Add(register_btn);
            Controls.Add(label5);
            Controls.Add(register_password);
            Controls.Add(register_username);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(close);
            FormBorderStyle = FormBorderStyle.None;
            Name = "registorform";
            Text = "registorform";
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel panel1;
        private Button register_loginbtn;
        private Label label6;
        private Label label2;
        private PictureBox pictureBox1;
        private CheckBox register_showpass;
        private Button register_btn;
        private Label label5;
        private TextBox register_password;
        private TextBox register_username;
        private Label label4;
        private Label label3;
        private Label close;
        private Label label1;
        private TextBox register_cpassword;
    }
}