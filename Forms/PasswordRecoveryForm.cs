using System;
using System.Drawing;
using System.Windows.Forms;
using MySql.Data.MySqlClient;
using RestaurantIS.Data;

namespace RestaurantIS.Forms
{
    public class PasswordRecoveryForm : Form
    {
        private TextBox txtEmail = new TextBox();
        private Label lblQuestion = new Label();
        private TextBox txtAnswer = new TextBox();
        private TextBox txtNewPassword = new TextBox();

        private Button btnLoadQuestion = new Button();
        private Button btnResetPassword = new Button();
        private Button btnClose = new Button();

        public PasswordRecoveryForm()
        {
            Text = "Password Recovery";
            StartPosition = FormStartPosition.CenterParent;
            Size = new Size(620, 500);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            BackColor = Color.FromArgb(245, 247, 250);

            BuildHeader();
            BuildContent();
        }

        private void BuildHeader()
        {
            Panel header = new Panel
            {
                Dock = DockStyle.Top,
                Height = 75,
                BackColor = Color.FromArgb(30, 58, 138)
            };

            Label lblTitle = new Label
            {
                Text = "Password Recovery",
                Font = new Font("Segoe UI", 17, FontStyle.Bold),
                ForeColor = Color.White,
                AutoSize = true
            };

            header.Controls.Add(lblTitle);
            header.Resize += (s, e) =>
            {
                lblTitle.Left = (header.Width - lblTitle.Width) / 2;
                lblTitle.Top = (header.Height - lblTitle.Height) / 2;
            };

            Controls.Add(header);
        }

        private void BuildContent()
        {
            Panel content = new Panel
            {
                BackColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle,
                Size = new Size(520, 330),
                Location = new Point(45, 100)
            };

            Label lblEmailTitle = new Label
            {
                Text = "Email Address",
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                Location = new Point(30, 30),
                AutoSize = true
            };

            txtEmail.Location = new Point(190, 25);
            txtEmail.Size = new Size(250, 30);
            txtEmail.Font = new Font("Segoe UI", 10);

            btnLoadQuestion.Text = "Load Question";
            btnLoadQuestion.Size = new Size(140, 38);
            btnLoadQuestion.Location = new Point(190, 70);
            StylePrimaryButton(btnLoadQuestion);
            btnLoadQuestion.Click += BtnLoadQuestion_Click;

            Label lblQuestionTitle = new Label
            {
                Text = "Recovery Question",
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                Location = new Point(30, 130),
                AutoSize = true
            };

            lblQuestion.Text = "No question loaded yet.";
            lblQuestion.Font = new Font("Segoe UI", 10);
            lblQuestion.ForeColor = Color.FromArgb(55, 65, 81);
            lblQuestion.Location = new Point(190, 130);
            lblQuestion.Size = new Size(290, 45);

            Label lblAnswerTitle = new Label
            {
                Text = "Your Answer",
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                Location = new Point(30, 190),
                AutoSize = true
            };

            txtAnswer.Location = new Point(190, 185);
            txtAnswer.Size = new Size(250, 30);
            txtAnswer.Font = new Font("Segoe UI", 10);

            Label lblNewPassword = new Label
            {
                Text = "New Password",
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                Location = new Point(30, 245),
                AutoSize = true
            };

            txtNewPassword.Location = new Point(190, 240);
            txtNewPassword.Size = new Size(250, 30);
            txtNewPassword.Font = new Font("Segoe UI", 10);
            txtNewPassword.PasswordChar = '*';

            content.Controls.Add(lblEmailTitle);
            content.Controls.Add(txtEmail);
            content.Controls.Add(btnLoadQuestion);
            content.Controls.Add(lblQuestionTitle);
            content.Controls.Add(lblQuestion);
            content.Controls.Add(lblAnswerTitle);
            content.Controls.Add(txtAnswer);
            content.Controls.Add(lblNewPassword);
            content.Controls.Add(txtNewPassword);

            btnResetPassword.Text = "Reset Password";
            btnResetPassword.Size = new Size(160, 40);
            btnResetPassword.Location = new Point(150, 430);
            StylePrimaryButton(btnResetPassword);
            btnResetPassword.Click += BtnResetPassword_Click;

            btnClose.Text = "Close";
            btnClose.Size = new Size(120, 40);
            btnClose.Location = new Point(325, 430);
            StyleSecondaryButton(btnClose);
            btnClose.Click += (s, e) => Close();

            Controls.Add(content);
            Controls.Add(btnResetPassword);
            Controls.Add(btnClose);
        }

        private void BtnLoadQuestion_Click(object? sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtEmail.Text))
            {
                MessageBox.Show("Please enter your email address.");
                return;
            }

            try
            {
                using MySqlConnection conn = Db.GetConnection();
                conn.Open();

                string sql = @"
                    SELECT recovery_question
                    FROM users
                    WHERE email = @email
                      AND is_active = 1";

                using MySqlCommand cmd = new MySqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@email", txtEmail.Text.Trim());

                object? result = cmd.ExecuteScalar();

                if (result != null)
                {
                    lblQuestion.Text = result.ToString();
                }
                else
                {
                    lblQuestion.Text = "Email not found or account is inactive.";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading question: " + ex.Message);
            }
        }

        private void BtnResetPassword_Click(object? sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtEmail.Text) ||
                string.IsNullOrWhiteSpace(txtAnswer.Text) ||
                string.IsNullOrWhiteSpace(txtNewPassword.Text))
            {
                MessageBox.Show("Please complete all fields.");
                return;
            }

            try
            {
                using MySqlConnection conn = Db.GetConnection();
                conn.Open();

                string sql = @"
                    UPDATE users
                    SET password = @newPassword
                    WHERE email = @email
                      AND recovery_answer = @answer
                      AND is_active = 1";

                using MySqlCommand cmd = new MySqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@newPassword", txtNewPassword.Text.Trim());
                cmd.Parameters.AddWithValue("@email", txtEmail.Text.Trim());
                cmd.Parameters.AddWithValue("@answer", txtAnswer.Text.Trim());

                int rows = cmd.ExecuteNonQuery();

                if (rows > 0)
                {
                    MessageBox.Show("Password reset successfully.", "Success");
                    Close();
                }
                else
                {
                    MessageBox.Show(
                        "Incorrect email, recovery answer, or inactive account.",
                        "Failed"
                    );
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Password recovery error: " + ex.Message);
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