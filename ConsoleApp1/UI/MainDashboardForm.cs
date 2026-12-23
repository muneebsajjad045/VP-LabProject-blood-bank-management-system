using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using BloodBankManagementSystem.BLL;
using BloodBankManagementSystem.DAL;

namespace BloodBankManagementSystem.UI
{
    public class MainDashboardForm : Form
    {
        private Label lblTotalUsers = null!;
        private Label lblTotalDonors = null!;
        private Label lblClock = null!;
        private System.Windows.Forms.Timer clockTimer = null!;
        private FlowLayoutPanel pnlBloodGroups = null!;

        private readonly UserDAL userDAL = new UserDAL();
        private readonly DonorDAL donorDAL = new DonorDAL();

        public MainDashboardForm()
        {
            InitializeComponent();
            RefreshDashboardCounts();
            StartClock();
        }

        private void InitializeComponent()
        {
            this.Text = "Blood Bank Management System - Main Dashboard";
            this.Size = new Size(1200, 750);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.FromArgb(245, 247, 250);
            this.Font = new Font("Segoe UI", 9.5f, FontStyle.Regular);

            // 1. Top Bar
            Panel pnlTopBar = new Panel
            {
                Dock = DockStyle.Top,
                Height = 65,
                BackColor = Color.FromArgb(183, 28, 28)
            };

            Label lblLogo = new Label
            {
                Text = "🩸 BLOOD BANK MANAGEMENT SYSTEM",
                Font = new Font("Segoe UI", 14f, FontStyle.Bold),
                ForeColor = Color.White,
                Location = new Point(20, 18),
                AutoSize = true
            };

            string currentUserName = Session.CurrentUser != null 
                ? $"{Session.CurrentUser.FullName} ({Session.CurrentUser.UserType})"
                : "Administrator";

            Label lblUserInfo = new Label
            {
                Text = $"👤 Logged in: {currentUserName}",
                Font = new Font("Segoe UI", 10f, FontStyle.Bold),
                ForeColor = Color.FromArgb(255, 235, 238),
                Location = new Point(620, 22),
                AutoSize = true
            };

            Button btnLogout = new Button
            {
                Text = "🚪 Logout",
                Location = new Point(1060, 14),
                Size = new Size(100, 36),
                BackColor = Color.FromArgb(136, 14, 79),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9.5f, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnLogout.FlatAppearance.BorderSize = 0;
            btnLogout.Click += (s, e) => { this.Close(); };

            pnlTopBar.Controls.AddRange(new Control[] { lblLogo, lblUserInfo, btnLogout });

            // 2. Navigation Menu Bar
            Panel pnlNavBar = new Panel
            {
                Dock = DockStyle.Top,
                Height = 45,
                BackColor = Color.FromArgb(38, 50, 56)
            };

            Button btnNavHome = CreateNavButton("📊 Dashboard", 20);
            Button btnNavUsers = CreateNavButton("👥 User Management", 160);
            Button btnNavDonors = CreateNavButton("🩸 Donor Registry", 340);
            Button btnNavRefresh = CreateNavButton("🔄 Refresh Stats", 510);

            btnNavUsers.Click += (s, e) =>
            {
                using var usersForm = new UsersForm();
                usersForm.ShowDialog();
                RefreshDashboardCounts();
            };

            btnNavDonors.Click += (s, e) =>
            {
                using var donorsForm = new DonorsForm();
                donorsForm.ShowDialog();
                RefreshDashboardCounts();
            };

            btnNavRefresh.Click += (s, e) => RefreshDashboardCounts();

            lblClock = new Label
            {
                Text = DateTime.Now.ToString("dddd, MMMM dd, yyyy - hh:mm:ss tt"),
                Font = new Font("Segoe UI", 9.5f, FontStyle.Regular),
                ForeColor = Color.FromArgb(207, 216, 220),
                Location = new Point(800, 12),
                AutoSize = true
            };

            pnlNavBar.Controls.AddRange(new Control[] { btnNavHome, btnNavUsers, btnNavDonors, btnNavRefresh, lblClock });

            // 3. Body Content Panel
            Panel pnlContent = new Panel
            {
                Dock = DockStyle.Fill,
                AutoScroll = true,
                Padding = new Padding(30)
            };

            // Milestone Banner
            Panel pnlMilestone = new Panel
            {
                Location = new Point(30, 20),
                Size = new Size(1120, 85),
                BackColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle
            };

            Label lblMileTitle = new Label
            {
                Text = "Visual Programming Project: Blood Bank Management System (50% Milestone)",
                Font = new Font("Segoe UI", 12f, FontStyle.Bold),
                ForeColor = Color.FromArgb(183, 28, 28),
                Location = new Point(20, 15),
                AutoSize = true
            };

            Label lblMileDesc = new Label
            {
                Text = "Submitted by Muneeb Sajjad (221045) & Ahmed Zia Khan (221058) | To: Ma'am Eman Fatima\nPhases 1-4 Complete: Requirements, Database Architecture, User Authentication & Full User Management CRUD.",
                Font = new Font("Segoe UI", 9f),
                ForeColor = Color.FromArgb(84, 110, 122),
                Location = new Point(22, 42),
                AutoSize = true
            };

            pnlMilestone.Controls.AddRange(new Control[] { lblMileTitle, lblMileDesc });

            // 4. Metric Cards (KPIs)
            Panel cardDonors = CreateKpiCard("TOTAL REGISTERED DONORS", "0", Color.FromArgb(183, 28, 28), 30, 120, out lblTotalDonors);
            Panel cardUsers = CreateKpiCard("SYSTEM USERS (STAFF & ADMIN)", "0", Color.FromArgb(21, 101, 192), 320, 120, out lblTotalUsers);
            Panel cardBloodGroups = CreateKpiCard("BLOOD TYPES MONITORED", "8 Types", Color.FromArgb(46, 125, 50), 610, 120, out _);
            Panel cardDbStatus = CreateKpiCard("DATABASE ENGINE", "MS SQL Server", Color.FromArgb(106, 27, 154), 900, 120, out _);

            // 5. Section Header for Blood Inventory
            Label lblBgSection = new Label
            {
                Text = "🩸 Donor Blood Group Availability Summary",
                Font = new Font("Segoe UI", 13f, FontStyle.Bold),
                ForeColor = Color.FromArgb(38, 50, 56),
                Location = new Point(30, 260),
                AutoSize = true
            };

            // FlowLayoutPanel for 8 Blood Group Cards
            pnlBloodGroups = new FlowLayoutPanel
            {
                Location = new Point(30, 295),
                Size = new Size(1120, 220),
                AutoScroll = false
            };

            // Quick Actions Panel
            Panel pnlActions = new Panel
            {
                Location = new Point(30, 530),
                Size = new Size(1120, 110),
                BackColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle
            };

            Label lblActionTitle = new Label
            {
                Text = "Quick Action Controls",
                Font = new Font("Segoe UI", 11f, FontStyle.Bold),
                ForeColor = Color.FromArgb(38, 50, 56),
                Location = new Point(20, 15),
                AutoSize = true
            };

            Button btnGoUsers = new Button
            {
                Text = "👥 Manage Users (Add/Edit/Search)",
                Location = new Point(20, 50),
                Size = new Size(260, 42),
                BackColor = Color.FromArgb(21, 101, 192),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 10f, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnGoUsers.FlatAppearance.BorderSize = 0;
            btnGoUsers.Click += (s, e) => { using var uf = new UsersForm(); uf.ShowDialog(); RefreshDashboardCounts(); };

            Button btnGoDonors = new Button
            {
                Text = "🩸 Manage Donors (Add/Edit/Search)",
                Location = new Point(300, 50),
                Size = new Size(260, 42),
                BackColor = Color.FromArgb(183, 28, 28),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 10f, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnGoDonors.FlatAppearance.BorderSize = 0;
            btnGoDonors.Click += (s, e) => { using var df = new DonorsForm(); df.ShowDialog(); RefreshDashboardCounts(); };

            Button btnGoRefresh = new Button
            {
                Text = "🔄 Refresh All Statistics",
                Location = new Point(580, 50),
                Size = new Size(200, 42),
                BackColor = Color.FromArgb(74, 20, 140),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 10f, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnGoRefresh.FlatAppearance.BorderSize = 0;
            btnGoRefresh.Click += (s, e) => RefreshDashboardCounts();

            pnlActions.Controls.AddRange(new Control[] { lblActionTitle, btnGoUsers, btnGoDonors, btnGoRefresh });

            pnlContent.Controls.AddRange(new Control[] {
                pnlMilestone,
                cardDonors, cardUsers, cardBloodGroups, cardDbStatus,
                lblBgSection,
                pnlBloodGroups,
                pnlActions
            });

            this.Controls.Add(pnlContent);
            this.Controls.Add(pnlNavBar);
            this.Controls.Add(pnlTopBar);
        }

        private Button CreateNavButton(string text, int x)
        {
            var btn = new Button
            {
                Text = text,
                Location = new Point(x, 5),
                Size = new Size(135, 34),
                BackColor = Color.Transparent,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9.5f, FontStyle.Regular),
                Cursor = Cursors.Hand
            };
            btn.FlatAppearance.BorderSize = 0;
            btn.FlatAppearance.MouseOverBackColor = Color.FromArgb(55, 71, 79);
            return btn;
        }

        private Panel CreateKpiCard(string title, string value, Color accentColor, int x, int y, out Label lblVal)
        {
            var panel = new Panel
            {
                Location = new Point(x, y),
                Size = new Size(260, 115),
                BackColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle
            };

            Panel accentBar = new Panel
            {
                Dock = DockStyle.Left,
                Width = 6,
                BackColor = accentColor
            };

            Label lblTitle = new Label
            {
                Text = title,
                Font = new Font("Segoe UI", 8.5f, FontStyle.Bold),
                ForeColor = Color.FromArgb(120, 144, 156),
                Location = new Point(18, 16),
                AutoSize = true
            };

            lblVal = new Label
            {
                Text = value,
                Font = new Font("Segoe UI", 22f, FontStyle.Bold),
                ForeColor = Color.FromArgb(38, 50, 56),
                Location = new Point(16, 42),
                AutoSize = true
            };

            panel.Controls.AddRange(new Control[] { accentBar, lblTitle, lblVal });
            return panel;
        }

        private void RefreshDashboardCounts()
        {
            try
            {
                int usersCount = userDAL.GetTotalUsersCount();
                int donorsCount = donorDAL.GetTotalDonorsCount();
                var bloodGroups = donorDAL.GetCountsByBloodGroup();

                lblTotalUsers.Text = usersCount.ToString("N0");
                lblTotalDonors.Text = donorsCount.ToString("N0");

                pnlBloodGroups.Controls.Clear();

                string[] groups = new[] { "O+", "O-", "A+", "A-", "B+", "B-", "AB+", "AB-" };
                foreach (var bg in groups)
                {
                    int count = bloodGroups.ContainsKey(bg) ? bloodGroups[bg] : 0;
                    Panel bgCard = CreateBloodGroupCard(bg, count);
                    pnlBloodGroups.Controls.Add(bgCard);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Unable to refresh dashboard data: {ex.Message}", "Database Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private Panel CreateBloodGroupCard(string bloodGroup, int count)
        {
            var pnl = new Panel
            {
                Size = new Size(130, 95),
                BackColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle,
                Margin = new Padding(0, 0, 10, 10)
            };

            Label lblBg = new Label
            {
                Text = bloodGroup,
                Font = new Font("Segoe UI", 16f, FontStyle.Bold),
                ForeColor = Color.FromArgb(183, 28, 28),
                Location = new Point(12, 12),
                AutoSize = true
            };

            Label lblCnt = new Label
            {
                Text = $"{count} Donors",
                Font = new Font("Segoe UI", 9.5f, FontStyle.Regular),
                ForeColor = Color.FromArgb(84, 110, 122),
                Location = new Point(14, 52),
                AutoSize = true
            };

            pnl.Controls.AddRange(new Control[] { lblBg, lblCnt });
            return pnl;
        }

        private void StartClock()
        {
            clockTimer = new System.Windows.Forms.Timer
            {
                Interval = 1000
            };
            clockTimer.Tick += (s, e) =>
            {
                lblClock.Text = DateTime.Now.ToString("dddd, MMMM dd, yyyy - hh:mm:ss tt");
            };
            clockTimer.Start();
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            clockTimer?.Stop();
            base.OnFormClosed(e);
        }
    }
}

