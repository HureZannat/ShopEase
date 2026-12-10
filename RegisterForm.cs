using System;
using System.Windows.Forms;
using ShopEase.Data;

namespace ShopEase.Forms
{
    public partial class RegisterForm : Form
    {
        private UserRepository repository = new UserRepository();

        public RegisterForm()
        {
            InitializeComponent();

            cmbRole.Items.Clear();
            cmbRole.Items.Add("Customer");
            cmbRole.Items.Add("ShopOwner");
            cmbRole.SelectedIndex = 0;

            grpShopDetails.Enabled = false;

            cmbRole.SelectedIndexChanged += cmbRole_SelectedIndexChanged;
            btnRegister.Click += btnRegister_Click;
            btnCancel.Click += btnCancel_Click;
        }

        private void cmbRole_SelectedIndexChanged(object sender, EventArgs e)
        {
            grpShopDetails.Enabled =
                cmbRole.SelectedItem.ToString() == "ShopOwner";
        }

        private void btnRegister_Click(object sender, EventArgs e)
        {
            string fullName = txtFullName.Text.Trim();
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text;
            string email = txtEmail.Text.Trim();
            string phone = txtPhone.Text.Trim();
            string role = cmbRole.Text;

            string shopName = txtShopName.Text.Trim();
            string location = cmbLocation.Text;

            if (fullName == "" || username == "" ||
                password == "" || email == "")
            {
                MessageBox.Show("Please fill in all required fields.");
                return;
            }

            if (role == "ShopOwner" &&
                (shopName == "" || location == ""))
            {
                MessageBox.Show("Please enter shop name and location.");
                return;
            }

            try
            {
                if (repository.UsernameExists(username))
                {
                    MessageBox.Show("Username already exists.");
                    return;
                }

                if (repository.EmailExists(email))
                {
                    MessageBox.Show("Email already exists.");
                    return;
                }

                string error;

                bool success = repository.Register(
                    fullName,
                    username,
                    password,
                    email,
                    phone,
                    role,
                    shopName,
                    location,
                    out error
                );

                if (success)
                {
                    MessageBox.Show(
                        role == "ShopOwner"
                        ? "Registration successful! Wait for admin approval."
                        : "Registration successful! You can now log in."
                    );

                    this.Close();
                }
                else
                {
                    MessageBox.Show(error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}