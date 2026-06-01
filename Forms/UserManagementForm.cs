using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using MySql.Data.MySqlClient;
using RestaurantIS.Data;

namespace RestaurantIS.Forms
{
    public class UserManagementForm : Form
    {
        private int selectedUserId = 0;
        private int selectedEmployeeId = 0;

        private TextBox txtSearch = new TextBox();

        private TextBox txtFirstName = new TextBox();
        private TextBox txtLastName = new TextBox();
        private TextBox txtRole = new TextBox();

        private TextBox txtUsername = new TextBox();
        private TextBox txtPassword = new TextBox();
        private TextBox txtEmail = new TextBox();

        private TextBox txtRecoveryQuestion = new TextBox();
        private TextBox txtRecoveryAnswer = new TextBox();

        private DateTimePicker dtpHireDate = new DateTimePicker();
        private CheckBox chkActive = new CheckBox();

        private DataGridView dgvUsers = new DataGridView();

        private Button btnSearch = new Button();
        private Button btnAdd = new Button();
        private Button btnUpdate = new Button();
        private Button btnActivate = new Button();
        private Button btnInactive = new Button();
        private Button btnClear = new Button();

        public UserManagementForm()
        {
            Text = "User Management";
            StartPosition = FormStartPosition.CenterParent;
            Size = new Size(1120, 720);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            BackColor = Color.FromArgb(245, 247, 250);

            BuildHeader();
            BuildForm();
            LoadUsers();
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
                Text = "User Management",
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 18, FontStyle.Bold),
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

