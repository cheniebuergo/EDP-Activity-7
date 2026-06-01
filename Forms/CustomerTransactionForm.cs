using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using MySql.Data.MySqlClient;
using RestaurantIS.Data;

namespace RestaurantIS.Forms
{
    public class CustomerTransactionForm : Form
    {
        private DataGridView dgvCustomers;
        private TextBox txtFirstName;
        private TextBox txtLastName;
        private TextBox txtPhone;
        private TextBox txtEmail;
        private Button btnAdd;
        private Button btnUpdate;
        private Button btnDelete;
        private Button btnClear;
        private Button btnRefresh;

        private int selectedCustomerId = 0;

        public CustomerTransactionForm()
        {
            InitializeComponent();
            LoadCustomers();
        }

        private void InitializeComponent()
        {
            this.Text = "Customer Transaction";
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Size = new Size(900, 600);

            Label lblTitle = new Label();
            lblTitle.Text = "Customer Transaction Module";
            lblTitle.Font = new Font("Segoe UI", 16, FontStyle.Bold);
            lblTitle.Location = new Point(20, 20);
            lblTitle.Size = new Size(400, 35);

            Label lblFirstName = new Label();
            lblFirstName.Text = "First Name:";
            lblFirstName.Location = new Point(20, 80);
            lblFirstName.Size = new Size(100, 25);

            txtFirstName = new TextBox();
            txtFirstName.Location = new Point(130, 80);
            txtFirstName.Size = new Size(220, 25);

            Label lblLastName = new Label();
            lblLastName.Text = "Last Name:";
            lblLastName.Location = new Point(20, 120);
            lblLastName.Size = new Size(100, 25);

            txtLastName = new TextBox();
            txtLastName.Location = new Point(130, 120);
            txtLastName.Size = new Size(220, 25);

            Label lblPhone = new Label();
            lblPhone.Text = "Phone:";
            lblPhone.Location = new Point(20, 160);
            lblPhone.Size = new Size(100, 25);

            txtPhone = new TextBox();
            txtPhone.Location = new Point(130, 160);
            txtPhone.Size = new Size(220, 25);

            Label lblEmail = new Label();
            lblEmail.Text = "Email:";
            lblEmail.Location = new Point(20, 200);
            lblEmail.Size = new Size(100, 25);

            txtEmail = new TextBox();
            txtEmail.Location = new Point(130, 200);
            txtEmail.Size = new Size(220, 25);

            btnAdd = new Button();
            btnAdd.Text = "Add";
            btnAdd.Location = new Point(20, 250);
            btnAdd.Size = new Size(100, 35);
            btnAdd.Click += BtnAdd_Click;

            btnUpdate = new Button();
            btnUpdate.Text = "Update";
            btnUpdate.Location = new Point(130, 250);
            btnUpdate.Size = new Size(100, 35);
            btnUpdate.Click += BtnUpdate_Click;

            btnDelete = new Button();
            btnDelete.Text = "Delete";
            btnDelete.Location = new Point(240, 250);
            btnDelete.Size = new Size(100, 35);
            btnDelete.Click += BtnDelete_Click;

            btnClear = new Button();
            btnClear.Text = "Clear";
            btnClear.Location = new Point(20, 295);
            btnClear.Size = new Size(100, 35);
            btnClear.Click += BtnClear_Click;

            btnRefresh = new Button();
            btnRefresh.Text = "Refresh";
            btnRefresh.Location = new Point(130, 295);
            btnRefresh.Size = new Size(100, 35);
            btnRefresh.Click += BtnRefresh_Click;

            dgvCustomers = new DataGridView();
            dgvCustomers.Location = new Point(380, 80);
            dgvCustomers.Size = new Size(480, 430);
            dgvCustomers.ReadOnly = true;
            dgvCustomers.AllowUserToAddRows = false;
            dgvCustomers.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvCustomers.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvCustomers.CellClick += DgvCustomers_CellClick;

            this.Controls.Add(lblTitle);
            this.Controls.Add(lblFirstName);
            this.Controls.Add(txtFirstName);
            this.Controls.Add(lblLastName);
            this.Controls.Add(txtLastName);
            this.Controls.Add(lblPhone);
            this.Controls.Add(txtPhone);
            this.Controls.Add(lblEmail);
            this.Controls.Add(txtEmail);
            this.Controls.Add(btnAdd);
            this.Controls.Add(btnUpdate);
            this.Controls.Add(btnDelete);
            this.Controls.Add(btnClear);
            this.Controls.Add(btnRefresh);
            this.Controls.Add(dgvCustomers);
        }

