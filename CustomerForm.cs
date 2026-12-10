using System;
using System.Windows.Forms;
using ShopEase.Models;
using ShopEase.Utils;

namespace ShopEase.Forms
{
    public partial class CustomerForm : Form
    {
        private User currentUser;

        public CustomerForm()
        {
            InitializeComponent();
        }

        public CustomerForm(User user)
        {
            InitializeComponent();

            currentUser = user;

            lblWelcome.Text = "Welcome, " + currentUser.FullName;
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void label2_Click(object sender, EventArgs e)
        {
        }
    }
}