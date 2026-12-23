using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using BloodBankManagementSystem.BLL;
using BloodBankManagementSystem.DAL;

namespace BloodBankManagementSystem.UI
{
    public class UsersForm : Form
    {
        private TextBox txtUserId = null!;
        private TextBox txtFullName = null!;
        private TextBox txtUsername = null!;
        private TextBox txtEmail = null!;
        private TextBox txtPassword = null!;
        private TextBox txtContact = null!;
        private TextBox txtAddress = null!;
        private ComboBox cmbUserType = null!;
        private TextBox txtSearch = null!;
        private DataGridView dgvUsers = null!;

        private Button btnAdd = null!;
        private Button btnUpdate = null!;
        private Button btnDelete = null!;
        private Button btnClear = null!;

        private readonly UserDAL userDAL = new UserDAL();

        public UsersForm()
        {
            InitializeComponent();
            LoadUserData();
        }

        private void InitializeComponent()
        {
            this.Text = "Blood Bank Management System - User Management";
            this.Size = new Size(1150, 700);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.FromArgb(245, 247, 250);
            this.Font = new Font("Segoe UI", 9.5f, FontStyle.Regular);

            // 1. Header Panel
            Panel pnlHeader = new Panel
            {
                Dock = DockStyle.Top,
                Height = 70,
                BackColor = Color.FromArgb(183, 28, 28)
            };

            Label lblTitle = new Label
            {
                Text = "👥 User Management (Staff & Administrators)",
                Font = new Font("Segoe UI", 16f, FontStyle.Bold),
                ForeColor = Color.White,
                Location = new Point(25, 18),
                AutoSize = true
            };

            Label lblBack = new Label
            {
                Text = "Phase 4: Authentication & User CRUD",
                Font = new Font("Segoe UI", 10f, FontStyle.Italic),
                ForeColor = Color.FromArgb(255, 205, 210),
                Location = new Point(880, 24),
                AutoSize = true
            };

            pnlHeader.Controls.AddRange(new Control[] { lblTitle, lblBack });

            // 2. Left Form Panel (Input fields)
            Panel pnlInputs = new Panel
            {
                Location = new Point(25, 90),
                Size = new Size(390, 560),
                BackColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle
            };

            Label lblFormTitle = new Label
            {
                Text = "User Profile Details",
                Font = new Font("Segoe UI", 12f, FontStyle.Bold),
                ForeColor = Color.FromArgb(38, 50, 56),
                Location = new Point(15, 12),
                AutoSize = true
            };

            // User ID (Read-only)
            Label lblId = new Label { Text = "User ID (Auto)", Location = new Point(15, 45), AutoSize = true, ForeColor = Color.DimGray };
            txtUserId = new TextBox { Location = new Point(15, 68), Size = new Size(355, 26), ReadOnly = true, BackColor = Color.FromArgb(238, 238, 238) };

            // Full Name
            Label lblFullName = new Label { Text = "Full Name *", Location = new Point(15, 102), AutoSize = true, Font = new Font("Segoe UI", 9f, FontStyle.Bold) };
            txtFullName = new TextBox { Location = new Point(15, 125), Size = new Size(355, 26) };

            // Username
            Label lblUsername = new Label { Text = "Username *", Location = new Point(15, 160), AutoSize = true, Font = new Font("Segoe UI", 9f, FontStyle.Bold) };
            txtUsername = new TextBox { Location = new Point(15, 183), Size = new Size(355, 26) };

            // Email
            Label lblEmail = new Label { Text = "Email Address *", Location = new Point(15, 218), AutoSize = true, Font = new Font("Segoe UI", 9f, FontStyle.Bold) };
            txtEmail = new TextBox { Location = new Point(15, 241), Size = new Size(355, 26) };

            // Password
            Label lblPassword = new Label { Text = "Password (leave blank to keep unchanged on update)", Location = new Point(15, 276), AutoSize = true, ForeColor = Color.DimGray };
            txtPassword = new TextBox { Location = new Point(15, 299), Size = new Size(355, 26), UseSystemPasswordChar = true };

            // Contact
            Label lblContact = new Label { Text = "Contact Number", Location = new Point(15, 334), AutoSize = true };
            txtContact = new TextBox { Location = new Point(15, 357), Size = new Size(170, 26) };

            // User Type
            Label lblUserType = new Label { Text = "User Role *", Location = new Point(200, 334), AutoSize = true, Font = new Font("Segoe UI", 9f, FontStyle.Bold) };
            cmbUserType = new ComboBox
            {
                Location = new Point(200, 357),
                Size = new Size(170, 26),
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            cmbUserType.Items.AddRange(new object[] { "Staff", "Admin" });
            cmbUserType.SelectedIndex = 0;

            // Address
            Label lblAddress = new Label { Text = "Address", Location = new Point(15, 392), AutoSize = true };
            txtAddress = new TextBox { Location = new Point(15, 415), Size = new Size(355, 60), Multiline = true };

            // Action Buttons
            btnAdd = new Button
            {
                Text = "➕ Add",
                Location = new Point(15, 495),
                Size = new Size(82, 38),
                BackColor = Color.FromArgb(46, 125, 50), // Green
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9.5f, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnAdd.FlatAppearance.BorderSize = 0;
            btnAdd.Click += BtnAdd_Click;

            btnUpdate = new Button
            {
                Text = "✏️ Update",
                Location = new Point(105, 495),
                Size = new Size(82, 38),
                BackColor = Color.FromArgb(21, 101, 192), // Blue
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9.5f, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnUpdate.FlatAppearance.BorderSize = 0;
            btnUpdate.Click += BtnUpdate_Click;

            btnDelete = new Button
            {
                Text = "🗑️ Delete",
                Location = new Point(195, 495),
                Size = new Size(82, 38),
                BackColor = Color.FromArgb(198, 40, 40), // Red
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9.5f, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnDelete.FlatAppearance.BorderSize = 0;
            btnDelete.Click += BtnDelete_Click;

            btnClear = new Button
            {
                Text = "🔄 Clear",
                Location = new Point(285, 495),
                Size = new Size(85, 38),
                BackColor = Color.FromArgb(97, 97, 97), // Gray
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9.5f, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnClear.FlatAppearance.BorderSize = 0;
            btnClear.Click += (s, e) => ClearInputs();

            pnlInputs.Controls.AddRange(new Control[] {
                lblFormTitle,
                lblId, txtUserId,
                lblFullName, txtFullName,
                lblUsername, txtUsername,
                lblEmail, txtEmail,
                lblPassword, txtPassword,
                lblContact, txtContact,
                lblUserType, cmbUserType,
                lblAddress, txtAddress,
                btnAdd, btnUpdate, btnDelete, btnClear
            });

            // 3. Right Data Panel (Search + DataGridView)
            Panel pnlData = new Panel
            {
                Location = new Point(430, 90),
                Size = new Size(685, 560),
                BackColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle
            };

            Label lblSearch = new Label
            {
                Text = "🔍 Search Users:",
                Font = new Font("Segoe UI", 10f, FontStyle.Bold),
                ForeColor = Color.FromArgb(38, 50, 56),
                Location = new Point(15, 16),
                AutoSize = true
            };

            txtSearch = new TextBox
            {
                Location = new Point(145, 14),
                Size = new Size(410, 28),
                Font = new Font("Segoe UI", 10f)
            };
            txtSearch.TextChanged += TxtSearch_TextChanged;

            Button btnRefresh = new Button
            {
                Text = "Refresh",
                Location = new Point(565, 12),
                Size = new Size(100, 32),
                BackColor = Color.FromArgb(240, 240, 240),
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            btnRefresh.Click += (s, e) => { txtSearch.Clear(); LoadUserData(); };

            dgvUsers = new DataGridView
            {
                Location = new Point(15, 60),
                Size = new Size(650, 480),
                BackgroundColor = Color.FromArgb(250, 250, 250),
                BorderStyle = BorderStyle.None,
                ReadOnly = true,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                MultiSelect = false,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                AllowUserToResizeRows = false,
                RowHeadersVisible = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
            };

            dgvUsers.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(38, 50, 56);
            dgvUsers.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvUsers.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9.5f, FontStyle.Bold);
            dgvUsers.ColumnHeadersHeight = 35;
            dgvUsers.EnableHeadersVisualStyles = false;
            dgvUsers.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(245, 245, 245);
            dgvUsers.RowTemplate.Height = 30;

            dgvUsers.CellClick += DgvUsers_CellClick;

            pnlData.Controls.AddRange(new Control[] { lblSearch, txtSearch, btnRefresh, dgvUsers });

            this.Controls.Add(pnlData);
            this.Controls.Add(pnlInputs);
            this.Controls.Add(pnlHeader);
        }

        private void LoadUserData()
        {
            try
            {
                DataTable dt = userDAL.SelectAll();
                dgvUsers.DataSource = dt;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading user data: {ex.Message}", "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void TxtSearch_TextChanged(object? sender, EventArgs e)
        {
            try
            {
                string keyword = txtSearch.Text.Trim();
                if (string.IsNullOrWhiteSpace(keyword))
                {
                    LoadUserData();
                }
                else
                {
                    DataTable dt = userDAL.Search(keyword);
                    dgvUsers.DataSource = dt;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Search error: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void DgvUsers_CellClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && dgvUsers.Rows.Count > e.RowIndex)
            {
                DataGridViewRow row = dgvUsers.Rows[e.RowIndex];
                txtUserId.Text = row.Cells["User ID"].Value?.ToString() ?? "";
                txtFullName.Text = row.Cells["Full Name"].Value?.ToString() ?? "";
                txtUsername.Text = row.Cells["Username"].Value?.ToString() ?? "";
                txtEmail.Text = row.Cells["Email"].Value?.ToString() ?? "";
                txtContact.Text = row.Cells["Contact"].Value?.ToString() ?? "";
                txtAddress.Text = row.Cells["Address"].Value?.ToString() ?? "";
                
                string role = row.Cells["User Type"].Value?.ToString() ?? "Staff";
                cmbUserType.SelectedItem = role;

                // Clear password field to avoid exposing hashes
                txtPassword.Clear();
            }
        }

        private void BtnAdd_Click(object? sender, EventArgs e)
        {
            if (!ValidateInputs(isNew: true)) return;

            string username = txtUsername.Text.Trim();
            if (userDAL.UsernameExists(username))
            {
                MessageBox.Show($"The username '{username}' is already in use. Please choose another.", "Validation Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtUsername.Focus();
                return;
            }

            var user = new User
            {
                FullName = txtFullName.Text.Trim(),
                Username = username,
                Email = txtEmail.Text.Trim(),
                Password = txtPassword.Text,
                Contact = txtContact.Text.Trim(),
                Address = txtAddress.Text.Trim(),
                UserType = cmbUserType.SelectedItem?.ToString() ?? "Staff"
            };

            try
            {
                bool success = userDAL.Insert(user);
                if (success)
                {
                    MessageBox.Show("New user created successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    ClearInputs();
                    LoadUserData();
                }
                else
                {
                    MessageBox.Show("Failed to create user. Please check database connection.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error adding user: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnUpdate_Click(object? sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtUserId.Text))
            {
                MessageBox.Show("Please select a user from the table to update.", "Selection Required", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!ValidateInputs(isNew: false)) return;

            int userId = Convert.ToInt32(txtUserId.Text);
            string username = txtUsername.Text.Trim();

            if (userDAL.UsernameExists(username, excludeUserId: userId))
            {
                MessageBox.Show($"The username '{username}' is already in use by another user.", "Validation Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtUsername.Focus();
                return;
            }

            var user = new User
            {
                UserId = userId,
                FullName = txtFullName.Text.Trim(),
                Username = username,
                Email = txtEmail.Text.Trim(),
                Password = txtPassword.Text,
                Contact = txtContact.Text.Trim(),
                Address = txtAddress.Text.Trim(),
                UserType = cmbUserType.SelectedItem?.ToString() ?? "Staff"
            };

            try
            {
                bool updatePassword = !string.IsNullOrWhiteSpace(txtPassword.Text);
                bool success = userDAL.Update(user, updatePassword);

                if (success)
                {
                    MessageBox.Show("User updated successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    ClearInputs();
                    LoadUserData();
                }
                else
                {
                    MessageBox.Show("Failed to update user.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error updating user: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnDelete_Click(object? sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtUserId.Text))
            {
                MessageBox.Show("Please select a user from the table to delete.", "Selection Required", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int userId = Convert.ToInt32(txtUserId.Text);

            // Prevent logged-in user from deleting their own account
            if (Session.CurrentUser != null && Session.CurrentUser.UserId == userId)
            {
                MessageBox.Show("You cannot delete the currently logged-in user account.", "Action Blocked", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var dialog = MessageBox.Show(
                $"Are you sure you want to permanently delete user '{txtFullName.Text}'?",
                "Confirm Delete",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (dialog == DialogResult.Yes)
            {
                try
                {
                    bool success = userDAL.Delete(userId);
                    if (success)
                    {
                        MessageBox.Show("User deleted successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        ClearInputs();
                        LoadUserData();
                    }
                    else
                    {
                        MessageBox.Show("Failed to delete user.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error deleting user: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private bool ValidateInputs(bool isNew)
        {
            if (string.IsNullOrWhiteSpace(txtFullName.Text))
            {
                MessageBox.Show("Full Name is required.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtFullName.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtUsername.Text))
            {
                MessageBox.Show("Username is required.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtUsername.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtEmail.Text) || !txtEmail.Text.Contains("@"))
            {
                MessageBox.Show("A valid Email address is required.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtEmail.Focus();
                return false;
            }

            if (isNew && string.IsNullOrWhiteSpace(txtPassword.Text))
            {
                MessageBox.Show("Password is required for new users.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtPassword.Focus();
                return false;
            }

            return true;
        }

        private void ClearInputs()
        {
            txtUserId.Clear();
            txtFullName.Clear();
            txtUsername.Clear();
            txtEmail.Clear();
            txtPassword.Clear();
            txtContact.Clear();
            txtAddress.Clear();
            cmbUserType.SelectedIndex = 0;
            dgvUsers.ClearSelection();
        }
    }
}

