using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using ReportsManagement.Data;
using ReportsManagement.Models;

namespace ReportsManagement.Forms
{
    public partial class RegistrationForm : Form
    {
        private bool isPasswordVisible = false;
        private bool isConfirmVisible = false;

        public RegistrationForm()
        {
            InitializeComponent();

            PlaceholderHelper.SetPlaceholder(txtUserName, "Enter Username...");
            PlaceholderHelper.SetPlaceholder(txtEmail, "Enter Email...");
            PlaceholderHelper.SetPlaceholder(txtPassword, "Enter Password...");
            PlaceholderHelper.SetPlaceholder(txtConfirmPassword, "Confirm Password...");

   
        }

        private void btnRevealPassword_Click(object sender, EventArgs e)
        {
            TogglePasswordVisibility(txtPassword, btnRevealPassword, ref isPasswordVisible);
        }

        private void btnRevealConfirm_Click(object sender, EventArgs e)
        {
            TogglePasswordVisibility(txtConfirmPassword, btnRevealConfirm, ref isConfirmVisible);
        }

        private void TogglePasswordVisibility(TextBox textBox, Button button, ref bool isVisible)
        {
            isVisible = !isVisible;

            if (isVisible)
            {
                // Show password
                textBox.UseSystemPasswordChar = false;
                textBox.PasswordChar = '\0';
                button.Text = "🙈"; // Monkey with closed eyes
                button.BackColor = Color.LightBlue; // Visual feedback
                button.FlatAppearance.BorderColor = Color.DodgerBlue;
            }
            else
            {
                // Hide password
                textBox.UseSystemPasswordChar = true;
                textBox.PasswordChar = '●';
                button.Text = "👁️"; // Eye emoji
                button.BackColor = SystemColors.Control;
                button.FlatAppearance.BorderColor = SystemColors.ControlDark;
            }

            // Keep focus on the textbox
            textBox.Focus();
        }


        private void btnRegister_Click(object sender, EventArgs e)
        {
            if (txtPassword.Text != txtConfirmPassword.Text)
            {
                MessageBox.Show("Password & Confirm Password doesn't match");
                return;
            }

            using var db = new RepoDbContext();

            if (db.Users.Any(u => u.UserName == txtUserName.Text))
            {
                MessageBox.Show("Username Already Exists");
                return;
            }

            if (db.Users.Any(u => u.Email == txtEmail.Text))
            {
                MessageBox.Show("Email Already Exists");
                return;
            }

            // Salt
            byte[] salt = new byte[16];
            RandomNumberGenerator.Fill(salt);

            //Hash Password
            using var pbkdf2 = new Rfc2898DeriveBytes(txtPassword.Text, salt, 100_000, HashAlgorithmName.SHA256);
            byte[] hash = pbkdf2.GetBytes(32);

            var user = new User
            {
                UserName = txtUserName.Text,
                Email = txtEmail.Text,
                PasswordHash = hash,
                PasswordSalt = salt,
                CreatedAt = DateTime.UtcNow
            };

            db.Users.Add(user);
            db.SaveChanges();

            MessageBox.Show("Registration Successful!");
            this.Close();
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