        private void LoadCustomers()
        {
            try
            {
                using (MySqlConnection conn = Db.GetConnection())
                {
                    conn.Open();

                    string query = @"
                        SELECT 
                            customer_id AS 'Customer ID',
                            first_name AS 'First Name',
                            last_name AS 'Last Name',
                            phone AS 'Phone',
                            email AS 'Email'
                        FROM customers
                        ORDER BY customer_id DESC";

                    MySqlDataAdapter adapter = new MySqlDataAdapter(query, conn);
                    DataTable table = new DataTable();
                    adapter.Fill(table);

                    dgvCustomers.DataSource = table;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading customers: " + ex.Message);
            }
        }

        private void BtnAdd_Click(object sender, EventArgs e)
        {
            if (!ValidateInputs())
            {
                return;
            }

            try
            {
                using (MySqlConnection conn = Db.GetConnection())
                {
                    conn.Open();

                    string query = @"
                        INSERT INTO customers 
                        (first_name, last_name, phone, email)
                        VALUES
                        (@first_name, @last_name, @phone, @email)";

                    MySqlCommand cmd = new MySqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@first_name", txtFirstName.Text.Trim());
                    cmd.Parameters.AddWithValue("@last_name", txtLastName.Text.Trim());
                    cmd.Parameters.AddWithValue("@phone", txtPhone.Text.Trim());
                    cmd.Parameters.AddWithValue("@email", txtEmail.Text.Trim());

                    cmd.ExecuteNonQuery();
                }

                MessageBox.Show("Customer added successfully.");
                ClearFields();
                LoadCustomers();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error adding customer: " + ex.Message);
            }
        }

        private void BtnUpdate_Click(object sender, EventArgs e)
        {
            if (selectedCustomerId == 0)
            {
                MessageBox.Show("Please select a customer to update.");
                return;
            }

            if (!ValidateInputs())
            {
                return;
            }

            try
            {
                using (MySqlConnection conn = Db.GetConnection())
                {
                    conn.Open();

                    string query = @"
                        UPDATE customers
                        SET 
                            first_name = @first_name,
                            last_name = @last_name,
                            phone = @phone,
                            email = @email
                        WHERE customer_id = @customer_id";

                    MySqlCommand cmd = new MySqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@first_name", txtFirstName.Text.Trim());
                    cmd.Parameters.AddWithValue("@last_name", txtLastName.Text.Trim());
                    cmd.Parameters.AddWithValue("@phone", txtPhone.Text.Trim());
                    cmd.Parameters.AddWithValue("@email", txtEmail.Text.Trim());
                    cmd.Parameters.AddWithValue("@customer_id", selectedCustomerId);

                    cmd.ExecuteNonQuery();
                }

                MessageBox.Show("Customer updated successfully.");
                ClearFields();
                LoadCustomers();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error updating customer: " + ex.Message);
            }
        }

        private void BtnDelete_Click(object sender, EventArgs e)
        {
            if (selectedCustomerId == 0)
            {
                MessageBox.Show("Please select a customer to delete.");
                return;
            }

            DialogResult result = MessageBox.Show(
                "Are you sure you want to delete this customer?",
                "Confirm Delete",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning
            );

            if (result != DialogResult.Yes)
            {
                return;
            }

            try
            {
                using (MySqlConnection conn = Db.GetConnection())
                {
                    conn.Open();

                    string query = "DELETE FROM customers WHERE customer_id = @customer_id";

                    MySqlCommand cmd = new MySqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@customer_id", selectedCustomerId);

                    cmd.ExecuteNonQuery();
                }

                MessageBox.Show("Customer deleted successfully.");
                ClearFields();
                LoadCustomers();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error deleting customer: " + ex.Message);
            }
        }

        private void BtnClear_Click(object sender, EventArgs e)
        {
            ClearFields();
        }

        private void BtnRefresh_Click(object sender, EventArgs e)
        {
            LoadCustomers();
        }

        private void DgvCustomers_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
            {
                return;
            }

            DataGridViewRow row = dgvCustomers.Rows[e.RowIndex];

            selectedCustomerId = Convert.ToInt32(row.Cells["Customer ID"].Value);
            txtFirstName.Text = row.Cells["First Name"].Value.ToString();
            txtLastName.Text = row.Cells["Last Name"].Value.ToString();
            txtPhone.Text = row.Cells["Phone"].Value.ToString();
            txtEmail.Text = row.Cells["Email"].Value.ToString();
        }

        private bool ValidateInputs()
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

            if (string.IsNullOrWhiteSpace(txtPhone.Text))
            {
                MessageBox.Show("Phone is required.");
                return false;
            }

            return true;
        }

        private void ClearFields()
        {
            selectedCustomerId = 0;
            txtFirstName.Clear();
            txtLastName.Clear();
            txtPhone.Clear();
            txtEmail.Clear();
            dgvCustomers.ClearSelection();
        }
    }
}