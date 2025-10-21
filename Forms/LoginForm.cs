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
using ReportsManagement.ExternalServicesAPI_s;
using ReportsManagement.Forms;

namespace ReportsManagement.Forms
{
    public partial class LoginForm : Form
    {
        private bool isPasswordVisible = false;
        public LoginForm()
        {
            InitializeComponent();
        }

        private void btnRevealPassword_Click(object sender, EventArgs e)
        {
            TogglePasswordVisibility(txtPassword, btnRevealPassword, ref isPasswordVisible);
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

        private void btnLogin_Click(object sender, EventArgs e)
        {
            try
            {
                string username = txtUserNameorEmail.Text.Trim();
                string password = txtPassword.Text;
                using (var db = new RepoDbContext())
                {
                    var user = db.Users.FirstOrDefault(u => u.UserName == txtUserNameorEmail.Text || u.Email == txtUserNameorEmail.Text);

                    if (user == null)
                    {
                        MessageBox.Show("The user doesnt exist!");
                        return;
                    }

                    using var pkbdf2 = new Rfc2898DeriveBytes(txtPassword.Text, user.PasswordSalt, 100_000, HashAlgorithmName.SHA256);
                    byte[] enteredHash = pkbdf2.GetBytes(32);

                    if (enteredHash.SequenceEqual(user.PasswordHash))
                    {
                        // SET USER SESSION - THIS IS WHAT YOU'RE MISSING
                        UserSession.CurrentUserId = user.Id;
                        UserSession.CurrentUsername = user.UserName;

                        MainDashboardForm mdf = new MainDashboardForm();
                        this.Hide(); // Hide login form
                        mdf.ShowDialog(); // This waits until dashboard is closed

                        // When dashboard closes, show login again and clear session
                        UserSession.Logout();
                        this.Show();
                        ClearLoginFields();
                    }
                    else
                    {
                        MessageBox.Show("Invalid Username or Password");
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Login error: {ex.Message}");
            }
        }

        private void lnkToRegister_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            //MessageBox.Show("Link Clicked");
            RegistrationForm registrationForm = new RegistrationForm();

            // Set the login form as owner of registration form
            registrationForm.Owner = this;
            this.Hide(); // Hide login form

            registrationForm.ShowDialog(); // Show registration as modal
            this.Show(); // Show login form again when registration closes
        }

        private void ClearLoginFields()
        {
            txtUserNameorEmail.Text = "";
            txtPassword.Text = "";
        }

    }
}
