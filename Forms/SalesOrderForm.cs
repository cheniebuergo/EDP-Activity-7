using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using MySql.Data.MySqlClient;
using RestaurantIS.Data;

namespace RestaurantIS.Forms
{
    public class SalesOrderForm : Form
    {
        private ComboBox cboCustomer;
        private ComboBox cboEmployee;
        private ComboBox cboMenuItem;
        private NumericUpDown nudQuantity;
        private TextBox txtUnitPrice;
        private TextBox txtTotal;
        private TextBox txtNotes;

        private Button btnAddItem;
        private Button btnRemoveItem;
        private Button btnSaveOrder;
        private Button btnClear;

        private DataGridView dgvOrderItems;

        private DataTable cartTable;

        public SalesOrderForm()
        {
            InitializeComponent();
            InitializeCartTable();
            LoadCustomers();
            LoadEmployees();
            LoadMenuItems();
        }

        private void InitializeComponent()
        {
            Text = "Sales Order Transaction";
            StartPosition = FormStartPosition.CenterScreen;
            Size = new Size(1000, 650);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;

            Label lblTitle = new Label
            {
                Text = "Sales Order Transaction Module",
                Font = new Font("Segoe UI", 16, FontStyle.Bold),
                Location = new Point(20, 20),
                Size = new Size(500, 35)
            };

            Label lblCustomer = new Label
            {
                Text = "Customer:",
                Location = new Point(20, 80),
                Size = new Size(100, 25)
            };

            cboCustomer = new ComboBox
            {
                Location = new Point(130, 80),
                Size = new Size(250, 25),
                DropDownStyle = ComboBoxStyle.DropDownList
            };

            Label lblEmployee = new Label
            {
                Text = "Employee:",
                Location = new Point(20, 120),
                Size = new Size(100, 25)
            };

            cboEmployee = new ComboBox
            {
                Location = new Point(130, 120),
                Size = new Size(250, 25),
                DropDownStyle = ComboBoxStyle.DropDownList
            };

            Label lblMenuItem = new Label
            {
                Text = "Menu Item:",
                Location = new Point(20, 180),
                Size = new Size(100, 25)
            };

            cboMenuItem = new ComboBox
            {
                Location = new Point(130, 180),
                Size = new Size(250, 25),
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            cboMenuItem.SelectedIndexChanged += CboMenuItem_SelectedIndexChanged;

            Label lblQuantity = new Label
            {
                Text = "Quantity:",
                Location = new Point(20, 220),
                Size = new Size(100, 25)
            };

            nudQuantity = new NumericUpDown
            {
                Location = new Point(130, 220),
                Size = new Size(250, 25),
                Minimum = 1,
                Maximum = 100,
                Value = 1
            };

            Label lblUnitPrice = new Label
            {
                Text = "Unit Price:",
                Location = new Point(20, 260),
                Size = new Size(100, 25)
            };

            txtUnitPrice = new TextBox
            {
                Location = new Point(130, 260),
                Size = new Size(250, 25),
                ReadOnly = true
            };

            btnAddItem = new Button
            {
                Text = "Add Item",
                Location = new Point(130, 305),
                Size = new Size(115, 35)
            };
            btnAddItem.Click += BtnAddItem_Click;

            btnRemoveItem = new Button
            {
                Text = "Remove Item",
                Location = new Point(265, 305),
                Size = new Size(115, 35)
            };
            btnRemoveItem.Click += BtnRemoveItem_Click;

            dgvOrderItems = new DataGridView
            {
                Location = new Point(420, 80),
                Size = new Size(540, 350),
                ReadOnly = true,
                AllowUserToAddRows = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
            };

            Label lblNotes = new Label
            {
                Text = "Notes:",
                Location = new Point(20, 370),
                Size = new Size(100, 25)
            };

            txtNotes = new TextBox
            {
                Location = new Point(130, 370),
                Size = new Size(250, 80),
                Multiline = true
            };

            Label lblTotal = new Label
            {
                Text = "Total:",
                Location = new Point(420, 455),
                Size = new Size(100, 25),
                Font = new Font("Segoe UI", 11, FontStyle.Bold)
            };

            txtTotal = new TextBox
            {
                Location = new Point(520, 450),
                Size = new Size(180, 35),
                ReadOnly = true,
                Font = new Font("Segoe UI", 14, FontStyle.Bold),
                Text = "0.00"
            };

            btnSaveOrder = new Button
            {
                Text = "Save Paid Order",
                Location = new Point(720, 450),
                Size = new Size(150, 40)
            };
            btnSaveOrder.Click += BtnSaveOrder_Click;

            btnClear = new Button
            {
                Text = "Clear",
                Location = new Point(880, 450),
                Size = new Size(80, 40)
            };
            btnClear.Click += BtnClear_Click;

            Controls.Add(lblTitle);

            Controls.Add(lblCustomer);
            Controls.Add(cboCustomer);

            Controls.Add(lblEmployee);
            Controls.Add(cboEmployee);

            Controls.Add(lblMenuItem);
            Controls.Add(cboMenuItem);

            Controls.Add(lblQuantity);
            Controls.Add(nudQuantity);

            Controls.Add(lblUnitPrice);
            Controls.Add(txtUnitPrice);

            Controls.Add(btnAddItem);
            Controls.Add(btnRemoveItem);

            Controls.Add(dgvOrderItems);

            Controls.Add(lblNotes);
            Controls.Add(txtNotes);

            Controls.Add(lblTotal);
            Controls.Add(txtTotal);

            Controls.Add(btnSaveOrder);
            Controls.Add(btnClear);
        }

        private void InitializeCartTable()
        {
            cartTable = new DataTable();
            cartTable.Columns.Add("Item ID", typeof(int));
            cartTable.Columns.Add("Item Name", typeof(string));
            cartTable.Columns.Add("Quantity", typeof(int));
            cartTable.Columns.Add("Unit Price", typeof(decimal));
            cartTable.Columns.Add("Subtotal", typeof(decimal));

            dgvOrderItems.DataSource = cartTable;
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
                            customer_id,
                            CONCAT(first_name, ' ', last_name) AS customer_name
                        FROM customers
                        ORDER BY first_name, last_name";

                    MySqlDataAdapter adapter = new MySqlDataAdapter(query, conn);
                    DataTable table = new DataTable();
                    adapter.Fill(table);

                    cboCustomer.DataSource = table;
                    cboCustomer.DisplayMember = "customer_name";
                    cboCustomer.ValueMember = "customer_id";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading customers: " + ex.Message);
            }
        }

