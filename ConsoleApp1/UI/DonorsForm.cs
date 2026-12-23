using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using BloodBankManagementSystem.BLL;
using BloodBankManagementSystem.DAL;

namespace BloodBankManagementSystem.UI
{
    public class DonorsForm : Form
    {
        private TextBox txtDonorId = null!;
        private TextBox txtFirstName = null!;
        private TextBox txtLastName = null!;
        private TextBox txtEmail = null!;
        private TextBox txtContact = null!;
        private ComboBox cmbGender = null!;
        private ComboBox cmbBloodGroup = null!;
        private NumericUpDown numAge = null!;
        private DateTimePicker dtpLastDonation = null!;
        private CheckBox chkHasDonated = null!;
        private TextBox txtAddress = null!;
        private TextBox txtSearch = null!;
        private DataGridView dgvDonors = null!;

        private Button btnAdd = null!;
        private Button btnUpdate = null!;
        private Button btnDelete = null!;
        private Button btnClear = null!;

        private readonly DonorDAL donorDAL = new DonorDAL();

        public DonorsForm()
        {
            InitializeComponent();
            LoadDonorData();
        }

        private void InitializeComponent()
        {
            this.Text = "Blood Bank Management System - Donor Management";
            this.Size = new Size(1180, 720);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.FromArgb(245, 247, 250);
            this.Font = new Font("Segoe UI", 9.5f, FontStyle.Regular);

            // Header Panel
            Panel pnlHeader = new Panel
            {
                Dock = DockStyle.Top,
                Height = 70,
                BackColor = Color.FromArgb(183, 28, 28)
            };

            Label lblTitle = new Label
            {
                Text = "🩸 Blood Donor Management",
                Font = new Font("Segoe UI", 16f, FontStyle.Bold),
                ForeColor = Color.White,
                Location = new Point(25, 18),
                AutoSize = true
            };

            Label lblSubtitle = new Label
            {
                Text = "Phase 5: Donor Record Registry & Search",
                Font = new Font("Segoe UI", 10f, FontStyle.Italic),
                ForeColor = Color.FromArgb(255, 205, 210),
                Location = new Point(880, 24),
                AutoSize = true
            };

            pnlHeader.Controls.AddRange(new Control[] { lblTitle, lblSubtitle });

            // Left Input Panel
            Panel pnlInputs = new Panel
            {
                Location = new Point(25, 85),
                Size = new Size(400, 580),
                BackColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle
            };

            Label lblFormTitle = new Label
            {
                Text = "Donor Registration Details",
                Font = new Font("Segoe UI", 12f, FontStyle.Bold),
                ForeColor = Color.FromArgb(38, 50, 56),
                Location = new Point(15, 12),
                AutoSize = true
            };

            // ID
            Label lblId = new Label { Text = "Donor ID (Auto)", Location = new Point(15, 42), AutoSize = true, ForeColor = Color.DimGray };
            txtDonorId = new TextBox { Location = new Point(15, 62), Size = new Size(365, 26), ReadOnly = true, BackColor = Color.FromArgb(238, 238, 238) };

            // First & Last Name
            Label lblFirst = new Label { Text = "First Name *", Location = new Point(15, 92), AutoSize = true, Font = new Font("Segoe UI", 9f, FontStyle.Bold) };
            txtFirstName = new TextBox { Location = new Point(15, 112), Size = new Size(175, 26) };

            Label lblLast = new Label { Text = "Last Name *", Location = new Point(205, 92), AutoSize = true, Font = new Font("Segoe UI", 9f, FontStyle.Bold) };
            txtLastName = new TextBox { Location = new Point(205, 112), Size = new Size(175, 26) };

            // Blood Group & Gender
            Label lblBG = new Label { Text = "Blood Group *", Location = new Point(15, 142), AutoSize = true, Font = new Font("Segoe UI", 9f, FontStyle.Bold) };
            cmbBloodGroup = new ComboBox
            {
                Location = new Point(15, 162),
                Size = new Size(175, 26),
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            cmbBloodGroup.Items.AddRange(new object[] { "O+", "O-", "A+", "A-", "B+", "B-", "AB+", "AB-" });
            cmbBloodGroup.SelectedIndex = 0;

            Label lblGender = new Label { Text = "Gender *", Location = new Point(205, 142), AutoSize = true, Font = new Font("Segoe UI", 9f, FontStyle.Bold) };
            cmbGender = new ComboBox
            {
                Location = new Point(205, 162),
                Size = new Size(175, 26),
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            cmbGender.Items.AddRange(new object[] { "Male", "Female", "Other" });
            cmbGender.SelectedIndex = 0;

            // Age & Contact
            Label lblAge = new Label { Text = "Age (Years)", Location = new Point(15, 192), AutoSize = true };
            numAge = new NumericUpDown
            {
                Location = new Point(15, 212),
                Size = new Size(175, 26),
                Minimum = 18,
                Maximum = 65,
                Value = 25
            };

            Label lblContact = new Label { Text = "Contact Number *", Location = new Point(205, 192), AutoSize = true, Font = new Font("Segoe UI", 9f, FontStyle.Bold) };
            txtContact = new TextBox { Location = new Point(205, 212), Size = new Size(175, 26) };

            // Email
            Label lblEmail = new Label { Text = "Email Address", Location = new Point(15, 242), AutoSize = true };
            txtEmail = new TextBox { Location = new Point(15, 262), Size = new Size(365, 26) };

            // Last Donation Date
            chkHasDonated = new CheckBox
            {
                Text = "Has Previous Donation Date?",
                Location = new Point(15, 295),
                AutoSize = true,
                Checked = false
            };
            dtpLastDonation = new DateTimePicker
            {
                Location = new Point(15, 320),
                Size = new Size(365, 26),
                Format = DateTimePickerFormat.Short,
                Enabled = false
            };
            chkHasDonated.CheckedChanged += (s, e) => dtpLastDonation.Enabled = chkHasDonated.Checked;

            // Address
            Label lblAddress = new Label { Text = "Residential Address", Location = new Point(15, 355), AutoSize = true };
            txtAddress = new TextBox { Location = new Point(15, 375), Size = new Size(365, 65), Multiline = true };

            // Buttons
            btnAdd = new Button
            {
                Text = "➕ Add Donor",
                Location = new Point(15, 515),
                Size = new Size(88, 38),
                BackColor = Color.FromArgb(46, 125, 50),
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
                Location = new Point(110, 515),
                Size = new Size(82, 38),
                BackColor = Color.FromArgb(21, 101, 192),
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
                Location = new Point(200, 515),
                Size = new Size(82, 38),
                BackColor = Color.FromArgb(198, 40, 40),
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
                Location = new Point(290, 515),
                Size = new Size(90, 38),
                BackColor = Color.FromArgb(97, 97, 97),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9.5f, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnClear.FlatAppearance.BorderSize = 0;
            btnClear.Click += (s, e) => ClearInputs();

            pnlInputs.Controls.AddRange(new Control[] {
                lblFormTitle,
                lblId, txtDonorId,
                lblFirst, txtFirstName, lblLast, txtLastName,
                lblBG, cmbBloodGroup, lblGender, cmbGender,
                lblAge, numAge, lblContact, txtContact,
                lblEmail, txtEmail,
                chkHasDonated, dtpLastDonation,
                lblAddress, txtAddress,
                btnAdd, btnUpdate, btnDelete, btnClear
            });

            // Right Data Panel
            Panel pnlData = new Panel
            {
                Location = new Point(440, 85),
                Size = new Size(705, 580),
                BackColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle
            };

            Label lblSearch = new Label
            {
                Text = "🔍 Search Donors:",
                Font = new Font("Segoe UI", 10f, FontStyle.Bold),
                ForeColor = Color.FromArgb(38, 50, 56),
                Location = new Point(15, 16),
                AutoSize = true
            };

            txtSearch = new TextBox
            {
                Location = new Point(155, 14),
                Size = new Size(420, 28),
                Font = new Font("Segoe UI", 10f)
            };
            txtSearch.TextChanged += TxtSearch_TextChanged;

            Button btnRefresh = new Button
            {
                Text = "Refresh",
                Location = new Point(585, 12),
                Size = new Size(100, 32),
                BackColor = Color.FromArgb(240, 240, 240),
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            btnRefresh.Click += (s, e) => { txtSearch.Clear(); LoadDonorData(); };

            dgvDonors = new DataGridView
            {
                Location = new Point(15, 58),
                Size = new Size(670, 505),
                BackgroundColor = Color.FromArgb(250, 250, 250),
                BorderStyle = BorderStyle.None,
                ReadOnly = true,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                MultiSelect = false,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                AllowUserToResizeRows = false,
                RowHeadersVisible = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.DisplayedCells
            };

            dgvDonors.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(183, 28, 28);
            dgvDonors.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvDonors.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9.5f, FontStyle.Bold);
            dgvDonors.ColumnHeadersHeight = 35;
            dgvDonors.EnableHeadersVisualStyles = false;
            dgvDonors.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(253, 242, 242);
            dgvDonors.RowTemplate.Height = 30;

            dgvDonors.CellClick += DgvDonors_CellClick;

            pnlData.Controls.AddRange(new Control[] { lblSearch, txtSearch, btnRefresh, dgvDonors });

            this.Controls.Add(pnlData);
            this.Controls.Add(pnlInputs);
            this.Controls.Add(pnlHeader);
        }

        private void LoadDonorData()
        {
            try
            {
                DataTable dt = donorDAL.SelectAll();
                dgvDonors.DataSource = dt;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading donor records: {ex.Message}", "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void TxtSearch_TextChanged(object? sender, EventArgs e)
        {
            try
            {
                string keyword = txtSearch.Text.Trim();
                if (string.IsNullOrWhiteSpace(keyword))
                {
                    LoadDonorData();
                }
                else
                {
                    DataTable dt = donorDAL.Search(keyword);
                    dgvDonors.DataSource = dt;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Search error: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void DgvDonors_CellClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && dgvDonors.Rows.Count > e.RowIndex)
            {
                DataGridViewRow row = dgvDonors.Rows[e.RowIndex];
                txtDonorId.Text = row.Cells["Donor ID"].Value?.ToString() ?? "";
                
                string fullName = row.Cells["Donor Name"].Value?.ToString() ?? "";
                var parts = fullName.Split(new[] { ' ' }, 2);
                txtFirstName.Text = parts.Length > 0 ? parts[0] : "";
                txtLastName.Text = parts.Length > 1 ? parts[1] : "";

                string bg = row.Cells["Blood Group"].Value?.ToString() ?? "O+";
                cmbBloodGroup.SelectedItem = bg;

                string gender = row.Cells["Gender"].Value?.ToString() ?? "Male";
                cmbGender.SelectedItem = gender;

                if (int.TryParse(row.Cells["Age"].Value?.ToString(), out int age) && age >= 18 && age <= 65)
                {
                    numAge.Value = age;
                }

                txtContact.Text = row.Cells["Contact"].Value?.ToString() ?? "";
                txtEmail.Text = row.Cells["Email"].Value?.ToString() ?? "";
                txtAddress.Text = row.Cells["Address"].Value?.ToString() ?? "";

                var lastDonated = row.Cells["Last Donated"].Value;
                if (lastDonated != null && lastDonated != DBNull.Value && DateTime.TryParse(lastDonated.ToString(), out DateTime dt))
                {
                    chkHasDonated.Checked = true;
                    dtpLastDonation.Value = dt;
                }
                else
                {
                    chkHasDonated.Checked = false;
                }
            }
        }

        private void BtnAdd_Click(object? sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtFirstName.Text) || string.IsNullOrWhiteSpace(txtLastName.Text))
            {
                MessageBox.Show("Donor First Name and Last Name are required.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (string.IsNullOrWhiteSpace(txtContact.Text))
            {
                MessageBox.Show("Contact number is required.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var donor = new Donor
            {
                FirstName = txtFirstName.Text.Trim(),
                LastName = txtLastName.Text.Trim(),
                Email = string.IsNullOrWhiteSpace(txtEmail.Text) ? null : txtEmail.Text.Trim(),
                Contact = txtContact.Text.Trim(),
                Gender = cmbGender.SelectedItem?.ToString() ?? "Male",
                BloodGroup = cmbBloodGroup.SelectedItem?.ToString() ?? "O+",
                Age = (int)numAge.Value,
                LastDonationDate = chkHasDonated.Checked ? dtpLastDonation.Value : null,
                Address = string.IsNullOrWhiteSpace(txtAddress.Text) ? null : txtAddress.Text.Trim(),
                AddedBy = Session.CurrentUser?.UserId
            };

            try
            {
                bool success = donorDAL.Insert(donor);
                if (success)
                {
                    MessageBox.Show("Donor registered successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    ClearInputs();
                    LoadDonorData();
                }
                else
                {
                    MessageBox.Show("Failed to register donor.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error registering donor: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnUpdate_Click(object? sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtDonorId.Text))
            {
                MessageBox.Show("Please select a donor from the table to update.", "Selection Required", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var donor = new Donor
            {
                DonorId = Convert.ToInt32(txtDonorId.Text),
                FirstName = txtFirstName.Text.Trim(),
                LastName = txtLastName.Text.Trim(),
                Email = string.IsNullOrWhiteSpace(txtEmail.Text) ? null : txtEmail.Text.Trim(),
                Contact = txtContact.Text.Trim(),
                Gender = cmbGender.SelectedItem?.ToString() ?? "Male",
                BloodGroup = cmbBloodGroup.SelectedItem?.ToString() ?? "O+",
                Age = (int)numAge.Value,
                LastDonationDate = chkHasDonated.Checked ? dtpLastDonation.Value : null,
                Address = string.IsNullOrWhiteSpace(txtAddress.Text) ? null : txtAddress.Text.Trim()
            };

            try
            {
                bool success = donorDAL.Update(donor);
                if (success)
                {
                    MessageBox.Show("Donor details updated successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    ClearInputs();
                    LoadDonorData();
                }
                else
                {
                    MessageBox.Show("Failed to update donor details.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error updating donor: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnDelete_Click(object? sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtDonorId.Text))
            {
                MessageBox.Show("Please select a donor from the table to delete.", "Selection Required", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int donorId = Convert.ToInt32(txtDonorId.Text);
            var result = MessageBox.Show($"Are you sure you want to delete donor record #{donorId} ({txtFirstName.Text} {txtLastName.Text})?", "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                try
                {
                    bool success = donorDAL.Delete(donorId);
                    if (success)
                    {
                        MessageBox.Show("Donor record deleted successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        ClearInputs();
                        LoadDonorData();
                    }
                    else
                    {
                        MessageBox.Show("Failed to delete donor.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error deleting donor: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void ClearInputs()
        {
            txtDonorId.Clear();
            txtFirstName.Clear();
            txtLastName.Clear();
            txtEmail.Clear();
            txtContact.Clear();
            cmbBloodGroup.SelectedIndex = 0;
            cmbGender.SelectedIndex = 0;
            numAge.Value = 25;
            chkHasDonated.Checked = false;
            txtAddress.Clear();
            dgvDonors.ClearSelection();
        }
    }
}

