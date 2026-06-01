using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using MySql.Data.MySqlClient;
using RestaurantIS.Data;

namespace RestaurantIS.Forms
{
    public class MenuInventoryForm : Form
    {
        private DataGridView dgvMenuItems;

        private TextBox txtItemName;
        private TextBox txtCategory;
        private TextBox txtPrice;
        private CheckBox chkAvailable;

        private Button btnAdd;
        private Button btnUpdate;
        private Button btnDelete;
        private Button btnClear;
        private Button btnRefresh;

        private int selectedItemId = 0;

        public MenuInventoryForm()
        {
            InitializeComponent();
            LoadMenuItems();
        }

        private void InitializeComponent()
        {
            Text = "Menu / Inventory Transaction";
            StartPosition = FormStartPosition.CenterScreen;
            Size = new Size(900, 600);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;

            Label lblTitle = new Label
            {
                Text = "Menu / Inventory Transaction Module",
                Font = new Font("Segoe UI", 16, FontStyle.Bold),
                Location = new Point(20, 20),
                Size = new Size(500, 35)
            };

            Label lblItemName = new Label
            {
                Text = "Item Name:",
                Location = new Point(20, 80),
                Size = new Size(100, 25)
            };

            txtItemName = new TextBox
            {
                Location = new Point(130, 80),
                Size = new Size(220, 25)
            };

            Label lblCategory = new Label
            {
                Text = "Category:",
                Location = new Point(20, 120),
                Size = new Size(100, 25)
            };

            txtCategory = new TextBox
            {
                Location = new Point(130, 120),
                Size = new Size(220, 25)
            };

            Label lblPrice = new Label
            {
                Text = "Price:",
                Location = new Point(20, 160),
                Size = new Size(100, 25)
            };

            txtPrice = new TextBox
            {
                Location = new Point(130, 160),
                Size = new Size(220, 25)
            };

            chkAvailable = new CheckBox
            {
                Text = "Available",
                Location = new Point(130, 200),
                Size = new Size(120, 25),
                Checked = true
            };

            btnAdd = new Button
            {
                Text = "Add",
                Location = new Point(20, 250),
                Size = new Size(100, 35)
            };
            btnAdd.Click += BtnAdd_Click;

            btnUpdate = new Button
            {
                Text = "Update",
                Location = new Point(130, 250),
                Size = new Size(100, 35)
            };
            btnUpdate.Click += BtnUpdate_Click;

            btnDelete = new Button
            {
                Text = "Delete",
                Location = new Point(240, 250),
                Size = new Size(100, 35)
            };
            btnDelete.Click += BtnDelete_Click;

            btnClear = new Button
            {
                Text = "Clear",
                Location = new Point(20, 295),
                Size = new Size(100, 35)
            };
            btnClear.Click += BtnClear_Click;

            btnRefresh = new Button
            {
                Text = "Refresh",
                Location = new Point(130, 295),
                Size = new Size(100, 35)
            };
            btnRefresh.Click += BtnRefresh_Click;

            dgvMenuItems = new DataGridView
            {
                Location = new Point(380, 80),
                Size = new Size(480, 430),
                ReadOnly = true,
                AllowUserToAddRows = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
            };
            dgvMenuItems.CellClick += DgvMenuItems_CellClick;

            Controls.Add(lblTitle);
            Controls.Add(lblItemName);
            Controls.Add(txtItemName);
            Controls.Add(lblCategory);
            Controls.Add(txtCategory);
            Controls.Add(lblPrice);
            Controls.Add(txtPrice);
            Controls.Add(chkAvailable);

            Controls.Add(btnAdd);
            Controls.Add(btnUpdate);
            Controls.Add(btnDelete);
            Controls.Add(btnClear);
            Controls.Add(btnRefresh);

            Controls.Add(dgvMenuItems);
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
                            item_id AS 'Item ID',
                            item_name AS 'Item Name',
                            category AS 'Category',
                            price AS 'Price',
                            is_available AS 'Available'
                        FROM menu_items
                        ORDER BY item_id DESC";

                    MySqlDataAdapter adapter = new MySqlDataAdapter(query, conn);
                    DataTable table = new DataTable();
                    adapter.Fill(table);

                    dgvMenuItems.DataSource = table;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading menu items: " + ex.Message);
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
                        INSERT INTO menu_items
                        (item_name, category, price, is_available)
                        VALUES
                        (@item_name, @category, @price, @is_available)";

                    MySqlCommand cmd = new MySqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@item_name", txtItemName.Text.Trim());
                    cmd.Parameters.AddWithValue("@category", txtCategory.Text.Trim());
                    cmd.Parameters.AddWithValue("@price", Convert.ToDecimal(txtPrice.Text.Trim()));
                    cmd.Parameters.AddWithValue("@is_available", chkAvailable.Checked ? 1 : 0);

                    cmd.ExecuteNonQuery();
                }