        private void BuildForm()
        {
            Panel formPanel = new Panel
            {
                BackColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle,
                Location = new Point(20, 95),
                Size = new Size(1060, 330)
            };

            Label lblSearch = CreateLabel("Search", 20, 25);
            txtSearch.Location = new Point(150, 20);
            txtSearch.Size = new Size(450, 30);
            txtSearch.Font = new Font("Segoe UI", 10);

            btnSearch.Text = "Search";
            btnSearch.Location = new Point(620, 18);
            btnSearch.Size = new Size(100, 34);
            StylePrimaryButton(btnSearch);
            btnSearch.Click += BtnSearch_Click;

            Label lblFirstName = CreateLabel("First Name", 20, 75);
            txtFirstName.Location = new Point(150, 70);
            txtFirstName.Size = new Size(250, 30);
            txtFirstName.Font = new Font("Segoe UI", 10);

            Label lblLastName = CreateLabel("Last Name", 430, 75);
            txtLastName.Location = new Point(560, 70);
            txtLastName.Size = new Size(250, 30);
            txtLastName.Font = new Font("Segoe UI", 10);

            Label lblRole = CreateLabel("Role", 20, 120);
            txtRole.Location = new Point(150, 115);
            txtRole.Size = new Size(250, 30);
            txtRole.Font = new Font("Segoe UI", 10);

            Label lblHireDate = CreateLabel("Hire Date", 430, 120);
            dtpHireDate.Location = new Point(560, 115);
            dtpHireDate.Size = new Size(250, 30);
            dtpHireDate.Format = DateTimePickerFormat.Short;
            dtpHireDate.Font = new Font("Segoe UI", 10);

            Label lblUsername = CreateLabel("Username", 20, 165);
            txtUsername.Location = new Point(150, 160);
            txtUsername.Size = new Size(250, 30);
            txtUsername.Font = new Font("Segoe UI", 10);

            Label lblPassword = CreateLabel("Password", 430, 165);
            txtPassword.Location = new Point(560, 160);
            txtPassword.Size = new Size(250, 30);
            txtPassword.Font = new Font("Segoe UI", 10);
            txtPassword.PasswordChar = '*';

            Label lblEmail = CreateLabel("Email", 20, 210);
            txtEmail.Location = new Point(150, 205);
            txtEmail.Size = new Size(250, 30);
            txtEmail.Font = new Font("Segoe UI", 10);

            chkActive.Text = "Active Account";
            chkActive.Location = new Point(560, 208);
            chkActive.AutoSize = true;
            chkActive.Checked = true;
            chkActive.Font = new Font("Segoe UI", 10, FontStyle.Bold);

            Label lblQuestion = CreateLabel("Recovery Question", 20, 255);
            txtRecoveryQuestion.Location = new Point(180, 250);
            txtRecoveryQuestion.Size = new Size(630, 30);
            txtRecoveryQuestion.Font = new Font("Segoe UI", 10);

            Label lblAnswer = CreateLabel("Recovery Answer", 20, 295);
            txtRecoveryAnswer.Location = new Point(180, 290);
            txtRecoveryAnswer.Size = new Size(250, 30);
            txtRecoveryAnswer.Font = new Font("Segoe UI", 10);

            btnAdd.Text = "Add Account";
            btnAdd.Location = new Point(850, 65);
            btnAdd.Size = new Size(160, 38);
            StylePrimaryButton(btnAdd);
            btnAdd.Click += BtnAdd_Click;

            btnUpdate.Text = "Update Profile";
            btnUpdate.Location = new Point(850, 110);
            btnUpdate.Size = new Size(160, 38);
            StylePrimaryButton(btnUpdate);
            btnUpdate.Click += BtnUpdate_Click;

            btnActivate.Text = "Activate";
            btnActivate.Location = new Point(850, 155);
            btnActivate.Size = new Size(160, 38);
            StyleSuccessButton(btnActivate);
            btnActivate.Click += BtnActivate_Click;

            btnInactive.Text = "Inactive";
            btnInactive.Location = new Point(850, 200);
            btnInactive.Size = new Size(160, 38);
            StyleDangerButton(btnInactive);
            btnInactive.Click += BtnInactive_Click;

            btnClear.Text = "Clear";
            btnClear.Location = new Point(850, 245);
            btnClear.Size = new Size(160, 38);
            StyleSecondaryButton(btnClear);
            btnClear.Click += BtnClear_Click;

            formPanel.Controls.Add(lblSearch);
            formPanel.Controls.Add(txtSearch);
            formPanel.Controls.Add(btnSearch);

            formPanel.Controls.Add(lblFirstName);
            formPanel.Controls.Add(txtFirstName);
            formPanel.Controls.Add(lblLastName);
            formPanel.Controls.Add(txtLastName);
            formPanel.Controls.Add(lblRole);
            formPanel.Controls.Add(txtRole);
            formPanel.Controls.Add(lblHireDate);
            formPanel.Controls.Add(dtpHireDate);

            formPanel.Controls.Add(lblUsername);
            formPanel.Controls.Add(txtUsername);
            formPanel.Controls.Add(lblPassword);
            formPanel.Controls.Add(txtPassword);
            formPanel.Controls.Add(lblEmail);
            formPanel.Controls.Add(txtEmail);
            formPanel.Controls.Add(chkActive);

            formPanel.Controls.Add(lblQuestion);
            formPanel.Controls.Add(txtRecoveryQuestion);
            formPanel.Controls.Add(lblAnswer);
            formPanel.Controls.Add(txtRecoveryAnswer);

            formPanel.Controls.Add(btnAdd);
            formPanel.Controls.Add(btnUpdate);
            formPanel.Controls.Add(btnActivate);
            formPanel.Controls.Add(btnInactive);
            formPanel.Controls.Add(btnClear);

            dgvUsers.Location = new Point(20, 445);
            dgvUsers.Size = new Size(1060, 220);
            dgvUsers.ReadOnly = true;
            dgvUsers.AllowUserToAddRows = false;
            dgvUsers.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvUsers.MultiSelect = false;
            dgvUsers.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvUsers.BackgroundColor = Color.White;
            dgvUsers.CellClick += DgvUsers_CellClick;

            Controls.Add(formPanel);
            Controls.Add(dgvUsers);
        }

        private Label CreateLabel(string text, int x, int y)
        {
            return new Label
            {
                Text = text,
                Location = new Point(x, y),
                AutoSize = true,
                Font = new Font("Segoe UI", 10, FontStyle.Bold)
            };
        }

