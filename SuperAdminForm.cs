using System;
using System.Data;
using System.Windows.Forms;
using ShopEase.Models;
using ShopEase.Data;
using ShopEase.Utils;

namespace ShopEase.Forms
{
    public partial class SuperAdminForm : Form
    {
        private User currentUser;
        private UserRepository repository = new UserRepository();
        private DataTable usersTable;

        public SuperAdminForm()
        {
            InitializeComponent();
            SetupForm();
        }

        public SuperAdminForm(User user)
        {
            InitializeComponent();

            currentUser = user;

            SetupForm();

            lblWelcome.Text = "Welcome, " + currentUser.FullName;
        }

        private void SetupForm()
        {
            dgvUsers.ReadOnly = true;
            dgvUsers.AllowUserToAddRows = false;
            dgvUsers.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;

            cmbRoleFilter.Items.Clear();
            cmbRoleFilter.Items.AddRange(new object[]
            {
                "All", "SuperAdmin", "ShopOwner", "Customer"
            });
            cmbRoleFilter.SelectedIndex = 0;

            cmbStatusFilter.Items.Clear();
            cmbStatusFilter.Items.AddRange(new object[]
            {
                "All", "Active", "Pending", "Suspended"
            });
            cmbStatusFilter.SelectedIndex = 0;

            btnRefresh.Click += btnRefresh_Click;
            btnApprove.Click += btnApprove_Click;
            btnSuspend.Click += btnSuspend_Click;
            btnLogout.Click += btnLogout_Click;

            txtSearch.TextChanged += FilterUsers;
            cmbRoleFilter.SelectedIndexChanged += FilterUsers;
            cmbStatusFilter.SelectedIndexChanged += FilterUsers;

            LoadUsers();
        }

        private void LoadUsers()
        {
            usersTable = repository.GetAllUsers();

            dgvUsers.DataSource = usersTable;

            FilterUsers(null, null);
        }

        private void FilterUsers(object sender, EventArgs e)
        {
            if (usersTable == null)
                return;

            string search = txtSearch.Text.Trim().Replace("'", "''");
            string role = cmbRoleFilter.Text;
            string status = cmbStatusFilter.Text;

            string filter = "";

            if (search != "")
            {
                filter = "FullName LIKE '%" + search +
                         "%' OR Username LIKE '%" + search +
                         "%' OR Email LIKE '%" + search + "%'";
            }

            if (role != "" && role != "All")
            {
                if (filter != "")
                    filter = "(" + filter + ") AND ";

                filter += "Role = '" + role + "'";
            }

            if (status != "" && status != "All")
            {
                if (filter != "")
                    filter = "(" + filter + ") AND ";

                filter += "Status = '" + status + "'";
            }

            usersTable.DefaultView.RowFilter = filter;
        }

        private void btnApprove_Click(object sender, EventArgs e)
        {
            if (dgvUsers.CurrentRow == null)
            {
                MessageBox.Show("Please select a user.");
                return;
            }

            int id = Convert.ToInt32(
                dgvUsers.CurrentRow.Cells["UserId"].Value);

            if (repository.ChangeStatus(id, "Active"))
            {
                MessageBox.Show("User approved successfully.");
                LoadUsers();
            }
        }

        private void btnSuspend_Click(object sender, EventArgs e)
        {
            if (dgvUsers.CurrentRow == null)
            {
                MessageBox.Show("Please select a user.");
                return;
            }

            int id = Convert.ToInt32(
                dgvUsers.CurrentRow.Cells["UserId"].Value);

            if (repository.ChangeStatus(id, "Suspended"))
            {
                MessageBox.Show("User suspended successfully.");
                LoadUsers();
            }
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadUsers();
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}