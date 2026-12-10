using System.Windows.Forms;
using ShopEase.Models;

namespace ShopEase.Forms
{
    public partial class ShopOwnerForm : Form
    {
        private User currentUser;

        public ShopOwnerForm()
        {
            InitializeComponent();
        }

        public ShopOwnerForm(User user)
        {
            InitializeComponent();

            currentUser = user;

            lblWelcome.Text = "Welcome, " + currentUser.FullName;
        }
    }
}