        private void LoadUsers(string search = "")
        {
            try
            {
                using MySqlConnection conn = Db.GetConnection();
                conn.Open();

                string sql = @"
                    SELECT
                        u.user_id,
                        e.employee_id,
                        e.first_name AS FirstName,
                        e.last_name AS LastName,
                        e.role AS Role,
                        e.hire_date AS HireDate,
                        u.username AS Username,
                        u.email AS Email,
                        u.recovery_question AS RecoveryQuestion,
                        u.recovery_answer AS RecoveryAnswer,
                        CASE
                            WHEN u.is_active = 1 THEN 'Active'
                            ELSE 'Inactive'
                        END AS Status
                    FROM users u
                    INNER JOIN employees e ON u.employee_id = e.employee_id
                    WHERE @search = ''
                       OR e.first_name LIKE @keyword
                       OR e.last_name LIKE @keyword
                       OR e.role LIKE @keyword
                       OR u.username LIKE @keyword
                       OR u.email LIKE @keyword
                    ORDER BY u.user_id DESC";

                using MySqlCommand cmd = new MySqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@search", search);
                cmd.Parameters.AddWithValue("@keyword", "%" + search + "%");

                MySqlDataAdapter adapter = new MySqlDataAdapter(cmd);
                DataTable table = new DataTable();
                adapter.Fill(table);

                dgvUsers.DataSource = table;

                if (dgvUsers.Columns.Contains("user_id"))
                    dgvUsers.Columns["user_id"].Visible = false;

                if (dgvUsers.Columns.Contains("employee_id"))
                    dgvUsers.Columns["employee_id"].Visible = false;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading users: " + ex.Message);
            }
        }

        private void BtnAdd_Click(object? sender, EventArgs e)
        {
            if (!ValidateFields(true))
                return;

            MySqlConnection? conn = null;
            MySqlTransaction? transaction = null;

            try
            {
                conn = Db.GetConnection();
                conn.Open();

                transaction = conn.BeginTransaction();

                string employeeSql = @"
                    INSERT INTO employees
                    (first_name, last_name, role, hire_date, is_active)
                    VALUES
                    (@firstName, @lastName, @role, @hireDate, @active);

                    SELECT LAST_INSERT_ID();";

                int newEmployeeId;

                using (MySqlCommand cmd = new MySqlCommand(employeeSql, conn, transaction))
                {
                    cmd.Parameters.AddWithValue("@firstName", txtFirstName.Text.Trim());
                    cmd.Parameters.AddWithValue("@lastName", txtLastName.Text.Trim());
                    cmd.Parameters.AddWithValue("@role", txtRole.Text.Trim());
                    cmd.Parameters.AddWithValue("@hireDate", dtpHireDate.Value.Date);
                    cmd.Parameters.AddWithValue("@active", chkActive.Checked ? 1 : 0);

                    newEmployeeId = Convert.ToInt32(cmd.ExecuteScalar());
                }

                string userSql = @"
                    INSERT INTO users
                    (employee_id, username, password, email, recovery_question, recovery_answer, is_active)
                    VALUES
                    (@employeeId, @username, @password, @email, @question, @answer, @active)";

                using (MySqlCommand cmd = new MySqlCommand(userSql, conn, transaction))
                {
                    cmd.Parameters.AddWithValue("@employeeId", newEmployeeId);
                    cmd.Parameters.AddWithValue("@username", txtUsername.Text.Trim());
                    cmd.Parameters.AddWithValue("@password", txtPassword.Text.Trim());
                    cmd.Parameters.AddWithValue("@email", txtEmail.Text.Trim());
                    cmd.Parameters.AddWithValue("@question", txtRecoveryQuestion.Text.Trim());
                    cmd.Parameters.AddWithValue("@answer", txtRecoveryAnswer.Text.Trim());
                    cmd.Parameters.AddWithValue("@active", chkActive.Checked ? 1 : 0);

                    cmd.ExecuteNonQuery();
                }

                transaction.Commit();

                MessageBox.Show("Account added successfully.");
                ClearFields();
                LoadUsers();
            }
            catch (MySqlException ex)
            {
                transaction?.Rollback();

                if (ex.Number == 1062)
                    MessageBox.Show("Username or email already exists.");
                else
                    MessageBox.Show("MySQL error: " + ex.Message);
            }
            catch (Exception ex)
            {
                transaction?.Rollback();
                MessageBox.Show("Error adding account: " + ex.Message);
            }
            finally
            {
                conn?.Close();
            }
        }

