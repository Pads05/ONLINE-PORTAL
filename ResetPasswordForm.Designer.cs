namespace ONLINE_SYSTEM
{
    partial class ResetPasswordForm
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
            this.ckb_newpass = new System.Windows.Forms.CheckBox();
            this.ckb_reenterpass = new System.Windows.Forms.CheckBox();
            this.pictureBox2 = new System.Windows.Forms.PictureBox();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.btn_confirm = new Guna.UI2.WinForms.Guna2Button();
            this.label5 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.txt_reenterpass = new System.Windows.Forms.TextBox();
            this.txt_newpass = new System.Windows.Forms.TextBox();
            this.lblSpecial = new System.Windows.Forms.Label();
            this.lblDigit = new System.Windows.Forms.Label();
            this.lblUpperLower = new System.Windows.Forms.Label();
            this.lblLength = new System.Windows.Forms.Label();
            this.guna2CustomGradientPanel1.SuspendLayout();
            this.guna2Panel3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // guna2CustomGradientPanel1
            // 
            this.guna2CustomGradientPanel1.Controls.Add(this.guna2Panel3);
            this.guna2CustomGradientPanel1.FillColor2 = System.Drawing.Color.FromArgb(((int)(((byte)(16)))), ((int)(((byte)(85)))), ((int)(((byte)(147)))));
            this.guna2CustomGradientPanel1.FillColor3 = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(223)))), ((int)(((byte)(32)))));
            this.guna2CustomGradientPanel1.Location = new System.Drawing.Point(0, 0);
            this.guna2CustomGradientPanel1.Name = "guna2CustomGradientPanel1";
            this.guna2CustomGradientPanel1.Size = new System.Drawing.Size(1925, 1033);
            this.guna2CustomGradientPanel1.TabIndex = 7;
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
            this.guna2Panel3.Controls.Add(this.ckb_newpass);
            this.guna2Panel3.Controls.Add(this.ckb_reenterpass);
            this.guna2Panel3.Controls.Add(this.pictureBox2);
            this.guna2Panel3.Controls.Add(this.pictureBox1);
            this.guna2Panel3.Controls.Add(this.btn_confirm);
            this.guna2Panel3.Controls.Add(this.label5);
            this.guna2Panel3.Controls.Add(this.label7);
            this.guna2Panel3.Controls.Add(this.label8);
            this.guna2Panel3.Controls.Add(this.txt_reenterpass);
            this.guna2Panel3.Controls.Add(this.txt_newpass);
            this.guna2Panel3.FillColor = System.Drawing.Color.White;
            this.guna2Panel3.Location = new System.Drawing.Point(736, 306);
            this.guna2Panel3.Name = "guna2Panel3";
            this.guna2Panel3.Size = new System.Drawing.Size(825, 622);
            this.guna2Panel3.TabIndex = 22;
            // 
            // ckb_newpass
            // 
            this.ckb_newpass.AutoSize = true;
            this.ckb_newpass.Location = new System.Drawing.Point(599, 205);
            this.ckb_newpass.Name = "ckb_newpass";
            this.ckb_newpass.Size = new System.Drawing.Size(125, 20);
            this.ckb_newpass.TabIndex = 38;
            this.ckb_newpass.Text = "Show Password";
            this.ckb_newpass.UseVisualStyleBackColor = true;
            this.ckb_newpass.CheckedChanged += new System.EventHandler(this.ckb_newpass_CheckedChanged);
            // 
            // ckb_reenterpass
            // 
            this.ckb_reenterpass.AutoSize = true;
            this.ckb_reenterpass.Location = new System.Drawing.Point(599, 403);
            this.ckb_reenterpass.Name = "ckb_reenterpass";
            this.ckb_reenterpass.Size = new System.Drawing.Size(125, 20);
            this.ckb_reenterpass.TabIndex = 37;
            this.ckb_reenterpass.Text = "Show Password";
            this.ckb_reenterpass.UseVisualStyleBackColor = true;
            this.ckb_reenterpass.CheckedChanged += new System.EventHandler(this.ckb_reenterpass_CheckedChanged);
            // 
            // pictureBox2
            // 
            this.pictureBox2.Image = global::ONLINE_SYSTEM.Properties.Resources._lock;
            this.pictureBox2.Location = new System.Drawing.Point(140, 398);
            this.pictureBox2.Name = "pictureBox2";
            this.pictureBox2.Size = new System.Drawing.Size(26, 23);
            this.pictureBox2.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox2.TabIndex = 33;
            this.pictureBox2.TabStop = false;
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = global::ONLINE_SYSTEM.Properties.Resources._lock;
            this.pictureBox1.Location = new System.Drawing.Point(139, 204);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(26, 23);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox1.TabIndex = 32;
            this.pictureBox1.TabStop = false;
            // 
            // btn_confirm
            // 
            this.btn_confirm.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.btn_confirm.BackColor = System.Drawing.Color.Transparent;
            this.btn_confirm.BorderColor = System.Drawing.Color.Transparent;
            this.btn_confirm.BorderRadius = 20;
            this.btn_confirm.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btn_confirm.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btn_confirm.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btn_confirm.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btn_confirm.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(16)))), ((int)(((byte)(30)))), ((int)(((byte)(53)))));
            this.btn_confirm.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_confirm.ForeColor = System.Drawing.Color.White;
            this.btn_confirm.Location = new System.Drawing.Point(333, 506);
            this.btn_confirm.Name = "btn_confirm";
            this.btn_confirm.Size = new System.Drawing.Size(176, 45);
            this.btn_confirm.TabIndex = 30;
            this.btn_confirm.Text = "Confirm";
            this.btn_confirm.Click += new System.EventHandler(this.btn_confirm_Click);
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.BackColor = System.Drawing.Color.Transparent;
            this.label5.Location = new System.Drawing.Point(172, 186);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(100, 16);
            this.label5.TabIndex = 21;
            this.label5.Text = "New Password:";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.BackColor = System.Drawing.Color.Transparent;
            this.label7.Location = new System.Drawing.Point(172, 382);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(125, 16);
            this.label7.TabIndex = 22;
            this.label7.Text = "Re-enter Password:";
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.BackColor = System.Drawing.Color.Transparent;
            this.label8.Font = new System.Drawing.Font("SansSerif", 16.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(2)));
            this.label8.Location = new System.Drawing.Point(300, 117);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(233, 32);
            this.label8.TabIndex = 28;
            this.label8.Text = "Reset Password";
            // 
            // txt_reenterpass
            // 
            this.txt_reenterpass.Location = new System.Drawing.Point(171, 401);
            this.txt_reenterpass.Name = "txt_reenterpass";
            this.txt_reenterpass.PasswordChar = '●';
            this.txt_reenterpass.ShortcutsEnabled = false;
            this.txt_reenterpass.Size = new System.Drawing.Size(422, 22);
            this.txt_reenterpass.TabIndex = 24;
            // 
            // txt_newpass
            // 
            this.txt_newpass.Location = new System.Drawing.Point(171, 205);
            this.txt_newpass.Name = "txt_newpass";
            this.txt_newpass.ShortcutsEnabled = false;
            this.txt_newpass.Size = new System.Drawing.Size(422, 22);
            this.txt_newpass.TabIndex = 23;
            this.txt_newpass.TextChanged += new System.EventHandler(this.txt_newpass_TextChanged);
            // 
            // lblSpecial
            // 
            this.lblSpecial.AutoSize = true;
            this.lblSpecial.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSpecial.ForeColor = System.Drawing.Color.Firebrick;
            this.lblSpecial.Location = new System.Drawing.Point(170, 317);
            this.lblSpecial.Name = "lblSpecial";
            this.lblSpecial.Size = new System.Drawing.Size(48, 20);
            this.lblSpecial.TabIndex = 46;
            this.lblSpecial.Text = "label8";
            // 
            // lblDigit
            // 
            this.lblDigit.AutoSize = true;
            this.lblDigit.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDigit.ForeColor = System.Drawing.Color.Firebrick;
            this.lblDigit.Location = new System.Drawing.Point(170, 287);
            this.lblDigit.Name = "lblDigit";
            this.lblDigit.Size = new System.Drawing.Size(48, 20);
            this.lblDigit.TabIndex = 45;
            this.lblDigit.Text = "label7";
            // 
            // lblUpperLower
            // 
            this.lblUpperLower.AutoSize = true;
            this.lblUpperLower.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblUpperLower.ForeColor = System.Drawing.Color.Firebrick;
            this.lblUpperLower.Location = new System.Drawing.Point(171, 258);
            this.lblUpperLower.Name = "lblUpperLower";
            this.lblUpperLower.Size = new System.Drawing.Size(48, 20);
            this.lblUpperLower.TabIndex = 44;
            this.lblUpperLower.Text = "label6";
            // 
            // lblLength
            // 
            this.lblLength.AutoSize = true;
            this.lblLength.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblLength.ForeColor = System.Drawing.Color.Firebrick;
            this.lblLength.Location = new System.Drawing.Point(170, 231);
            this.lblLength.Name = "lblLength";
            this.lblLength.Size = new System.Drawing.Size(48, 20);
            this.lblLength.TabIndex = 43;
            this.lblLength.Text = "label2";
            // 
            // ResetPasswordForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.ButtonShadow;
            this.ClientSize = new System.Drawing.Size(1924, 1033);
            this.Controls.Add(this.guna2CustomGradientPanel1);
            this.Name = "ResetPasswordForm";
            this.Text = "ResetPasswordForm";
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
        private System.Windows.Forms.PictureBox pictureBox2;
        private System.Windows.Forms.PictureBox pictureBox1;
        private Guna.UI2.WinForms.Guna2Button btn_confirm;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.TextBox txt_reenterpass;
        private System.Windows.Forms.TextBox txt_newpass;
        private System.Windows.Forms.CheckBox ckb_reenterpass;
        private System.Windows.Forms.CheckBox ckb_newpass;
        private System.Windows.Forms.Label lblSpecial;
        private System.Windows.Forms.Label lblDigit;
        private System.Windows.Forms.Label lblUpperLower;
        private System.Windows.Forms.Label lblLength;
    }
}