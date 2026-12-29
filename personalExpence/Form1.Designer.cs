namespace personalExpence
{
    partial class Form1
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            panel1 = new Panel();
            logon_signupbtn = new Button();
            label6 = new Label();
            label2 = new Label();
            pictureBox1 = new PictureBox();
            close = new Label();
            label3 = new Label();
            label4 = new Label();
            login_username = new TextBox();
            login_password = new TextBox();
            label5 = new Label();
            logon_btn = new Button();
            logon_showpass = new CheckBox();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BackColor = Color.DeepSkyBlue;
            panel1.Controls.Add(logon_signupbtn);
            panel1.Controls.Add(label6);
            panel1.Controls.Add(label2);
            panel1.Controls.Add(pictureBox1);
            panel1.Dock = DockStyle.Left;
            panel1.Font = new Font("Tahoma", 16F, FontStyle.Regular, GraphicsUnit.Point, 0);
            panel1.ForeColor = SystemColors.ActiveCaptionText;
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(403, 560);
            panel1.TabIndex = 0;
            // 
            // logon_signupbtn
            // 
            logon_signupbtn.BackColor = Color.DeepSkyBlue;
            logon_signupbtn.FlatAppearance.BorderColor = Color.White;
            logon_signupbtn.FlatAppearance.BorderSize = 0;
            logon_signupbtn.FlatAppearance.MouseDownBackColor = Color.DeepSkyBlue;
            logon_signupbtn.FlatAppearance.MouseOverBackColor = Color.Aqua;
            logon_signupbtn.FlatStyle = FlatStyle.Popup;
            logon_signupbtn.Font = new Font("Tahoma", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            logon_signupbtn.Location = new Point(26, 484);
            logon_signupbtn.Name = "logon_signupbtn";
            logon_signupbtn.Size = new Size(349, 34);
            logon_signupbtn.TabIndex = 9;
            logon_signupbtn.Text = "SIGNUP";
            logon_signupbtn.UseVisualStyleBackColor = false;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Tahoma", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label6.Location = new Point(124, 438);
            label6.Name = "label6";
            label6.Size = new Size(153, 24);
            label6.TabIndex = 9;
            label6.Text = "REGISTER HERE";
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
            // close
            // 
            close.AutoSize = true;
            close.Cursor = Cursors.Hand;
            close.Font = new Font("Arial Narrow", 11F, FontStyle.Regular, GraphicsUnit.Point, 0);
            close.Location = new Point(845, 9);
            close.Name = "close";
            close.Size = new Size(21, 26);
            close.TabIndex = 1;
            close.Text = "x";
            close.Click += close_Click;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Tahoma", 14F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label3.Location = new Point(584, 107);
            label3.Name = "label3";
            label3.Size = new Size(117, 34);
            label3.TabIndex = 2;
            label3.Text = "SIGN IN";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Tahoma", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label4.Location = new Point(426, 199);
            label4.Name = "label4";
            label4.Size = new Size(98, 24);
            label4.TabIndex = 3;
            label4.Text = "username";
            label4.Click += label4_Click;
            // 
            // login_username
            // 
            login_username.Font = new Font("Segoe UI", 14F, FontStyle.Regular, GraphicsUnit.Point, 0);
            login_username.Location = new Point(426, 239);
            login_username.Name = "login_username";
            login_username.Size = new Size(412, 45);
            login_username.TabIndex = 4;
            // 
            // login_password
            // 
            login_password.Font = new Font("Segoe UI", 14F, FontStyle.Regular, GraphicsUnit.Point, 0);
            login_password.Location = new Point(426, 349);
            login_password.Name = "login_password";
            login_password.Size = new Size(412, 45);
            login_password.TabIndex = 5;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Tahoma", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label5.Location = new Point(426, 308);
            label5.Name = "label5";
            label5.Size = new Size(94, 24);
            label5.TabIndex = 6;
            label5.Text = "password";
            // 
            // logon_btn
            // 
            logon_btn.BackColor = Color.DeepSkyBlue;
            logon_btn.FlatAppearance.BorderSize = 0;
            logon_btn.FlatAppearance.MouseDownBackColor = Color.DeepSkyBlue;
            logon_btn.FlatAppearance.MouseOverBackColor = Color.DeepSkyBlue;
            logon_btn.Font = new Font("Tahoma", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            logon_btn.Location = new Point(426, 461);
            logon_btn.Name = "logon_btn";
            logon_btn.Size = new Size(112, 34);
            logon_btn.TabIndex = 7;
            logon_btn.Text = "LOGIN";
            logon_btn.UseVisualStyleBackColor = false;
            // 
            // logon_showpass
            // 
            logon_showpass.AutoSize = true;
            logon_showpass.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            logon_showpass.Location = new Point(676, 416);
            logon_showpass.Name = "logon_showpass";
            logon_showpass.Size = new Size(162, 29);
            logon_showpass.TabIndex = 8;
            logon_showpass.Text = "Show Password";
            logon_showpass.UseVisualStyleBackColor = true;
            logon_showpass.CheckedChanged += checkBox1_CheckedChanged;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(878, 560);
            Controls.Add(logon_showpass);
            Controls.Add(logon_btn);
            Controls.Add(label5);
            Controls.Add(login_password);
            Controls.Add(login_username);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(close);
            Controls.Add(panel1);
            FormBorderStyle = FormBorderStyle.None;
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Form1";
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel panel1;
        private PictureBox pictureBox1;
        private Label close;
        private Label label2;
        private Label label3;
        private Label label4;
        private TextBox login_username;
        private TextBox login_password;
        private Label label5;
        private Button logon_btn;
        private CheckBox logon_showpass;
        private Button logon_signupbtn;
        private Label label6;
    }
}