        private void BtnUpdate_Click(object? sender, EventArgs e)
        {
            if (selectedUserId == 0 || selectedEmployeeId == 0)
            {
                MessageBox.Show("Please select an account first.");
                return;
            }

            if (!ValidateFields(false))
                return;

            MySqlConnection? conn = null;
            MySqlTransaction? transaction = null;

            try
            {
                conn = Db.GetConnection();
                conn.Open();

                transaction = conn.BeginTransaction();

                string employeeSql = @"
                    UPDATE employees SET
                        first_name = @firstName,
                        last_name = @lastName,
                        role = @role,
                        hire_date = @hireDate,
                        is_active = @active
                    WHERE employee_id = @employeeId";

                using (MySqlCommand cmd = new MySqlCommand(employeeSql, conn, transaction))
                {
                    cmd.Parameters.AddWithValue("@firstName", txtFirstName.Text.Trim());
                    cmd.Parameters.AddWithValue("@lastName", txtLastName.Text.Trim());
                    cmd.Parameters.AddWithValue("@role", txtRole.Text.Trim());
                    cmd.Parameters.AddWithValue("@hireDate", dtpHireDate.Value.Date);
                    cmd.Parameters.AddWithValue("@active", chkActive.Checked ? 1 : 0);
                    cmd.Parameters.AddWithValue("@employeeId", selectedEmployeeId);

                    cmd.ExecuteNonQuery();
                }

                string passwordPart = "";

                if (!string.IsNullOrWhiteSpace(txtPassword.Text))
                {
                    passwordPart = ", password = @password ";
                }

                string userSql = @"
                    UPDATE users SET
                        username = @username,
                        email = @email,
                        recovery_question = @question,
                        recovery_answer = @answer,
                        is_active = @active "
                        + passwordPart +
                    " WHERE user_id = @userId";

                using (MySqlCommand cmd = new MySqlCommand(userSql, conn, transaction))
                {
                    cmd.Parameters.AddWithValue("@username", txtUsername.Text.Trim());
                    cmd.Parameters.AddWithValue("@email", txtEmail.Text.Trim());
                    cmd.Parameters.AddWithValue("@question", txtRecoveryQuestion.Text.Trim());
                    cmd.Parameters.AddWithValue("@answer", txtRecoveryAnswer.Text.Trim());
                    cmd.Parameters.AddWithValue("@active", chkActive.Checked ? 1 : 0);
                    cmd.Parameters.AddWithValue("@userId", selectedUserId);

                    if (!string.IsNullOrWhiteSpace(txtPassword.Text))
                    {
                        cmd.Parameters.AddWithValue("@password", txtPassword.Text.Trim());
                    }

                    cmd.ExecuteNonQuery();
                }

                transaction.Commit();

                MessageBox.Show("Account profile updated successfully.");
                ClearFields();
                LoadUsers();
            }
            catch (MySqlException ex)
            {
                transaction?.Rollback();

                if (ex.Number == 1062)
                    MessageBox.Show("Username or email already exists.");
                else
                    MessageBox.Show("MySQL error: " + ex.Message);
            }
            catch (Exception ex)
            {
                transaction?.Rollback();
                MessageBox.Show("Error updating account: " + ex.Message);
            }
            finally
            {
                conn?.Close();
            }
        }

        private void BtnActivate_Click(object? sender, EventArgs e)
        {
            ChangeStatus(1);
        }

        private void BtnInactive_Click(object? sender, EventArgs e)
        {
            ChangeStatus(0);
        }

