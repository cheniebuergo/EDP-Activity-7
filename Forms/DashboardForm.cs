using System;
using System.Drawing;
using System.Windows.Forms;
using MySql.Data.MySqlClient;
using RestaurantIS.Data;
using RestaurantIS.Forms;

namespace RestaurantIS.Forms
{
    public class DashboardForm : Form
    {
        private Label lblCustomersValue = new Label();
        private Label lblOrdersValue = new Label();
        private Label lblMenuItemsValue = new Label();
        private Label lblSalesValue = new Label();

        private Button btnCustomers = new Button();
        private Button btnMenuInventory = new Button();
        private Button btnSalesOrder = new Button();
        private Button btnUserManagement = new Button();
        private Button btnReports = new Button();
        private Button btnAbout = new Button();
        private Button btnLogout = new Button();

        public DashboardForm()
        {
            Text = "Dashboard";
            StartPosition = FormStartPosition.CenterScreen;
            Size = new Size(950, 600);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            BackColor = Color.FromArgb(245, 247, 250);

            BuildHeader();
            BuildSummaryCards();
            BuildButtons();

            Load += DashboardForm_Load;
        }

        private void BuildHeader()
        {
            Panel header = new Panel
            {
                Dock = DockStyle.Top,
                Height = 80,
                BackColor = Color.FromArgb(30, 58, 138)
            };

            Label lblTitle = new Label
            {
                Text = "Restaurant Information System Dashboard",
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 18, FontStyle.Bold),
                AutoSize = true
            };

            header.Controls.Add(lblTitle);
            Controls.Add(header);

            header.Resize += (s, e) =>
            {
                lblTitle.Left = (header.Width - lblTitle.Width) / 2;
                lblTitle.Top = (header.Height - lblTitle.Height) / 2;
            };
        }

        private void BuildSummaryCards()
        {
            Panel card1 = CreateCard("Total Customers", out lblCustomersValue, new Point(70, 120));
            Panel card2 = CreateCard("Total Orders", out lblOrdersValue, new Point(500, 120));
            Panel card3 = CreateCard("Total Menu Items", out lblMenuItemsValue, new Point(70, 270));
            Panel card4 = CreateCard("Gross Sales", out lblSalesValue, new Point(500, 270));

            Controls.Add(card1);
            Controls.Add(card2);
            Controls.Add(card3);
            Controls.Add(card4);
        }

        private Panel CreateCard(string title, out Label valueLabel, Point location)
        {
            Panel card = new Panel
            {
                Size = new Size(320, 110),
                Location = location,
                BackColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle
            };

            Label lblTitle = new Label
            {
                Text = title,
                Font = new Font("Segoe UI", 11, FontStyle.Bold),
                ForeColor = Color.FromArgb(55, 65, 81),
                AutoSize = true,
                Location = new Point(20, 18)
            };

            valueLabel = new Label
            {
                Text = "0",
                Font = new Font("Segoe UI", 22, FontStyle.Bold),
                ForeColor = Color.FromArgb(30, 58, 138),
                AutoSize = true,
                Location = new Point(20, 48)
            };

            card.Controls.Add(lblTitle);
            card.Controls.Add(valueLabel);

            return card;
        }

        private void BuildButtons()
        {
            btnCustomers.Text = "Customers";
            btnCustomers.Size = new Size(120, 42);
            btnCustomers.Location = new Point(20, 460);
            StylePrimaryButton(btnCustomers);
            btnCustomers.Click += (s, e) => new CustomerTransactionForm().ShowDialog();

            btnMenuInventory.Text = "Menu";
            btnMenuInventory.Size = new Size(120, 42);
            btnMenuInventory.Location = new Point(150, 460);
            StylePrimaryButton(btnMenuInventory);
            btnMenuInventory.Click += (s, e) => new MenuInventoryForm().ShowDialog();

            btnSalesOrder.Text = "Sales Order";
            btnSalesOrder.Size = new Size(120, 42);
            btnSalesOrder.Location = new Point(280, 460);
            StylePrimaryButton(btnSalesOrder);
            btnSalesOrder.Click += (s, e) => new SalesOrderForm().ShowDialog();

            btnUserManagement.Text = "Users";
            btnUserManagement.Size = new Size(120, 42);
            btnUserManagement.Location = new Point(410, 460);
            StylePrimaryButton(btnUserManagement);
            btnUserManagement.Click += (s, e) => new UserManagementForm().ShowDialog();

            btnReports.Text = "Reports";
            btnReports.Size = new Size(120, 42);
            btnReports.Location = new Point(540, 460);
            StylePrimaryButton(btnReports);
            btnReports.Click += (s, e) => new ReportGeneratorForm().ShowDialog();

            btnAbout.Text = "About";
            btnAbout.Size = new Size(120, 42);
            btnAbout.Location = new Point(670, 460);
            StyleSecondaryButton(btnAbout);
            btnAbout.Click += (s, e) => new AboutForm().ShowDialog();

            btnLogout.Text = "Logout";
            btnLogout.Size = new Size(120, 42);
            btnLogout.Location = new Point(800, 460);
            StyleDangerButton(btnLogout);
            btnLogout.Click += (s, e) =>
            {
                Hide();
                LoginForm login = new LoginForm();
                login.Show();
                Close();
            };

            Controls.Add(btnCustomers);
            Controls.Add(btnMenuInventory);
            Controls.Add(btnSalesOrder);
            Controls.Add(btnUserManagement);
            Controls.Add(btnReports);
            Controls.Add(btnAbout);
            Controls.Add(btnLogout);
        }

        private void DashboardForm_Load(object? sender, EventArgs e)
        {
            try
            {
                using MySqlConnection conn = Db.GetConnection();
                conn.Open();

                lblCustomersValue.Text = GetValue(conn, "SELECT COUNT(*) FROM customers");
                lblOrdersValue.Text = GetValue(conn, "SELECT COUNT(*) FROM orders");
                lblMenuItemsValue.Text = GetValue(conn, "SELECT COUNT(*) FROM menu_items");
                lblSalesValue.Text = "₱ " + GetValue(conn, "SELECT IFNULL(SUM(gross_sales),0) FROM v_daily_sales");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading dashboard: " + ex.Message);
            }
        }

        private string GetValue(MySqlConnection conn, string sql)
        {
            using MySqlCommand cmd = new MySqlCommand(sql, conn);
            return cmd.ExecuteScalar()?.ToString() ?? "0";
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
    }
}