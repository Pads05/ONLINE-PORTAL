namespace ONLINE_SYSTEM
{
    partial class ChangePasswordForm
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
            this.cmb_currentpass = new System.Windows.Forms.CheckBox();
            this.cmb_newpass = new System.Windows.Forms.CheckBox();
            this.label6 = new System.Windows.Forms.Label();
            this.currentpass = new System.Windows.Forms.TextBox();
            this.btn_save = new Guna.UI2.WinForms.Guna2Button();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.showpass = new System.Windows.Forms.CheckBox();
            this.reenterpass = new System.Windows.Forms.TextBox();
            this.btn_studentlogin = new Guna.UI2.WinForms.Guna2Button();
            this.newpass = new System.Windows.Forms.TextBox();
            this.guna2Panel1 = new Guna.UI2.WinForms.Guna2Panel();
            this.lbl_back = new System.Windows.Forms.Label();
            this.lblSpecial = new System.Windows.Forms.Label();
            this.lblDigit = new System.Windows.Forms.Label();
            this.lblUpperLower = new System.Windows.Forms.Label();
            this.lblLength = new System.Windows.Forms.Label();
            this.guna2CustomGradientPanel1.SuspendLayout();
            this.guna2Panel3.SuspendLayout();
            this.guna2Panel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // guna2CustomGradientPanel1
            // 
            this.guna2CustomGradientPanel1.BorderRadius = 10;
            this.guna2CustomGradientPanel1.Controls.Add(this.guna2Panel3);
            this.guna2CustomGradientPanel1.Controls.Add(this.guna2Panel1);
            this.guna2CustomGradientPanel1.FillColor2 = System.Drawing.Color.FromArgb(((int)(((byte)(16)))), ((int)(((byte)(85)))), ((int)(((byte)(147)))));
            this.guna2CustomGradientPanel1.FillColor3 = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(223)))), ((int)(((byte)(32)))));
            this.guna2CustomGradientPanel1.Location = new System.Drawing.Point(-252, -135);
            this.guna2CustomGradientPanel1.Name = "guna2CustomGradientPanel1";
            this.guna2CustomGradientPanel1.Size = new System.Drawing.Size(2188, 1177);
            this.guna2CustomGradientPanel1.TabIndex = 18;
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
            this.guna2Panel3.Controls.Add(this.cmb_currentpass);
            this.guna2Panel3.Controls.Add(this.cmb_newpass);
            this.guna2Panel3.Controls.Add(this.label6);
            this.guna2Panel3.Controls.Add(this.currentpass);
            this.guna2Panel3.Controls.Add(this.btn_save);
            this.guna2Panel3.Controls.Add(this.label3);
            this.guna2Panel3.Controls.Add(this.label4);
            this.guna2Panel3.Controls.Add(this.label5);
            this.guna2Panel3.Controls.Add(this.showpass);
            this.guna2Panel3.Controls.Add(this.reenterpass);
            this.guna2Panel3.Controls.Add(this.btn_studentlogin);
            this.guna2Panel3.Controls.Add(this.newpass);
            this.guna2Panel3.FillColor = System.Drawing.Color.White;
            this.guna2Panel3.Location = new System.Drawing.Point(976, 447);
            this.guna2Panel3.Name = "guna2Panel3";
            this.guna2Panel3.Size = new System.Drawing.Size(825, 671);
            this.guna2Panel3.TabIndex = 21;
            // 
            // cmb_currentpass
            // 
            this.cmb_currentpass.AutoSize = true;
            this.cmb_currentpass.BackColor = System.Drawing.Color.Transparent;
            this.cmb_currentpass.Location = new System.Drawing.Point(565, 180);
            this.cmb_currentpass.Name = "cmb_currentpass";
            this.cmb_currentpass.Size = new System.Drawing.Size(125, 20);
            this.cmb_currentpass.TabIndex = 34;
            this.cmb_currentpass.Text = "Show Password";
            this.cmb_currentpass.UseVisualStyleBackColor = false;
            this.cmb_currentpass.CheckedChanged += new System.EventHandler(this.cmb_currentpass_CheckedChanged);
            // 
            // cmb_newpass
            // 
            this.cmb_newpass.AutoSize = true;
            this.cmb_newpass.BackColor = System.Drawing.Color.Transparent;
            this.cmb_newpass.Location = new System.Drawing.Point(565, 238);
            this.cmb_newpass.Name = "cmb_newpass";
            this.cmb_newpass.Size = new System.Drawing.Size(125, 20);
            this.cmb_newpass.TabIndex = 33;
            this.cmb_newpass.Text = "Show Password";
            this.cmb_newpass.UseVisualStyleBackColor = false;
            this.cmb_newpass.CheckedChanged += new System.EventHandler(this.cmb_newpass_CheckedChanged);
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.BackColor = System.Drawing.Color.Transparent;
            this.label6.Location = new System.Drawing.Point(269, 161);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(115, 16);
            this.label6.TabIndex = 31;
            this.label6.Text = "Current Password:";
            // 
            // currentpass
            // 
            this.currentpass.Location = new System.Drawing.Point(268, 180);
            this.currentpass.Name = "currentpass";
            this.currentpass.ShortcutsEnabled = false;
            this.currentpass.Size = new System.Drawing.Size(291, 22);
            this.currentpass.TabIndex = 32;
            // 
            // btn_save
            // 
            this.btn_save.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.btn_save.BackColor = System.Drawing.Color.Transparent;
            this.btn_save.BorderColor = System.Drawing.Color.Transparent;
            this.btn_save.BorderRadius = 20;
            this.btn_save.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btn_save.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btn_save.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btn_save.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btn_save.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(16)))), ((int)(((byte)(30)))), ((int)(((byte)(53)))));
            this.btn_save.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_save.ForeColor = System.Drawing.Color.White;
            this.btn_save.Location = new System.Drawing.Point(337, 559);
            this.btn_save.Name = "btn_save";
            this.btn_save.Size = new System.Drawing.Size(176, 45);
            this.btn_save.TabIndex = 30;
            this.btn_save.Text = "Save";
            this.btn_save.Click += new System.EventHandler(this.btn_save_Click);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.BackColor = System.Drawing.Color.Transparent;
            this.label3.Location = new System.Drawing.Point(269, 219);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(100, 16);
            this.label3.TabIndex = 21;
            this.label3.Text = "New Password:";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.BackColor = System.Drawing.Color.Transparent;
            this.label4.Location = new System.Drawing.Point(269, 407);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(125, 16);
            this.label4.TabIndex = 22;
            this.label4.Text = "Re-enter Password:";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.BackColor = System.Drawing.Color.Transparent;
            this.label5.Font = new System.Drawing.Font("SansSerif", 16.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(2)));
            this.label5.Location = new System.Drawing.Point(300, 70);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(259, 32);
            this.label5.TabIndex = 28;
            this.label5.Text = "Change Password";
            // 
            // showpass
            // 
            this.showpass.AutoSize = true;
            this.showpass.BackColor = System.Drawing.Color.Transparent;
            this.showpass.Location = new System.Drawing.Point(565, 428);
            this.showpass.Name = "showpass";
            this.showpass.Size = new System.Drawing.Size(125, 20);
            this.showpass.TabIndex = 25;
            this.showpass.Text = "Show Password";
            this.showpass.UseVisualStyleBackColor = false;
            this.showpass.CheckedChanged += new System.EventHandler(this.showpass_CheckedChanged);
            // 
            // reenterpass
            // 
            this.reenterpass.Location = new System.Drawing.Point(268, 426);
            this.reenterpass.Name = "reenterpass";
            this.reenterpass.PasswordChar = '●';
            this.reenterpass.ShortcutsEnabled = false;
            this.reenterpass.Size = new System.Drawing.Size(291, 22);
            this.reenterpass.TabIndex = 24;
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
            this.btn_studentlogin.Location = new System.Drawing.Point(29, 57);
            this.btn_studentlogin.Name = "btn_studentlogin";
            this.btn_studentlogin.Size = new System.Drawing.Size(97, 45);
            this.btn_studentlogin.TabIndex = 26;
            this.btn_studentlogin.Text = "Back";
            this.btn_studentlogin.Click += new System.EventHandler(this.btn_studentlogin_Click);
            // 
            // newpass
            // 
            this.newpass.Location = new System.Drawing.Point(268, 238);
            this.newpass.Name = "newpass";
            this.newpass.ShortcutsEnabled = false;
            this.newpass.Size = new System.Drawing.Size(291, 22);
            this.newpass.TabIndex = 23;
            // 
            // guna2Panel1
            // 
            this.guna2Panel1.BackColor = System.Drawing.Color.White;
            this.guna2Panel1.Controls.Add(this.lbl_back);
            this.guna2Panel1.Location = new System.Drawing.Point(3, 0);
            this.guna2Panel1.Name = "guna2Panel1";
            this.guna2Panel1.Size = new System.Drawing.Size(2050, 53);
            this.guna2Panel1.TabIndex = 18;
            // 
            // lbl_back
            // 
            this.lbl_back.Font = new System.Drawing.Font("Microsoft YaHei UI", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_back.Location = new System.Drawing.Point(16, 9);
            this.lbl_back.Name = "lbl_back";
            this.lbl_back.Size = new System.Drawing.Size(63, 33);
            this.lbl_back.TabIndex = 11;
            this.lbl_back.Text = "Back";
            this.lbl_back.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblSpecial
            // 
            this.lblSpecial.AutoSize = true;
            this.lblSpecial.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSpecial.ForeColor = System.Drawing.Color.Firebrick;
            this.lblSpecial.Location = new System.Drawing.Point(268, 349);
            this.lblSpecial.Name = "lblSpecial";
            this.lblSpecial.Size = new System.Drawing.Size(48, 20);
            this.lblSpecial.TabIndex = 62;
            this.lblSpecial.Text = "label8";
            // 
            // lblDigit
            // 
            this.lblDigit.AutoSize = true;
            this.lblDigit.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDigit.ForeColor = System.Drawing.Color.Firebrick;
            this.lblDigit.Location = new System.Drawing.Point(268, 319);
            this.lblDigit.Name = "lblDigit";
            this.lblDigit.Size = new System.Drawing.Size(48, 20);
            this.lblDigit.TabIndex = 61;
            this.lblDigit.Text = "label7";
            // 
            // lblUpperLower
            // 
            this.lblUpperLower.AutoSize = true;
            this.lblUpperLower.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblUpperLower.ForeColor = System.Drawing.Color.Firebrick;
            this.lblUpperLower.Location = new System.Drawing.Point(269, 290);
            this.lblUpperLower.Name = "lblUpperLower";
            this.lblUpperLower.Size = new System.Drawing.Size(48, 20);
            this.lblUpperLower.TabIndex = 60;
            this.lblUpperLower.Text = "label6";
            // 
            // lblLength
            // 
            this.lblLength.AutoSize = true;
            this.lblLength.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblLength.ForeColor = System.Drawing.Color.Firebrick;
            this.lblLength.Location = new System.Drawing.Point(268, 263);
            this.lblLength.Name = "lblLength";
            this.lblLength.Size = new System.Drawing.Size(48, 20);
            this.lblLength.TabIndex = 59;
            this.lblLength.Text = "label2";
            // 
            // ChangePasswordForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1924, 1033);
            this.Controls.Add(this.guna2CustomGradientPanel1);
            this.Name = "ChangePasswordForm";
            this.Text = "ChangePasswordForm";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.guna2CustomGradientPanel1.ResumeLayout(false);
            this.guna2Panel3.ResumeLayout(false);
            this.guna2Panel3.PerformLayout();
            this.guna2Panel1.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private Guna.UI2.WinForms.Guna2CustomGradientPanel guna2CustomGradientPanel1;
        private Guna.UI2.WinForms.Guna2Panel guna2Panel3;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.TextBox currentpass;
        private Guna.UI2.WinForms.Guna2Button btn_save;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.CheckBox showpass;
        private System.Windows.Forms.TextBox reenterpass;
        private Guna.UI2.WinForms.Guna2Button btn_studentlogin;
        private System.Windows.Forms.TextBox newpass;
        private Guna.UI2.WinForms.Guna2Panel guna2Panel1;
        private System.Windows.Forms.Label lbl_back;
        private System.Windows.Forms.CheckBox cmb_currentpass;
        private System.Windows.Forms.CheckBox cmb_newpass;
        private System.Windows.Forms.Label lblSpecial;
        private System.Windows.Forms.Label lblDigit;
        private System.Windows.Forms.Label lblUpperLower;
        private System.Windows.Forms.Label lblLength;
    }
}