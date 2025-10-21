namespace ReportsManagement.Forms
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
            txtUserNameorEmail = new TextBox();
            txtPassword = new TextBox();
            label1 = new Label();
            label2 = new Label();
            btnLogin = new Button();
            label3 = new Label();
            label4 = new Label();
            sqlCommand1 = new Microsoft.Data.SqlClient.SqlCommand();
            pictureBox1 = new PictureBox();
            label5 = new Label();
            lnkToRegister = new LinkLabel();
            btnRevealPassword = new Button();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // txtUserNameorEmail
            // 
            txtUserNameorEmail.Location = new Point(315, 176);
            txtUserNameorEmail.Name = "txtUserNameorEmail";
            txtUserNameorEmail.Size = new Size(171, 23);
            txtUserNameorEmail.TabIndex = 0;
            // 
            // txtPassword
            // 
            txtPassword.Location = new Point(315, 238);
            txtPassword.Name = "txtPassword";
            txtPassword.PasswordChar = '*';
            txtPassword.Size = new Size(171, 23);
            txtPassword.TabIndex = 1;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Times New Roman", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.Location = new Point(315, 154);
            label1.Name = "label1";
            label1.Size = new Size(124, 19);
            label1.TabIndex = 2;
            label1.Text = "Username or Email";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Times New Roman", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label2.Location = new Point(315, 216);
            label2.Name = "label2";
            label2.Size = new Size(69, 19);
            label2.TabIndex = 3;
            label2.Text = "Password";
            // 
            // btnLogin
            // 
            btnLogin.BackColor = Color.FromArgb(0, 192, 0);
            btnLogin.FlatStyle = FlatStyle.Popup;
            btnLogin.Font = new Font("Times New Roman", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnLogin.ForeColor = Color.White;
            btnLogin.Location = new Point(355, 287);
            btnLogin.Name = "btnLogin";
            btnLogin.Size = new Size(75, 23);
            btnLogin.TabIndex = 4;
            btnLogin.Text = "Login";
            btnLogin.UseVisualStyleBackColor = false;
            btnLogin.Click += btnLogin_Click;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Times New Roman", 20.25F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            label3.ForeColor = Color.MediumVioletRed;
            label3.Location = new Point(522, 22);
            label3.Name = "label3";
            label3.Size = new Size(247, 31);
            label3.TabIndex = 5;
            label3.Text = "Report Management";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Times New Roman", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label4.Location = new Point(343, 90);
            label4.Name = "label4";
            label4.Size = new Size(107, 22);
            label4.TabIndex = 6;
            label4.Text = "Login Form";
            // 
            // sqlCommand1
            // 
            sqlCommand1.CommandTimeout = 30;
            sqlCommand1.EnableOptimizedParameterBinding = false;
            // 
            // pictureBox1
            // 
            pictureBox1.BackgroundImage = (Image)resources.GetObject("pictureBox1.BackgroundImage");
            pictureBox1.BackgroundImageLayout = ImageLayout.Stretch;
            pictureBox1.Location = new Point(26, 22);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(98, 55);
            pictureBox1.TabIndex = 7;
            pictureBox1.TabStop = false;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Times New Roman", 9F, FontStyle.Italic, GraphicsUnit.Point, 0);
            label5.Location = new Point(385, 313);
            label5.Name = "label5";
            label5.Size = new Size(18, 15);
            label5.TabIndex = 8;
            label5.Text = "or";
            // 
            // lnkToRegister
            // 
            lnkToRegister.AutoSize = true;
            lnkToRegister.Font = new Font("Times New Roman", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lnkToRegister.LinkColor = Color.Crimson;
            lnkToRegister.Location = new Point(355, 328);
            lnkToRegister.Name = "lnkToRegister";
            lnkToRegister.Size = new Size(76, 15);
            lnkToRegister.TabIndex = 9;
            lnkToRegister.TabStop = true;
            lnkToRegister.Text = "Register Here!";
            lnkToRegister.LinkClicked += lnkToRegister_LinkClicked;
            // 
            // btnRevealPassword
            // 
            btnRevealPassword.BackColor = Color.White;
            btnRevealPassword.Cursor = Cursors.Hand;
            btnRevealPassword.FlatStyle = FlatStyle.Popup;
            btnRevealPassword.Font = new Font("Segoe UI Emoji", 8F);
            btnRevealPassword.ForeColor = Color.FromArgb(192, 0, 0);
            btnRevealPassword.Location = new Point(492, 238);
            btnRevealPassword.Name = "btnRevealPassword";
            btnRevealPassword.Size = new Size(25, 23);
            btnRevealPassword.TabIndex = 10;
            btnRevealPassword.Text = "👁️";
            btnRevealPassword.TextAlign = ContentAlignment.TopCenter;
            btnRevealPassword.UseVisualStyleBackColor = false;
            btnRevealPassword.Click += btnRevealPassword_Click;
            // 
            // LoginForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(800, 450);
            Controls.Add(lnkToRegister);
            Controls.Add(label5);
            Controls.Add(pictureBox1);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(btnLogin);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(txtPassword);
            Controls.Add(txtUserNameorEmail);
            Controls.Add(btnRevealPassword);
            Name = "LoginForm";
            Text = "LoginForm";
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtUserNameorEmail;
        private TextBox txtPassword;
        private Label label1;
        private Label label2;
        private Button btnLogin;
        private Label label3;
        private Label label4;
        private Microsoft.Data.SqlClient.SqlCommand sqlCommand1;
        private PictureBox pictureBox1;
        private Label label5;
        private LinkLabel lnkToRegister;
        private System.Windows.Forms.Button btnRevealPassword;
    }
}