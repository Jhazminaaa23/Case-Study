namespace It_Fits_Outfits
{
    partial class frmLogIn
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmLogIn));
            this.btnLogIn = new System.Windows.Forms.Button();
            this.lblLogEmail = new System.Windows.Forms.Label();
            this.txtLogEmail = new System.Windows.Forms.TextBox();
            this.txtLogPassword = new System.Windows.Forms.TextBox();
            this.lblLogPassword = new System.Windows.Forms.Label();
            this.cbShowPassword = new System.Windows.Forms.CheckBox();
            this.linklabelCreateAccount = new System.Windows.Forms.LinkLabel();
            this.lblCreateAcc = new System.Windows.Forms.Label();
            this.pcLogo = new System.Windows.Forms.PictureBox();
            ((System.ComponentModel.ISupportInitialize)(this.pcLogo)).BeginInit();
            this.SuspendLayout();
            // 
            // btnLogIn
            // 
            this.btnLogIn.Location = new System.Drawing.Point(468, 252);
            this.btnLogIn.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.btnLogIn.Name = "btnLogIn";
            this.btnLogIn.Size = new System.Drawing.Size(68, 26);
            this.btnLogIn.TabIndex = 0;
            this.btnLogIn.Text = "Log In";
            this.btnLogIn.UseVisualStyleBackColor = true;
            this.btnLogIn.Click += new System.EventHandler(this.btnLogIn_Click);
            // 
            // lblLogEmail
            // 
            this.lblLogEmail.AutoSize = true;
            this.lblLogEmail.BackColor = System.Drawing.Color.Transparent;
            this.lblLogEmail.Font = new System.Drawing.Font("Palatino Linotype", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblLogEmail.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.lblLogEmail.Location = new System.Drawing.Point(312, 132);
            this.lblLogEmail.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblLogEmail.Name = "lblLogEmail";
            this.lblLogEmail.Size = new System.Drawing.Size(41, 16);
            this.lblLogEmail.TabIndex = 2;
            this.lblLogEmail.Text = "Email :";
            // 
            // txtLogEmail
            // 
            this.txtLogEmail.Location = new System.Drawing.Point(389, 128);
            this.txtLogEmail.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.txtLogEmail.Name = "txtLogEmail";
            this.txtLogEmail.Size = new System.Drawing.Size(147, 20);
            this.txtLogEmail.TabIndex = 3;
            // 
            // txtLogPassword
            // 
            this.txtLogPassword.Location = new System.Drawing.Point(389, 187);
            this.txtLogPassword.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.txtLogPassword.Name = "txtLogPassword";
            this.txtLogPassword.Size = new System.Drawing.Size(147, 20);
            this.txtLogPassword.TabIndex = 5;
            this.txtLogPassword.UseSystemPasswordChar = true;
            // 
            // lblLogPassword
            // 
            this.lblLogPassword.AutoSize = true;
            this.lblLogPassword.BackColor = System.Drawing.Color.Transparent;
            this.lblLogPassword.Font = new System.Drawing.Font("Palatino Linotype", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblLogPassword.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.lblLogPassword.Location = new System.Drawing.Point(312, 192);
            this.lblLogPassword.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblLogPassword.Name = "lblLogPassword";
            this.lblLogPassword.Size = new System.Drawing.Size(61, 16);
            this.lblLogPassword.TabIndex = 4;
            this.lblLogPassword.Text = "Password :";
            // 
            // cbShowPassword
            // 
            this.cbShowPassword.AutoSize = true;
            this.cbShowPassword.BackColor = System.Drawing.Color.Transparent;
            this.cbShowPassword.Font = new System.Drawing.Font("Palatino Linotype", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cbShowPassword.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.cbShowPassword.Location = new System.Drawing.Point(442, 219);
            this.cbShowPassword.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.cbShowPassword.Name = "cbShowPassword";
            this.cbShowPassword.Size = new System.Drawing.Size(104, 20);
            this.cbShowPassword.TabIndex = 6;
            this.cbShowPassword.Text = "Show Password";
            this.cbShowPassword.UseVisualStyleBackColor = false;
            this.cbShowPassword.CheckedChanged += new System.EventHandler(this.cbShowPassword_CheckedChanged);
            // 
            // linklabelCreateAccount
            // 
            this.linklabelCreateAccount.AutoSize = true;
            this.linklabelCreateAccount.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.linklabelCreateAccount.Location = new System.Drawing.Point(462, 299);
            this.linklabelCreateAccount.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.linklabelCreateAccount.Name = "linklabelCreateAccount";
            this.linklabelCreateAccount.Size = new System.Drawing.Size(89, 15);
            this.linklabelCreateAccount.TabIndex = 7;
            this.linklabelCreateAccount.TabStop = true;
            this.linklabelCreateAccount.Text = "Create Account";
            this.linklabelCreateAccount.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.linklabelCreateAccount_LinkClicked);
            // 
            // lblCreateAcc
            // 
            this.lblCreateAcc.AutoSize = true;
            this.lblCreateAcc.BackColor = System.Drawing.Color.Transparent;
            this.lblCreateAcc.Font = new System.Drawing.Font("Palatino Linotype", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCreateAcc.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.lblCreateAcc.Location = new System.Drawing.Point(361, 299);
            this.lblCreateAcc.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblCreateAcc.Name = "lblCreateAcc";
            this.lblCreateAcc.Size = new System.Drawing.Size(97, 17);
            this.lblCreateAcc.TabIndex = 8;
            this.lblCreateAcc.Text = "Click to Register";
            // 
            // pcLogo
            // 
            this.pcLogo.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
            this.pcLogo.Image = ((System.Drawing.Image)(resources.GetObject("pcLogo.Image")));
            this.pcLogo.Location = new System.Drawing.Point(10, 32);
            this.pcLogo.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.pcLogo.Name = "pcLogo";
            this.pcLogo.Size = new System.Drawing.Size(298, 300);
            this.pcLogo.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pcLogo.TabIndex = 9;
            this.pcLogo.TabStop = false;
            // 
            // frmLogIn
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.PowderBlue;
            this.ClientSize = new System.Drawing.Size(600, 366);
            this.Controls.Add(this.pcLogo);
            this.Controls.Add(this.lblCreateAcc);
            this.Controls.Add(this.linklabelCreateAccount);
            this.Controls.Add(this.cbShowPassword);
            this.Controls.Add(this.txtLogPassword);
            this.Controls.Add(this.lblLogPassword);
            this.Controls.Add(this.txtLogEmail);
            this.Controls.Add(this.lblLogEmail);
            this.Controls.Add(this.btnLogIn);
            this.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.Name = "frmLogIn";
            this.Text = "Log In";
            this.Load += new System.EventHandler(this.frmLogIn_Load);
            ((System.ComponentModel.ISupportInitialize)(this.pcLogo)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btnLogIn;
        private System.Windows.Forms.Label lblLogEmail;
        private System.Windows.Forms.TextBox txtLogEmail;
        private System.Windows.Forms.TextBox txtLogPassword;
        private System.Windows.Forms.Label lblLogPassword;
        private System.Windows.Forms.CheckBox cbShowPassword;
        private System.Windows.Forms.LinkLabel linklabelCreateAccount;
        private System.Windows.Forms.Label lblCreateAcc;
        private System.Windows.Forms.PictureBox pcLogo;
    }
}