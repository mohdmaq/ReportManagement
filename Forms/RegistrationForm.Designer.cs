namespace ReportsManagement.Forms
{
    partial class RegistrationForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(RegistrationForm));
            label1 = new Label();
            txtUserName = new TextBox();
            txtEmail = new TextBox();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            txtPassword = new TextBox();
            txtConfirmPassword = new TextBox();
            btnRegister = new Button();
            pictureBox1 = new PictureBox();
            label5 = new Label();
            label7 = new Label();
            label6 = new Label();
            btnCancel = new Button();
            btnRevealPassword = new Button();
            btnRevealConfirm = new Button();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = Color.Transparent;
            label1.Font = new Font("Times New Roman", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.White;
            label1.Location = new Point(399, 103);
            label1.Name = "label1";
            label1.Size = new Size(75, 19);
            label1.TabIndex = 0;
            label1.Text = "UserName";
            // 
            // txtUserName
            // 
            txtUserName.Font = new Font("Times New Roman", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtUserName.Location = new Point(330, 125);
            txtUserName.Name = "txtUserName";
            txtUserName.Size = new Size(200, 21);
            txtUserName.TabIndex = 1;
            // 
            // txtEmail
            // 
            txtEmail.Font = new Font("Times New Roman", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtEmail.Location = new Point(330, 178);
            txtEmail.Name = "txtEmail";
            txtEmail.Size = new Size(200, 21);
            txtEmail.TabIndex = 2;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Times New Roman", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label2.ForeColor = Color.White;
            label2.Location = new Point(412, 156);
            label2.Name = "label2";
            label2.Size = new Size(42, 19);
            label2.TabIndex = 3;
            label2.Text = "Email";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Times New Roman", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label3.ForeColor = Color.White;
            label3.Location = new Point(399, 215);
            label3.Name = "label3";
            label3.Size = new Size(69, 19);
            label3.TabIndex = 4;
            label3.Text = "Password";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Times New Roman", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label4.ForeColor = Color.White;
            label4.Location = new Point(379, 273);
            label4.Name = "label4";
            label4.Size = new Size(122, 19);
            label4.TabIndex = 5;
            label4.Text = "Confirm Password";
            // 
            // txtPassword
            // 
            txtPassword.Font = new Font("Times New Roman", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtPassword.Location = new Point(330, 237);
            txtPassword.Name = "txtPassword";
            txtPassword.PasswordChar = '*';
            txtPassword.Size = new Size(200, 21);
            txtPassword.TabIndex = 6;
            // 
            // txtConfirmPassword
            // 
            txtConfirmPassword.Font = new Font("Times New Roman", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtConfirmPassword.Location = new Point(330, 295);
            txtConfirmPassword.Name = "txtConfirmPassword";
            txtConfirmPassword.PasswordChar = '*';
            txtConfirmPassword.Size = new Size(200, 21);
            txtConfirmPassword.TabIndex = 7;
            // 
            // btnRegister
            // 
            btnRegister.BackColor = Color.Green;
            btnRegister.Cursor = Cursors.Hand;
            btnRegister.FlatStyle = FlatStyle.Popup;
            btnRegister.Font = new Font("Times New Roman", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnRegister.ForeColor = Color.White;
            btnRegister.Location = new Point(455, 338);
            btnRegister.Name = "btnRegister";
            btnRegister.Size = new Size(75, 23);
            btnRegister.TabIndex = 8;
            btnRegister.Text = "Register";
            btnRegister.UseVisualStyleBackColor = false;
            btnRegister.Click += btnRegister_Click;
            // 
            // pictureBox1
            // 
            pictureBox1.BackgroundImage = (Image)resources.GetObject("pictureBox1.BackgroundImage");
            pictureBox1.BackgroundImageLayout = ImageLayout.Stretch;
            pictureBox1.Location = new Point(29, 18);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(129, 77);
            pictureBox1.TabIndex = 9;
            pictureBox1.TabStop = false;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(0, 0);
            label5.Name = "label5";
            label5.Size = new Size(38, 15);
            label5.TabIndex = 10;
            label5.Text = "label5";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Times New Roman", 14.25F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            label7.ForeColor = Color.MediumSpringGreen;
            label7.Location = new Point(613, 38);
            label7.Name = "label7";
            label7.Size = new Size(198, 22);
            label7.TabIndex = 12;
            label7.Text = "User Registration Form";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Times New Roman", 8.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label6.ForeColor = Color.IndianRed;
            label6.Location = new Point(12, 81);
            label6.Name = "label6";
            label6.Size = new Size(166, 14);
            label6.TabIndex = 13;
            label6.Text = "Sam Computers and Printing Press";
            // 
            // btnCancel
            // 
            btnCancel.BackColor = Color.Crimson;
            btnCancel.Cursor = Cursors.Hand;
            btnCancel.FlatStyle = FlatStyle.Popup;
            btnCancel.Font = new Font("Times New Roman", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnCancel.ForeColor = Color.White;
            btnCancel.Location = new Point(330, 338);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(75, 23);
            btnCancel.TabIndex = 14;
            btnCancel.Text = "Cancel";
            btnCancel.UseVisualStyleBackColor = false;
            btnCancel.Click += btnCancel_Click;
            // 
            // btnRevealPassword
            // 
            btnRevealPassword.BackColor = Color.White;
            btnRevealPassword.FlatStyle = FlatStyle.Popup;
            btnRevealPassword.Font = new Font("Segoe UI Emoji", 8F);
            btnRevealPassword.Location = new Point(536, 237);
            btnRevealPassword.Name = "btnRevealPassword";
            btnRevealPassword.Size = new Size(25, 21);
            btnRevealPassword.TabIndex = 10;
            btnRevealPassword.Text = "👁️";
            btnRevealPassword.UseVisualStyleBackColor = false;
            btnRevealPassword.Click += btnRevealPassword_Click;
            // 
            // btnRevealConfirm
            // 
            btnRevealConfirm.BackColor = Color.White;
            btnRevealConfirm.FlatStyle = FlatStyle.Popup;
            btnRevealConfirm.Font = new Font("Segoe UI Emoji", 8F);
            btnRevealConfirm.Location = new Point(536, 295);
            btnRevealConfirm.Name = "btnRevealConfirm";
            btnRevealConfirm.Size = new Size(25, 21);
            btnRevealConfirm.TabIndex = 11;
            btnRevealConfirm.Text = "👁️";
            btnRevealConfirm.UseVisualStyleBackColor = false;
            btnRevealConfirm.Click += btnRevealConfirm_Click;
            // 
            // RegistrationForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ActiveCaptionText;
            BackgroundImageLayout = ImageLayout.Zoom;
            ClientSize = new Size(872, 520);
            Controls.Add(btnCancel);
            Controls.Add(label6);
            Controls.Add(label7);
            Controls.Add(label5);
            Controls.Add(pictureBox1);
            Controls.Add(btnRegister);
            Controls.Add(txtConfirmPassword);
            Controls.Add(txtPassword);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(txtEmail);
            Controls.Add(txtUserName);
            Controls.Add(label1);
            Controls.Add(btnRevealConfirm);
            Controls.Add(btnRevealPassword);
            MaximizeBox = false;
            Name = "RegistrationForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "User Registration";
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private TextBox txtUserName;
        private TextBox txtEmail;
        private Label label2;
        private Label label3;
        private Label label4;
        private TextBox txtPassword;
        private TextBox txtConfirmPassword;
        private Button btnRegister;
        private PictureBox pictureBox1;
        private Label label5;
        private Label label7;
        private Label label6;
        private Button btnCancel;
        private System.Windows.Forms.Button btnRevealPassword;
        private System.Windows.Forms.Button btnRevealConfirm;

    }
}