        private void ChangeStatus(int status)
        {
            if (selectedUserId == 0 || selectedEmployeeId == 0)
            {
                MessageBox.Show("Please select an account first.");
                return;
            }

            MySqlConnection? conn = null;
            MySqlTransaction? transaction = null;

            try
            {
                conn = Db.GetConnection();
                conn.Open();

                transaction = conn.BeginTransaction();

                string userSql = "UPDATE users SET is_active = @status WHERE user_id = @userId";

                using (MySqlCommand cmd = new MySqlCommand(userSql, conn, transaction))
                {
                    cmd.Parameters.AddWithValue("@status", status);
                    cmd.Parameters.AddWithValue("@userId", selectedUserId);
                    cmd.ExecuteNonQuery();
                }

                string employeeSql = "UPDATE employees SET is_active = @status WHERE employee_id = @employeeId";

                using (MySqlCommand cmd = new MySqlCommand(employeeSql, conn, transaction))
                {
                    cmd.Parameters.AddWithValue("@status", status);
                    cmd.Parameters.AddWithValue("@employeeId", selectedEmployeeId);
                    cmd.ExecuteNonQuery();
                }

                transaction.Commit();

                if (status == 1)
                    MessageBox.Show("Account activated.");
                else
                    MessageBox.Show("Account set to inactive.");

                ClearFields();
                LoadUsers();
            }
            catch (Exception ex)
            {
                transaction?.Rollback();
                MessageBox.Show("Error changing status: " + ex.Message);
            }
            finally
            {
                conn?.Close();
            }
        }

        private void BtnSearch_Click(object? sender, EventArgs e)
        {
            LoadUsers(txtSearch.Text.Trim());
        }

        private void DgvUsers_CellClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            DataGridViewRow row = dgvUsers.Rows[e.RowIndex];

            selectedUserId = Convert.ToInt32(row.Cells["user_id"].Value);
            selectedEmployeeId = Convert.ToInt32(row.Cells["employee_id"].Value);

            txtFirstName.Text = row.Cells["FirstName"].Value?.ToString();
            txtLastName.Text = row.Cells["LastName"].Value?.ToString();
            txtRole.Text = row.Cells["Role"].Value?.ToString();

            if (row.Cells["HireDate"].Value != DBNull.Value)
            {
                dtpHireDate.Value = Convert.ToDateTime(row.Cells["HireDate"].Value);
            }

            txtUsername.Text = row.Cells["Username"].Value?.ToString();
            txtPassword.Text = "";
            txtEmail.Text = row.Cells["Email"].Value?.ToString();
            txtRecoveryQuestion.Text = row.Cells["RecoveryQuestion"].Value?.ToString();
            txtRecoveryAnswer.Text = row.Cells["RecoveryAnswer"].Value?.ToString();

            chkActive.Checked = row.Cells["Status"].Value?.ToString() == "Active";
        }

        private bool ValidateFields(bool requirePassword)
        {
            if (string.IsNullOrWhiteSpace(txtFirstName.Text))
            {
                MessageBox.Show("First name is required.");
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtLastName.Text))
            {
                MessageBox.Show("Last name is required.");
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtRole.Text))
            {
                MessageBox.Show("Role is required.");
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtUsername.Text))
            {
                MessageBox.Show("Username is required.");
                return false;
            }

            if (requirePassword && string.IsNullOrWhiteSpace(txtPassword.Text))
            {
                MessageBox.Show("Password is required.");
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtEmail.Text))
            {
                MessageBox.Show("Email is required.");
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtRecoveryQuestion.Text))
            {
                MessageBox.Show("Recovery question is required.");
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtRecoveryAnswer.Text))
            {
                MessageBox.Show("Recovery answer is required.");
                return false;
            }

            return true;
        }

        private void BtnClear_Click(object? sender, EventArgs e)
        {
            ClearFields();
        }

        private void ClearFields()
        {
            selectedUserId = 0;
            selectedEmployeeId = 0;

            txtSearch.Clear();
            txtFirstName.Clear();
            txtLastName.Clear();
            txtRole.Clear();
            txtUsername.Clear();
            txtPassword.Clear();
            txtEmail.Clear();
            txtRecoveryQuestion.Clear();
            txtRecoveryAnswer.Clear();

            dtpHireDate.Value = DateTime.Now;
            chkActive.Checked = true;

            dgvUsers.ClearSelection();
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

        private void StyleDangerButton(Button btn)
        {
            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 0;
            btn.BackColor = Color.FromArgb(220, 38, 38);
            btn.ForeColor = Color.White;
            btn.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            btn.Cursor = Cursors.Hand;
        }

        private void StyleSuccessButton(Button btn)
        {
            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 0;
            btn.BackColor = Color.FromArgb(22, 163, 74);
            btn.ForeColor = Color.White;
            btn.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            btn.Cursor = Cursors.Hand;
        }
    }
}