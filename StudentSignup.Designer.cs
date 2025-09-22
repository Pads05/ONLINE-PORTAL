namespace ONLINE_SYSTEM
{
    partial class StudentSignup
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
            this.dtpBirthday = new System.Windows.Forms.DateTimePicker();
            this.txtFullName = new System.Windows.Forms.TextBox();
            this.txtStudentID = new System.Windows.Forms.TextBox();
            this.txtEmail = new System.Windows.Forms.TextBox();
            this.txtPassword = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.lbl_back = new System.Windows.Forms.Label();
            this.checkbox_showpass = new System.Windows.Forms.CheckBox();
            this.guna2CustomGradientPanel1 = new Guna.UI2.WinForms.Guna2CustomGradientPanel();
            this.guna2Panel3 = new Guna.UI2.WinForms.Guna2Panel();
            this.btn_studentsig = new Guna.UI2.WinForms.Guna2Button();
            this.label9 = new System.Windows.Forms.Label();
            this.btn_studentsignup = new Guna.UI2.WinForms.Guna2Button();
            this.btn_studentlogin = new Guna.UI2.WinForms.Guna2Button();
            this.lblSpecial = new System.Windows.Forms.Label();
            this.lblDigit = new System.Windows.Forms.Label();
            this.lblUpperLower = new System.Windows.Forms.Label();
            this.lblLength = new System.Windows.Forms.Label();
            this.guna2CustomGradientPanel1.SuspendLayout();
            this.guna2Panel3.SuspendLayout();
            this.SuspendLayout();
            // 
            // dtpBirthday
            // 
            this.dtpBirthday.Location = new System.Drawing.Point(612, 228);
            this.dtpBirthday.Name = "dtpBirthday";
            this.dtpBirthday.Size = new System.Drawing.Size(200, 22);
            this.dtpBirthday.TabIndex = 0;
            this.dtpBirthday.Value = new System.DateTime(2025, 9, 21, 10, 35, 0, 0);
            // 
            // txtFullName
            // 
            this.txtFullName.Location = new System.Drawing.Point(612, 185);
            this.txtFullName.Name = "txtFullName";
            this.txtFullName.Size = new System.Drawing.Size(200, 22);
            this.txtFullName.TabIndex = 1;
            // 
            // txtStudentID
            // 
            this.txtStudentID.Location = new System.Drawing.Point(184, 189);
            this.txtStudentID.Name = "txtStudentID";
            this.txtStudentID.Size = new System.Drawing.Size(197, 22);
            this.txtStudentID.TabIndex = 2;
            // 
            // txtEmail
            // 
            this.txtEmail.Location = new System.Drawing.Point(184, 228);
            this.txtEmail.Name = "txtEmail";
            this.txtEmail.Size = new System.Drawing.Size(197, 22);
            this.txtEmail.TabIndex = 4;
            // 
            // txtPassword
            // 
            this.txtPassword.Location = new System.Drawing.Point(184, 265);
            this.txtPassword.Name = "txtPassword";
            this.txtPassword.PasswordChar = '●';
            this.txtPassword.ShortcutsEnabled = false;
            this.txtPassword.Size = new System.Drawing.Size(197, 22);
            this.txtPassword.TabIndex = 5;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(528, 191);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(65, 16);
            this.label1.TabIndex = 6;
            this.label1.Text = "Fullname:";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft YaHei UI", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(46, 195);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(105, 19);
            this.label2.TabIndex = 7;
            this.label2.Text = "Student ID No.:";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(534, 234);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(59, 16);
            this.label3.TabIndex = 8;
            this.label3.Text = "Birthday:";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(108, 231);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(44, 16);
            this.label5.TabIndex = 10;
            this.label5.Text = "Email:";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(83, 271);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(70, 16);
            this.label6.TabIndex = 11;
            this.label6.Text = "Password:";
            // 
            // lbl_back
            // 
            this.lbl_back.Font = new System.Drawing.Font("Microsoft YaHei UI", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_back.Location = new System.Drawing.Point(1809, 39);
            this.lbl_back.Name = "lbl_back";
            this.lbl_back.Size = new System.Drawing.Size(63, 33);
            this.lbl_back.TabIndex = 13;
            this.lbl_back.Text = "Back";
            this.lbl_back.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lbl_back.Click += new System.EventHandler(this.lbl_back_Click);
            // 
            // checkbox_showpass
            // 
            this.checkbox_showpass.AutoSize = true;
            this.checkbox_showpass.Location = new System.Drawing.Point(387, 265);
            this.checkbox_showpass.Name = "checkbox_showpass";
            this.checkbox_showpass.Size = new System.Drawing.Size(125, 20);
            this.checkbox_showpass.TabIndex = 14;
            this.checkbox_showpass.Text = "Show Password";
            this.checkbox_showpass.UseVisualStyleBackColor = true;
            this.checkbox_showpass.CheckedChanged += new System.EventHandler(this.checkbox_showpass_CheckedChanged);
            // 
            // guna2CustomGradientPanel1
            // 
            this.guna2CustomGradientPanel1.Controls.Add(this.guna2Panel3);
            this.guna2CustomGradientPanel1.FillColor2 = System.Drawing.Color.FromArgb(((int)(((byte)(16)))), ((int)(((byte)(85)))), ((int)(((byte)(147)))));
            this.guna2CustomGradientPanel1.FillColor3 = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(223)))), ((int)(((byte)(32)))));
            this.guna2CustomGradientPanel1.Location = new System.Drawing.Point(0, 2);
            this.guna2CustomGradientPanel1.Name = "guna2CustomGradientPanel1";
            this.guna2CustomGradientPanel1.Size = new System.Drawing.Size(1932, 1033);
            this.guna2CustomGradientPanel1.TabIndex = 15;
            // 
            // guna2Panel3
            // 
            this.guna2Panel3.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.guna2Panel3.BackColor = System.Drawing.Color.Transparent;
            this.guna2Panel3.BorderColor = System.Drawing.Color.Transparent;
            this.guna2Panel3.BorderRadius = 50;
            this.guna2Panel3.Controls.Add(this.lblSpecial);
            this.guna2Panel3.Controls.Add(this.lblDigit);
            this.guna2Panel3.Controls.Add(this.lblUpperLower);
            this.guna2Panel3.Controls.Add(this.lblLength);
            this.guna2Panel3.Controls.Add(this.btn_studentsig);
            this.guna2Panel3.Controls.Add(this.dtpBirthday);
            this.guna2Panel3.Controls.Add(this.label9);
            this.guna2Panel3.Controls.Add(this.checkbox_showpass);
            this.guna2Panel3.Controls.Add(this.btn_studentsignup);
            this.guna2Panel3.Controls.Add(this.txtFullName);
            this.guna2Panel3.Controls.Add(this.btn_studentlogin);
            this.guna2Panel3.Controls.Add(this.txtStudentID);
            this.guna2Panel3.Controls.Add(this.txtPassword);
            this.guna2Panel3.Controls.Add(this.label2);
            this.guna2Panel3.Controls.Add(this.txtEmail);
            this.guna2Panel3.Controls.Add(this.label3);
            this.guna2Panel3.Controls.Add(this.label6);
            this.guna2Panel3.Controls.Add(this.label1);
            this.guna2Panel3.Controls.Add(this.label5);
            this.guna2Panel3.FillColor = System.Drawing.Color.White;
            this.guna2Panel3.Location = new System.Drawing.Point(505, 283);
            this.guna2Panel3.Name = "guna2Panel3";
            this.guna2Panel3.Size = new System.Drawing.Size(923, 536);
            this.guna2Panel3.TabIndex = 21;
            this.guna2Panel3.Paint += new System.Windows.Forms.PaintEventHandler(this.guna2Panel3_Paint);
            // 
            // btn_studentsig
            // 
            this.btn_studentsig.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.btn_studentsig.BackColor = System.Drawing.Color.Transparent;
            this.btn_studentsig.BorderColor = System.Drawing.Color.Transparent;
            this.btn_studentsig.BorderRadius = 20;
            this.btn_studentsig.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btn_studentsig.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btn_studentsig.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btn_studentsig.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btn_studentsig.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(16)))), ((int)(((byte)(30)))), ((int)(((byte)(53)))));
            this.btn_studentsig.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_studentsig.ForeColor = System.Drawing.Color.White;
            this.btn_studentsig.Location = new System.Drawing.Point(296, 449);
            this.btn_studentsig.Name = "btn_studentsig";
            this.btn_studentsig.Size = new System.Drawing.Size(274, 45);
            this.btn_studentsig.TabIndex = 30;
            this.btn_studentsig.Text = "Sign Up";
            this.btn_studentsig.Click += new System.EventHandler(this.btn_studentsig_Click);
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.BackColor = System.Drawing.Color.Transparent;
            this.label9.Font = new System.Drawing.Font("SansSerif", 16.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(2)));
            this.label9.Location = new System.Drawing.Point(324, 127);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(222, 32);
            this.label9.TabIndex = 28;
            this.label9.Text = "Create Account";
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
            this.btn_studentsignup.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(16)))), ((int)(((byte)(30)))), ((int)(((byte)(53)))));
            this.btn_studentsignup.Font = new System.Drawing.Font("Segoe UI", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_studentsignup.ForeColor = System.Drawing.Color.WhiteSmoke;
            this.btn_studentsignup.Location = new System.Drawing.Point(231, 37);
            this.btn_studentsignup.Name = "btn_studentsignup";
            this.btn_studentsignup.Size = new System.Drawing.Size(182, 45);
            this.btn_studentsignup.TabIndex = 27;
            this.btn_studentsignup.Text = "Sign Up";
            // 
            // btn_studentlogin
            // 
            this.btn_studentlogin.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.btn_studentlogin.BackColor = System.Drawing.Color.Transparent;
            this.btn_studentlogin.BorderRadius = 20;
            this.btn_studentlogin.BorderThickness = 1;
            this.btn_studentlogin.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btn_studentlogin.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btn_studentlogin.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btn_studentlogin.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btn_studentlogin.FillColor = System.Drawing.Color.White;
            this.btn_studentlogin.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_studentlogin.ForeColor = System.Drawing.Color.Black;
            this.btn_studentlogin.Location = new System.Drawing.Point(450, 36);
            this.btn_studentlogin.Name = "btn_studentlogin";
            this.btn_studentlogin.Size = new System.Drawing.Size(199, 46);
            this.btn_studentlogin.TabIndex = 26;
            this.btn_studentlogin.Text = "Sign In";
            this.btn_studentlogin.Click += new System.EventHandler(this.btn_studentlogin_Click);
            // 
            // lblSpecial
            // 
            this.lblSpecial.AutoSize = true;
            this.lblSpecial.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSpecial.ForeColor = System.Drawing.Color.Firebrick;
            this.lblSpecial.Location = new System.Drawing.Point(179, 379);
            this.lblSpecial.Name = "lblSpecial";
            this.lblSpecial.Size = new System.Drawing.Size(48, 20);
            this.lblSpecial.TabIndex = 50;
            this.lblSpecial.Text = "label8";
            // 
            // lblDigit
            // 
            this.lblDigit.AutoSize = true;
            this.lblDigit.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDigit.ForeColor = System.Drawing.Color.Firebrick;
            this.lblDigit.Location = new System.Drawing.Point(179, 349);
            this.lblDigit.Name = "lblDigit";
            this.lblDigit.Size = new System.Drawing.Size(48, 20);
            this.lblDigit.TabIndex = 49;
            this.lblDigit.Text = "label7";
            // 
            // lblUpperLower
            // 
            this.lblUpperLower.AutoSize = true;
            this.lblUpperLower.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblUpperLower.ForeColor = System.Drawing.Color.Firebrick;
            this.lblUpperLower.Location = new System.Drawing.Point(180, 320);
            this.lblUpperLower.Name = "lblUpperLower";
            this.lblUpperLower.Size = new System.Drawing.Size(48, 20);
            this.lblUpperLower.TabIndex = 48;
            this.lblUpperLower.Text = "label6";
            // 
            // lblLength
            // 
            this.lblLength.AutoSize = true;
            this.lblLength.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblLength.ForeColor = System.Drawing.Color.Firebrick;
            this.lblLength.Location = new System.Drawing.Point(179, 293);
            this.lblLength.Name = "lblLength";
            this.lblLength.Size = new System.Drawing.Size(48, 20);
            this.lblLength.TabIndex = 47;
            this.lblLength.Text = "label2";
            // 
            // StudentSignup
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.ButtonShadow;
            this.ClientSize = new System.Drawing.Size(1924, 1033);
            this.Controls.Add(this.guna2CustomGradientPanel1);
            this.Controls.Add(this.lbl_back);
            this.Name = "StudentSignup";
            this.Text = "StudentSignup";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.guna2CustomGradientPanel1.ResumeLayout(false);
            this.guna2Panel3.ResumeLayout(false);
            this.guna2Panel3.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.DateTimePicker dtpBirthday;
        private System.Windows.Forms.TextBox txtFullName;
        private System.Windows.Forms.TextBox txtStudentID;
        private System.Windows.Forms.TextBox txtEmail;
        private System.Windows.Forms.TextBox txtPassword;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label lbl_back;
        private System.Windows.Forms.CheckBox checkbox_showpass;
        private Guna.UI2.WinForms.Guna2CustomGradientPanel guna2CustomGradientPanel1;
        private Guna.UI2.WinForms.Guna2Panel guna2Panel3;
        private Guna.UI2.WinForms.Guna2Button btn_studentsig;
        private System.Windows.Forms.Label label9;
        private Guna.UI2.WinForms.Guna2Button btn_studentsignup;
        private Guna.UI2.WinForms.Guna2Button btn_studentlogin;
        private System.Windows.Forms.Label lblSpecial;
        private System.Windows.Forms.Label lblDigit;
        private System.Windows.Forms.Label lblUpperLower;
        private System.Windows.Forms.Label lblLength;
    }
}