using System;
using System.Drawing;
using System.Windows.Forms;
using MySql.Data.MySqlClient;
using RestaurantIS.Data;

namespace RestaurantIS.Forms
{
    public class LoginForm : Form
    {
        private TextBox txtUsername = new TextBox();
        private TextBox txtPassword = new TextBox();
        private Button btnLogin = new Button();
        private Button btnExit = new Button();
        private LinkLabel lnkForgot = new LinkLabel();

        public LoginForm()
        {
            Text = "Login";
            StartPosition = FormStartPosition.CenterScreen;
            Size = new Size(520, 420);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            BackColor = Color.FromArgb(245, 247, 250);

            Panel header = new Panel
            {
                Dock = DockStyle.Top,
                Height = 80,
                BackColor = Color.FromArgb(30, 58, 138)
            };

            Label lblTitle = new Label
            {
                Text = "Restaurant Information System",
                Font = new Font("Segoe UI", 16, FontStyle.Bold),
                ForeColor = Color.White,
                AutoSize = true
            };

            header.Controls.Add(lblTitle);
            header.Resize += (s, e) =>
            {
                lblTitle.Left = (header.Width - lblTitle.Width) / 2;
                lblTitle.Top = (header.Height - lblTitle.Height) / 2;
            };

            Panel loginPanel = new Panel
            {
                BackColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle,
                Size = new Size(380, 220),
                Location = new Point(65, 120)
            };

            Label lblUsername = new Label
            {
                Text = "Username",
                Location = new Point(35, 35),
                AutoSize = true,
                Font = new Font("Segoe UI", 10, FontStyle.Bold)
            };

            txtUsername.Location = new Point(140, 30);
            txtUsername.Size = new Size(190, 30);
            txtUsername.Font = new Font("Segoe UI", 10);
            txtUsername.Text = "admin";

            Label lblPassword = new Label
            {
                Text = "Password",
                Location = new Point(35, 85),
                AutoSize = true,
                Font = new Font("Segoe UI", 10, FontStyle.Bold)
            };

            txtPassword.Location = new Point(140, 80);
            txtPassword.Size = new Size(190, 30);
            txtPassword.Font = new Font("Segoe UI", 10);
            txtPassword.PasswordChar = '*';
            txtPassword.Text = "admin123";

            btnLogin.Text = "Login";
            btnLogin.Size = new Size(90, 38);
            btnLogin.Location = new Point(140, 135);
            StylePrimaryButton(btnLogin);
            btnLogin.Click += BtnLogin_Click;

            btnExit.Text = "Exit";
            btnExit.Size = new Size(90, 38);
            btnExit.Location = new Point(240, 135);
            StyleSecondaryButton(btnExit);
            btnExit.Click += (s, e) => Close();

            lnkForgot.Text = "Forgot Password?";
            lnkForgot.Location = new Point(140, 185);
            lnkForgot.AutoSize = true;
            lnkForgot.Font = new Font("Segoe UI", 9, FontStyle.Underline);
            lnkForgot.LinkColor = Color.FromArgb(37, 99, 235);
            lnkForgot.Click += (s, e) => new PasswordRecoveryForm().ShowDialog();

            loginPanel.Controls.Add(lblUsername);
            loginPanel.Controls.Add(txtUsername);
            loginPanel.Controls.Add(lblPassword);
            loginPanel.Controls.Add(txtPassword);
            loginPanel.Controls.Add(btnLogin);
            loginPanel.Controls.Add(btnExit);
            loginPanel.Controls.Add(lnkForgot);

            Controls.Add(header);
            Controls.Add(loginPanel);
        }

        private void BtnLogin_Click(object? sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtUsername.Text) ||
                string.IsNullOrWhiteSpace(txtPassword.Text))
            {
                MessageBox.Show("Please enter username and password.", "Login Required");
                return;
            }

            try
            {
                using MySqlConnection conn = Db.GetConnection();
                conn.Open();

                string sql = @"
                    SELECT COUNT(*)
                    FROM users
                    WHERE username = @username
                      AND password = @password
                      AND is_active = 1";

                using MySqlCommand cmd = new MySqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@username", txtUsername.Text.Trim());
                cmd.Parameters.AddWithValue("@password", txtPassword.Text.Trim());

                int count = Convert.ToInt32(cmd.ExecuteScalar());

                if (count > 0)
                {
                    MessageBox.Show("Login successful.", "Success");

                    Hide();

                    DashboardForm dashboard = new DashboardForm();
                    dashboard.FormClosed += (s, args) => Close();
                    dashboard.Show();
                }
                else
                {
                    MessageBox.Show(
                        "Invalid username, password, or inactive account.",
                        "Login Failed"
                    );
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Database error: " + ex.Message);
            }
        }

        private void StylePrimaryButton(Button btn)
        {
            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 0;
            btn.BackColor = Color.FromArgb(37, 99, 235);
            btn.ForeColor = Color.White;
            btn.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            btn.Cursor = Cursors.Hand;
        }

        private void StyleSecondaryButton(Button btn)
        {
            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 0;
            btn.BackColor = Color.FromArgb(107, 114, 128);
            btn.ForeColor = Color.White;
            btn.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            btn.Cursor = Cursors.Hand;
        }
    }
}