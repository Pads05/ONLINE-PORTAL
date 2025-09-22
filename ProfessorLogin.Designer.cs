namespace ONLINE_SYSTEM
{
    partial class ProfessorLogin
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
            this.guna2CustomGradientPanel1 = new Guna.UI2.WinForms.Guna2CustomGradientPanel();
            this.guna2Panel3 = new Guna.UI2.WinForms.Guna2Panel();
            this.label1 = new System.Windows.Forms.Label();
            this.showpass = new System.Windows.Forms.CheckBox();
            this.lbl_forgotpass = new System.Windows.Forms.Label();
            this.btn_signin = new Guna.UI2.WinForms.Guna2Button();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.txt_professorpass = new System.Windows.Forms.TextBox();
            this.txt_professoremail = new System.Windows.Forms.TextBox();
            this.btn_back = new Guna.UI2.WinForms.Guna2Button();
            this.pictureBox2 = new System.Windows.Forms.PictureBox();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.btn_studentsignup = new Guna.UI2.WinForms.Guna2Button();
            this.btn_studentlogin = new Guna.UI2.WinForms.Guna2Button();
            this.lblSpecial = new System.Windows.Forms.Label();
            this.lblDigit = new System.Windows.Forms.Label();
            this.lblUpperLower = new System.Windows.Forms.Label();
            this.lblLength = new System.Windows.Forms.Label();
            this.ckb_rememberme = new System.Windows.Forms.CheckBox();
            this.guna2CustomGradientPanel1.SuspendLayout();
            this.guna2Panel3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // guna2CustomGradientPanel1
            // 
            this.guna2CustomGradientPanel1.BorderRadius = 10;
            this.guna2CustomGradientPanel1.Controls.Add(this.guna2Panel3);
            this.guna2CustomGradientPanel1.FillColor2 = System.Drawing.Color.FromArgb(((int)(((byte)(16)))), ((int)(((byte)(85)))), ((int)(((byte)(147)))));
            this.guna2CustomGradientPanel1.FillColor3 = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(223)))), ((int)(((byte)(32)))));
            this.guna2CustomGradientPanel1.Location = new System.Drawing.Point(-63, -24);
            this.guna2CustomGradientPanel1.Name = "guna2CustomGradientPanel1";
            this.guna2CustomGradientPanel1.Size = new System.Drawing.Size(3050, 1080);
            this.guna2CustomGradientPanel1.TabIndex = 17;
            // 
            // guna2Panel3
            // 
            this.guna2Panel3.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.guna2Panel3.BackColor = System.Drawing.Color.Transparent;
            this.guna2Panel3.BorderColor = System.Drawing.Color.Transparent;
            this.guna2Panel3.BorderRadius = 50;
            this.guna2Panel3.Controls.Add(this.ckb_rememberme);
            this.guna2Panel3.Controls.Add(this.lblSpecial);
            this.guna2Panel3.Controls.Add(this.lblDigit);
            this.guna2Panel3.Controls.Add(this.lblUpperLower);
            this.guna2Panel3.Controls.Add(this.lblLength);
            this.guna2Panel3.Controls.Add(this.btn_studentsignup);
            this.guna2Panel3.Controls.Add(this.btn_studentlogin);
            this.guna2Panel3.Controls.Add(this.btn_back);
            this.guna2Panel3.Controls.Add(this.label1);
            this.guna2Panel3.Controls.Add(this.showpass);
            this.guna2Panel3.Controls.Add(this.lbl_forgotpass);
            this.guna2Panel3.Controls.Add(this.pictureBox2);
            this.guna2Panel3.Controls.Add(this.pictureBox1);
            this.guna2Panel3.Controls.Add(this.btn_signin);
            this.guna2Panel3.Controls.Add(this.label3);
            this.guna2Panel3.Controls.Add(this.label4);
            this.guna2Panel3.Controls.Add(this.txt_professorpass);
            this.guna2Panel3.Controls.Add(this.txt_professoremail);
            this.guna2Panel3.FillColor = System.Drawing.Color.White;
            this.guna2Panel3.Location = new System.Drawing.Point(543, 292);
            this.guna2Panel3.Name = "guna2Panel3";
            this.guna2Panel3.Size = new System.Drawing.Size(825, 654);
            this.guna2Panel3.TabIndex = 21;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.ForeColor = System.Drawing.SystemColors.GrayText;
            this.label1.Location = new System.Drawing.Point(195, 117);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(421, 16);
            this.label1.TabIndex = 37;
            this.label1.Text = "Account locked after 3 failed attempts. Redirecting to password reset...";
            // 
            // showpass
            // 
            this.showpass.AutoSize = true;
            this.showpass.Location = new System.Drawing.Point(630, 261);
            this.showpass.Name = "showpass";
            this.showpass.Size = new System.Drawing.Size(125, 20);
            this.showpass.TabIndex = 36;
            this.showpass.Text = "Show Password";
            this.showpass.UseVisualStyleBackColor = true;
            this.showpass.CheckedChanged += new System.EventHandler(this.showpass_CheckedChanged);
            // 
            // lbl_forgotpass
            // 
            this.lbl_forgotpass.AutoSize = true;
            this.lbl_forgotpass.ForeColor = System.Drawing.SystemColors.MenuHighlight;
            this.lbl_forgotpass.Location = new System.Drawing.Point(500, 316);
            this.lbl_forgotpass.Name = "lbl_forgotpass";
            this.lbl_forgotpass.Size = new System.Drawing.Size(116, 16);
            this.lbl_forgotpass.TabIndex = 35;
            this.lbl_forgotpass.Text = "Forgot Password?";
            this.lbl_forgotpass.Click += new System.EventHandler(this.lbl_forgotpass_Click);
            // 
            // btn_signin
            // 
            this.btn_signin.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.btn_signin.BackColor = System.Drawing.Color.Transparent;
            this.btn_signin.BorderColor = System.Drawing.Color.Transparent;
            this.btn_signin.BorderRadius = 20;
            this.btn_signin.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btn_signin.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btn_signin.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btn_signin.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btn_signin.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(16)))), ((int)(((byte)(30)))), ((int)(((byte)(53)))));
            this.btn_signin.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_signin.ForeColor = System.Drawing.Color.White;
            this.btn_signin.Location = new System.Drawing.Point(339, 485);
            this.btn_signin.Name = "btn_signin";
            this.btn_signin.Size = new System.Drawing.Size(176, 45);
            this.btn_signin.TabIndex = 30;
            this.btn_signin.Text = "Sign In";
            this.btn_signin.Click += new System.EventHandler(this.btn_signin_Click);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.BackColor = System.Drawing.Color.Transparent;
            this.label3.Location = new System.Drawing.Point(225, 181);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(44, 16);
            this.label3.TabIndex = 21;
            this.label3.Text = "Email:";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.BackColor = System.Drawing.Color.Transparent;
            this.label4.Location = new System.Drawing.Point(225, 242);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(70, 16);
            this.label4.TabIndex = 22;
            this.label4.Text = "Password:";
            // 
            // txt_professorpass
            // 
            this.txt_professorpass.Location = new System.Drawing.Point(224, 261);
            this.txt_professorpass.Name = "txt_professorpass";
            this.txt_professorpass.PasswordChar = '●';
            this.txt_professorpass.ShortcutsEnabled = false;
            this.txt_professorpass.Size = new System.Drawing.Size(392, 22);
            this.txt_professorpass.TabIndex = 24;
            // 
            // txt_professoremail
            // 
            this.txt_professoremail.Location = new System.Drawing.Point(224, 200);
            this.txt_professoremail.Name = "txt_professoremail";
            this.txt_professoremail.Size = new System.Drawing.Size(392, 22);
            this.txt_professoremail.TabIndex = 23;
            // 
            // btn_back
            // 
            this.btn_back.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.btn_back.BackColor = System.Drawing.Color.Transparent;
            this.btn_back.BackgroundImage = global::ONLINE_SYSTEM.Properties.Resources.left_arrow;
            this.btn_back.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.btn_back.BorderColor = System.Drawing.Color.Transparent;
            this.btn_back.BorderRadius = 20;
            this.btn_back.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btn_back.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btn_back.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btn_back.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btn_back.FillColor = System.Drawing.Color.Transparent;
            this.btn_back.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_back.ForeColor = System.Drawing.Color.White;
            this.btn_back.Location = new System.Drawing.Point(36, 51);
            this.btn_back.Name = "btn_back";
            this.btn_back.Size = new System.Drawing.Size(58, 35);
            this.btn_back.TabIndex = 38;
            this.btn_back.Click += new System.EventHandler(this.btn_back_Click);
            // 
            // pictureBox2
            // 
            this.pictureBox2.Image = global::ONLINE_SYSTEM.Properties.Resources._lock;
            this.pictureBox2.Location = new System.Drawing.Point(193, 258);
            this.pictureBox2.Name = "pictureBox2";
            this.pictureBox2.Size = new System.Drawing.Size(26, 23);
            this.pictureBox2.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox2.TabIndex = 32;
            this.pictureBox2.TabStop = false;
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = global::ONLINE_SYSTEM.Properties.Resources.mail;
            this.pictureBox1.Location = new System.Drawing.Point(193, 199);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(26, 23);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox1.TabIndex = 31;
            this.pictureBox1.TabStop = false;
            // 
            // btn_studentsignup
            // 
            this.btn_studentsignup.BackColor = System.Drawing.Color.Transparent;
            this.btn_studentsignup.BorderRadius = 20;
            this.btn_studentsignup.BorderThickness = 1;
            this.btn_studentsignup.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btn_studentsignup.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btn_studentsignup.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btn_studentsignup.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btn_studentsignup.FillColor = System.Drawing.Color.White;
            this.btn_studentsignup.Font = new System.Drawing.Font("Segoe UI", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_studentsignup.ForeColor = System.Drawing.Color.Black;
            this.btn_studentsignup.Location = new System.Drawing.Point(224, 41);
            this.btn_studentsignup.Name = "btn_studentsignup";
            this.btn_studentsignup.Size = new System.Drawing.Size(182, 45);
            this.btn_studentsignup.TabIndex = 40;
            this.btn_studentsignup.Text = "Sign Up";
            this.btn_studentsignup.Click += new System.EventHandler(this.btn_studentsignup_Click);
            // 
            // btn_studentlogin
            // 
            this.btn_studentlogin.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.btn_studentlogin.BackColor = System.Drawing.Color.Transparent;
            this.btn_studentlogin.BorderColor = System.Drawing.Color.Transparent;
            this.btn_studentlogin.BorderRadius = 20;
            this.btn_studentlogin.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btn_studentlogin.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btn_studentlogin.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btn_studentlogin.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btn_studentlogin.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(16)))), ((int)(((byte)(30)))), ((int)(((byte)(53)))));
            this.btn_studentlogin.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_studentlogin.ForeColor = System.Drawing.Color.White;
            this.btn_studentlogin.Location = new System.Drawing.Point(412, 41);
            this.btn_studentlogin.Name = "btn_studentlogin";
            this.btn_studentlogin.Size = new System.Drawing.Size(182, 45);
            this.btn_studentlogin.TabIndex = 39;
            this.btn_studentlogin.Text = "Sign In";
            // 
            // lblSpecial
            // 
            this.lblSpecial.AutoSize = true;
            this.lblSpecial.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSpecial.ForeColor = System.Drawing.Color.Firebrick;
            this.lblSpecial.Location = new System.Drawing.Point(224, 372);
            this.lblSpecial.Name = "lblSpecial";
            this.lblSpecial.Size = new System.Drawing.Size(48, 20);
            this.lblSpecial.TabIndex = 58;
            this.lblSpecial.Text = "label8";
            // 
            // lblDigit
            // 
            this.lblDigit.AutoSize = true;
            this.lblDigit.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDigit.ForeColor = System.Drawing.Color.Firebrick;
            this.lblDigit.Location = new System.Drawing.Point(224, 342);
            this.lblDigit.Name = "lblDigit";
            this.lblDigit.Size = new System.Drawing.Size(48, 20);
            this.lblDigit.TabIndex = 57;
            this.lblDigit.Text = "label7";
            // 
            // lblUpperLower
            // 
            this.lblUpperLower.AutoSize = true;
            this.lblUpperLower.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblUpperLower.ForeColor = System.Drawing.Color.Firebrick;
            this.lblUpperLower.Location = new System.Drawing.Point(225, 313);
            this.lblUpperLower.Name = "lblUpperLower";
            this.lblUpperLower.Size = new System.Drawing.Size(48, 20);
            this.lblUpperLower.TabIndex = 56;
            this.lblUpperLower.Text = "label6";
            // 
            // lblLength
            // 
            this.lblLength.AutoSize = true;
            this.lblLength.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblLength.ForeColor = System.Drawing.Color.Firebrick;
            this.lblLength.Location = new System.Drawing.Point(224, 286);
            this.lblLength.Name = "lblLength";
            this.lblLength.Size = new System.Drawing.Size(48, 20);
            this.lblLength.TabIndex = 55;
            this.lblLength.Text = "label2";
            // 
            // ckb_rememberme
            // 
            this.ckb_rememberme.AutoSize = true;
            this.ckb_rememberme.BackColor = System.Drawing.Color.Transparent;
            this.ckb_rememberme.Location = new System.Drawing.Point(497, 286);
            this.ckb_rememberme.Name = "ckb_rememberme";
            this.ckb_rememberme.Size = new System.Drawing.Size(119, 20);
            this.ckb_rememberme.TabIndex = 59;
            this.ckb_rememberme.Text = "Remember Me";
            this.ckb_rememberme.UseVisualStyleBackColor = false;
            // 
            // ProfessorLogin
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1924, 1033);
            this.Controls.Add(this.guna2CustomGradientPanel1);
            this.Name = "ProfessorLogin";
            this.Text = "ProfessorLogin";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.guna2CustomGradientPanel1.ResumeLayout(false);
            this.guna2Panel3.ResumeLayout(false);
            this.guna2Panel3.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private Guna.UI2.WinForms.Guna2CustomGradientPanel guna2CustomGradientPanel1;
        private Guna.UI2.WinForms.Guna2Panel guna2Panel3;
        private Guna.UI2.WinForms.Guna2Button btn_back;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.CheckBox showpass;
        private System.Windows.Forms.Label lbl_forgotpass;
        private System.Windows.Forms.PictureBox pictureBox2;
        private System.Windows.Forms.PictureBox pictureBox1;
        private Guna.UI2.WinForms.Guna2Button btn_signin;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox txt_professorpass;
        private System.Windows.Forms.TextBox txt_professoremail;
        private Guna.UI2.WinForms.Guna2Button btn_studentsignup;
        private Guna.UI2.WinForms.Guna2Button btn_studentlogin;
        private System.Windows.Forms.Label lblSpecial;
        private System.Windows.Forms.Label lblDigit;
        private System.Windows.Forms.Label lblUpperLower;
        private System.Windows.Forms.Label lblLength;
        private System.Windows.Forms.CheckBox ckb_rememberme;
    }
}