                MessageBox.Show("Menu item added successfully.");
                ClearFields();
                LoadMenuItems();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error adding menu item: " + ex.Message);
            }
        }

        private void BtnUpdate_Click(object sender, EventArgs e)
        {
            if (selectedItemId == 0)
            {
                MessageBox.Show("Please select a menu item to update.");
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
                        UPDATE menu_items
                        SET
                            item_name = @item_name,
                            category = @category,
                            price = @price,
                            is_available = @is_available
                        WHERE item_id = @item_id";

                    MySqlCommand cmd = new MySqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@item_name", txtItemName.Text.Trim());
                    cmd.Parameters.AddWithValue("@category", txtCategory.Text.Trim());
                    cmd.Parameters.AddWithValue("@price", Convert.ToDecimal(txtPrice.Text.Trim()));
                    cmd.Parameters.AddWithValue("@is_available", chkAvailable.Checked ? 1 : 0);
                    cmd.Parameters.AddWithValue("@item_id", selectedItemId);

                    cmd.ExecuteNonQuery();
                }

                MessageBox.Show("Menu item updated successfully.");
                ClearFields();
                LoadMenuItems();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error updating menu item: " + ex.Message);
            }
        }

        private void BtnDelete_Click(object sender, EventArgs e)
        {
            if (selectedItemId == 0)
            {
                MessageBox.Show("Please select a menu item to delete.");
                return;
            }

            DialogResult result = MessageBox.Show(
                "Are you sure you want to delete this menu item?",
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

                    string query = "DELETE FROM menu_items WHERE item_id = @item_id";

                    MySqlCommand cmd = new MySqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@item_id", selectedItemId);

                    cmd.ExecuteNonQuery();
                }

                MessageBox.Show("Menu item deleted successfully.");
                ClearFields();
                LoadMenuItems();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error deleting menu item: " + ex.Message);
            }
        }

        private void BtnClear_Click(object sender, EventArgs e)
        {
            ClearFields();
        }

        private void BtnRefresh_Click(object sender, EventArgs e)
        {
            LoadMenuItems();
        }

        private void DgvMenuItems_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
            {
                return;
            }

            DataGridViewRow row = dgvMenuItems.Rows[e.RowIndex];

            selectedItemId = Convert.ToInt32(row.Cells["Item ID"].Value);
            txtItemName.Text = row.Cells["Item Name"].Value.ToString();
            txtCategory.Text = row.Cells["Category"].Value.ToString();
            txtPrice.Text = row.Cells["Price"].Value.ToString();

            object availableValue = row.Cells["Available"].Value;
            chkAvailable.Checked = availableValue != DBNull.Value && Convert.ToInt32(availableValue) == 1;
        }

        private bool ValidateInputs()
        {
            if (string.IsNullOrWhiteSpace(txtItemName.Text))
            {
                MessageBox.Show("Item name is required.");
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtCategory.Text))
            {
                MessageBox.Show("Category is required.");
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtPrice.Text))
            {
                MessageBox.Show("Price is required.");
                return false;
            }

            if (!decimal.TryParse(txtPrice.Text.Trim(), out decimal price))
            {
                MessageBox.Show("Price must be a valid number.");
                return false;
            }

            if (price <= 0)
            {
                MessageBox.Show("Price must be greater than zero.");
                return false;
            }

            return true;
        }

        private void ClearFields()
        {
            selectedItemId = 0;
            txtItemName.Clear();
            txtCategory.Clear();
            txtPrice.Clear();
            chkAvailable.Checked = true;
            dgvMenuItems.ClearSelection();
        }
    }
}