using System;
using System.Drawing;
using System.Windows.Forms;
using BloodBankManagementSystem.BLL;
using BloodBankManagementSystem.DAL;

namespace BloodBankManagementSystem.UI
{
    public class LoginForm : Form
    {
        private TextBox txtUsername = null!;
        private TextBox txtPassword = null!;
        private CheckBox chkShowPassword = null!;
        private Button btnLogin = null!;
        private Button btnExit = null!;
        private Label lblError = null!;
        private readonly UserDAL userDAL = new UserDAL();

        public LoginForm()
        {
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            this.Text = "Blood Bank Management System - Login";
            this.Size = new Size(500, 600);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.BackColor = Color.FromArgb(248, 249, 250);
            this.Font = new Font("Segoe UI", 9.5f, FontStyle.Regular);

            // Header Panel
            Panel pnlHeader = new Panel
            {
                Dock = DockStyle.Top,
                Height = 130,
                BackColor = Color.FromArgb(183, 28, 28) // Crimson
            };

            Label lblAppIcon = new Label
            {
                Text = "🩸",
                Font = new Font("Segoe UI", 28f),
                ForeColor = Color.White,
                Location = new Point(30, 25),
                AutoSize = true
            };

            Label lblAppTitle = new Label
            {
                Text = "BLOOD BANK",
                Font = new Font("Segoe UI", 18f, FontStyle.Bold),
                ForeColor = Color.White,
                Location = new Point(100, 25),
                AutoSize = true
            };

            Label lblAppSubtitle = new Label
            {
                Text = "Management System (Visual Programming Lab)",
                Font = new Font("Segoe UI", 10.5f, FontStyle.Regular),
                ForeColor = Color.FromArgb(255, 205, 210),
                Location = new Point(102, 60),
                AutoSize = true
            };

            Label lblAuthors = new Label
            {
                Text = "By Muneeb Sajjad (221045) & Ahmed Zia Khan (221058)",
                Font = new Font("Segoe UI", 8.5f, FontStyle.Italic),
                ForeColor = Color.WhiteSmoke,
                Location = new Point(103, 88),
                AutoSize = true
            };

            pnlHeader.Controls.AddRange(new Control[] { lblAppIcon, lblAppTitle, lblAppSubtitle, lblAuthors });

            // Card Panel
            Panel pnlCard = new Panel
            {
                Location = new Point(45, 150),
                Size = new Size(395, 380),
                BackColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle
            };

            Label lblLoginTitle = new Label
            {
                Text = "Account Authentication",
                Font = new Font("Segoe UI", 13f, FontStyle.Bold),
                ForeColor = Color.FromArgb(38, 50, 56),
                Location = new Point(25, 20),
                AutoSize = true
            };

            Label lblPrompt = new Label
            {
                Text = "Enter your username or email and password",
                Font = new Font("Segoe UI", 9f),
                ForeColor = Color.FromArgb(120, 144, 156),
                Location = new Point(26, 48),
                AutoSize = true
            };

            // Username Label & TextBox
            Label lblUser = new Label
            {
                Text = "Username or Email",
                Font = new Font("Segoe UI", 9.5f, FontStyle.Bold),
                ForeColor = Color.FromArgb(55, 71, 79),
                Location = new Point(25, 80),
                AutoSize = true
            };

            txtUsername = new TextBox
            {
                Location = new Point(25, 105),
                Size = new Size(340, 30),
                Font = new Font("Segoe UI", 11f)
            };

            // Password Label & TextBox
            Label lblPass = new Label
            {
                Text = "Password",
                Font = new Font("Segoe UI", 9.5f, FontStyle.Bold),
                ForeColor = Color.FromArgb(55, 71, 79),
                Location = new Point(25, 145),
                AutoSize = true
            };

            txtPassword = new TextBox
            {
                Location = new Point(25, 170),
                Size = new Size(340, 30),
                Font = new Font("Segoe UI", 11f),
                UseSystemPasswordChar = true
            };

            chkShowPassword = new CheckBox
            {
                Text = "Show Password",
                Location = new Point(25, 205),
                AutoSize = true,
                ForeColor = Color.FromArgb(84, 110, 122),
                Cursor = Cursors.Hand
            };
            chkShowPassword.CheckedChanged += (s, e) =>
            {
                txtPassword.UseSystemPasswordChar = !chkShowPassword.Checked;
            };

            lblError = new Label
            {
                Text = "",
                ForeColor = Color.FromArgb(198, 40, 40),
                Location = new Point(25, 230),
                Size = new Size(340, 30),
                Font = new Font("Segoe UI", 9f, FontStyle.Bold),
                Visible = false
            };

            // Login Button
            btnLogin = new Button
            {
                Text = "Sign In",
                Location = new Point(25, 265),
                Size = new Size(220, 40),
                BackColor = Color.FromArgb(183, 28, 28),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 10.5f, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnLogin.FlatAppearance.BorderSize = 0;
            btnLogin.Click += BtnLogin_Click;

            // Exit Button
            btnExit = new Button
            {
                Text = "Exit",
                Location = new Point(255, 265),
                Size = new Size(110, 40),
                BackColor = Color.FromArgb(238, 238, 238),
                ForeColor = Color.FromArgb(66, 66, 66),
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 10f),
                Cursor = Cursors.Hand
            };
            btnExit.FlatAppearance.BorderSize = 1;
            btnExit.FlatAppearance.BorderColor = Color.LightGray;
            btnExit.Click += (s, e) => Application.Exit();

            Label lblHint = new Label
            {
                Text = "Demo Accounts: admin / admin123 | staff / staff123",
                Font = new Font("Segoe UI", 8f),
                ForeColor = Color.FromArgb(117, 117, 117),
                Location = new Point(25, 325),
                Size = new Size(340, 35),
                TextAlign = ContentAlignment.MiddleCenter
            };

            pnlCard.Controls.AddRange(new Control[] {
                lblLoginTitle, lblPrompt,
                lblUser, txtUsername,
                lblPass, txtPassword,
                chkShowPassword,
                lblError,
                btnLogin, btnExit,
                lblHint
            });

            this.Controls.Add(pnlCard);
            this.Controls.Add(pnlHeader);

            this.AcceptButton = btnLogin;
            this.CancelButton = btnExit;
        }

        private void BtnLogin_Click(object? sender, EventArgs e)
        {
            lblError.Visible = false;
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text;

            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
            {
                lblError.Text = "Please enter both username and password.";
                lblError.Visible = true;
                return;
            }

            try
            {
                btnLogin.Enabled = false;
                btnLogin.Text = "Signing in...";
                Application.DoEvents();

                User? user = userDAL.Authenticate(username, password);

                if (user != null)
                {
                    Session.Login(user);

                    this.Hide();
                    using var dashboard = new MainDashboardForm();
                    dashboard.ShowDialog();

                    // When dashboard closes (or user logs out)
                    Session.Logout();
                    txtPassword.Clear();
                    txtUsername.SelectAll();
                    lblError.Visible = false;
                    this.Show();
                }
                else
                {
                    lblError.Text = "Invalid username or password. Please try again.";
                    lblError.Visible = true;
                    txtPassword.Clear();
                    txtPassword.Focus();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Database Connection Error: {ex.Message}\n\nPlease verify MS SQL Server / LocalDB is running and check connection string in App.config.",
                    "Connection Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
            finally
            {
                btnLogin.Enabled = true;
                btnLogin.Text = "Sign In";
            }
        }
    }
}