        private void LoadEmployees()
        {
            try
            {
                using (MySqlConnection conn = Db.GetConnection())
                {
                    conn.Open();

                    string query = @"
                        SELECT 
                            employee_id,
                            CONCAT(first_name, ' ', last_name) AS employee_name
                        FROM employees
                        ORDER BY first_name, last_name";

                    MySqlDataAdapter adapter = new MySqlDataAdapter(query, conn);
                    DataTable table = new DataTable();
                    adapter.Fill(table);

                    cboEmployee.DataSource = table;
                    cboEmployee.DisplayMember = "employee_name";
                    cboEmployee.ValueMember = "employee_id";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading employees: " + ex.Message);
            }
        }

        private void LoadMenuItems()
        {
            try
            {
                using (MySqlConnection conn = Db.GetConnection())
                {
                    conn.Open();

                    string query = @"
                        SELECT 
                            item_id,
                            item_name,
                            price
                        FROM menu_items
                        WHERE is_available = 1
                        ORDER BY item_name";

                    MySqlDataAdapter adapter = new MySqlDataAdapter(query, conn);
                    DataTable table = new DataTable();
                    adapter.Fill(table);

                    cboMenuItem.DataSource = table;
                    cboMenuItem.DisplayMember = "item_name";
                    cboMenuItem.ValueMember = "item_id";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading menu items: " + ex.Message);
            }
        }

        private void CboMenuItem_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cboMenuItem.SelectedItem is DataRowView row)
            {
                txtUnitPrice.Text = Convert.ToDecimal(row["price"]).ToString("0.00");
            }
        }

        private void BtnAddItem_Click(object sender, EventArgs e)
        {
            if (cboMenuItem.SelectedItem == null)
            {
                MessageBox.Show("Please select a menu item.");
                return;
            }

            if (!decimal.TryParse(txtUnitPrice.Text, out decimal unitPrice))
            {
                MessageBox.Show("Invalid unit price.");
                return;
            }

            DataRowView selectedItem = (DataRowView)cboMenuItem.SelectedItem;

            int itemId = Convert.ToInt32(selectedItem["item_id"]);
            string itemName = selectedItem["item_name"].ToString();
            int quantity = Convert.ToInt32(nudQuantity.Value);
            decimal subtotal = quantity * unitPrice;

            foreach (DataRow row in cartTable.Rows)
            {
                if (Convert.ToInt32(row["Item ID"]) == itemId)
                {
                    int oldQuantity = Convert.ToInt32(row["Quantity"]);
                    int newQuantity = oldQuantity + quantity;

                    row["Quantity"] = newQuantity;
                    row["Subtotal"] = newQuantity * unitPrice;

                    ComputeTotal();
                    return;
                }
            }

            cartTable.Rows.Add(itemId, itemName, quantity, unitPrice, subtotal);
            ComputeTotal();
        }

