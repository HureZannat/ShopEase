using System;
using System.Windows.Forms;
using ShopEase.Data;
using ShopEase.Models;
using ShopEase.Utils;

namespace ShopEase.Forms
{
    public partial class LoginForm : Form
    {
        private UserRepository repository = new UserRepository();

        private int failedAttempts = 0;

        public LoginForm()
        {
            InitializeComponent();

            txtPassword.UseSystemPasswordChar = true;

            btnLogin.Click += btnLogin_Click;
            btnRegister.Click += btnRegister_Click;
        }

        // LOGIN BUTTON
        private void btnLogin_Click(object sender, EventArgs e)
        {
            // Check empty fields
            if (string.IsNullOrWhiteSpace(txtUsername.Text) ||
                string.IsNullOrWhiteSpace(txtPassword.Text))
            {
                lblMessage.Text = "Please enter username and password.";
                return;
            }

            try
            {
                string error;

                // Check username and password
                User user = repository.Login(
                    txtUsername.Text.Trim(),
                    txtPassword.Text,
                    out error
                );

                // If login fails
                if (user == null)
                {
                    failedAttempts++;

                    lblMessage.Text = error;

                    if (failedAttempts >= 3)
                    {
                        btnLogin.Enabled = false;

                        lblMessage.Text =
                            "Login disabled after three failed attempts.";
                    }

                    return;
                }

                // Successful login
                failedAttempts = 0;

                Session.CurrentUser = user;

                lblMessage.Text = "Login successful!";

                // Open dashboard according to user role
                Form dashboard = user.CreateDashboard();

                this.Hide();

                dashboard.FormClosed += (s, args) =>
                {
                    Session.Logout();

                    txtUsername.Clear();
                    txtPassword.Clear();

                    lblMessage.Text = "";

                    this.Show();
                };

                dashboard.Show();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Login error: " + ex.Message,
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        // REGISTER BUTTON
        private void btnRegister_Click(object sender, EventArgs e)
        {
            RegisterForm registerForm = new RegisterForm();

            registerForm.ShowDialog();
        }
    }
}