        private void BtnRemoveItem_Click(object sender, EventArgs e)
        {
            if (dgvOrderItems.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select an item to remove.");
                return;
            }

            foreach (DataGridViewRow selectedRow in dgvOrderItems.SelectedRows)
            {
                if (!selectedRow.IsNewRow)
                {
                    dgvOrderItems.Rows.Remove(selectedRow);
                }
            }

            ComputeTotal();
        }

        private void BtnSaveOrder_Click(object sender, EventArgs e)
        {
            if (cboCustomer.SelectedValue == null)
            {
                MessageBox.Show("Please select a customer.");
                return;
            }

            if (cboEmployee.SelectedValue == null)
            {
                MessageBox.Show("Please select an employee.");
                return;
            }

            if (cartTable.Rows.Count == 0)
            {
                MessageBox.Show("Please add at least one order item.");
                return;
            }

            MySqlTransaction transaction = null;

            try
            {
                using (MySqlConnection conn = Db.GetConnection())
                {
                    conn.Open();
                    transaction = conn.BeginTransaction();

                    string orderQuery = @"
                        INSERT INTO orders
                        (customer_id, employee_id, order_datetime, status, notes)
                        VALUES
                        (@customer_id, @employee_id, NOW(), 'PAID', @notes);

                        SELECT LAST_INSERT_ID();";

                    MySqlCommand orderCmd = new MySqlCommand(orderQuery, conn, transaction);
                    orderCmd.Parameters.AddWithValue("@customer_id", Convert.ToInt32(cboCustomer.SelectedValue));
                    orderCmd.Parameters.AddWithValue("@employee_id", Convert.ToInt32(cboEmployee.SelectedValue));
                    orderCmd.Parameters.AddWithValue("@notes", txtNotes.Text.Trim());

                    int orderId = Convert.ToInt32(orderCmd.ExecuteScalar());

                    foreach (DataRow row in cartTable.Rows)
                    {
                        string itemQuery = @"
                            INSERT INTO order_items
                            (order_id, item_id, quantity, unit_price)
                            VALUES
                            (@order_id, @item_id, @quantity, @unit_price)";

                        MySqlCommand itemCmd = new MySqlCommand(itemQuery, conn, transaction);
                        itemCmd.Parameters.AddWithValue("@order_id", orderId);
                        itemCmd.Parameters.AddWithValue("@item_id", Convert.ToInt32(row["Item ID"]));
                        itemCmd.Parameters.AddWithValue("@quantity", Convert.ToInt32(row["Quantity"]));
                        itemCmd.Parameters.AddWithValue("@unit_price", Convert.ToDecimal(row["Unit Price"]));

                        itemCmd.ExecuteNonQuery();
                    }

                    transaction.Commit();

                    MessageBox.Show("Sales order saved successfully.");
                    ClearOrder();
                }
            }
            catch (Exception ex)
            {
                transaction?.Rollback();
                MessageBox.Show("Error saving order: " + ex.Message);
            }
        }

        private void BtnClear_Click(object sender, EventArgs e)
        {
            ClearOrder();
        }

        private void ComputeTotal()
        {
            decimal total = 0;

            foreach (DataRow row in cartTable.Rows)
            {
                total += Convert.ToDecimal(row["Subtotal"]);
            }

            txtTotal.Text = total.ToString("0.00");
        }

        private void ClearOrder()
        {
            cartTable.Rows.Clear();
            txtTotal.Text = "0.00";
            txtNotes.Clear();
            nudQuantity.Value = 1;

            if (cboCustomer.Items.Count > 0)
            {
                cboCustomer.SelectedIndex = 0;
            }

            if (cboEmployee.Items.Count > 0)
            {
                cboEmployee.SelectedIndex = 0;
            }

            if (cboMenuItem.Items.Count > 0)
            {
                cboMenuItem.SelectedIndex = 0;
            }
        }
    }
}