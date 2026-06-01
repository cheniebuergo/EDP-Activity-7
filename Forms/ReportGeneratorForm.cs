using System;
using System.Data;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using MySql.Data.MySqlClient;
using OfficeOpenXml;
using OfficeOpenXml.Drawing.Chart;
using OfficeOpenXml.Style;
using RestaurantIS.Data;

namespace RestaurantIS.Forms
{
    public class ReportGeneratorForm : Form
    {
        private Label lblTitle = new Label();
        private ComboBox cboReportType = new ComboBox();
        private TextBox txtPreparedBy = new TextBox();
        private DataGridView dgvReports = new DataGridView();
        private Button btnGenerate = new Button();
        private Button btnExport = new Button();
        private Button btnClose = new Button();

        private DataTable currentReportTable = new DataTable();
        private string currentReportTitle = "";

        public ReportGeneratorForm()
        {
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            Text = "Report Generator";
            StartPosition = FormStartPosition.CenterScreen;
            Size = new Size(1000, 650);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            BackColor = Color.FromArgb(245, 247, 250);

            lblTitle = new Label
            {
                Text = "Report Generation Module",
                Font = new Font("Segoe UI", 18, FontStyle.Bold),
                ForeColor = Color.FromArgb(30, 58, 138),
                AutoSize = true,
                Location = new Point(30, 25)
            };

            Label lblReportType = new Label
            {
                Text = "Report Type:",
                Location = new Point(30, 85),
                Size = new Size(100, 25),
                Font = new Font("Segoe UI", 10, FontStyle.Bold)
            };

            cboReportType = new ComboBox
            {
                Location = new Point(140, 82),
                Size = new Size(260, 30),
                DropDownStyle = ComboBoxStyle.DropDownList
            };

            cboReportType.Items.Add("Daily Sales Report");
            cboReportType.Items.Add("Order Receipts Report");
            cboReportType.Items.Add("Top Selling Items Report");
            cboReportType.SelectedIndex = 0;

            Label lblPreparedBy = new Label
            {
                Text = "Prepared / Signed By:",
                Location = new Point(430, 85),
                Size = new Size(150, 25),
                Font = new Font("Segoe UI", 10, FontStyle.Bold)
            };

            txtPreparedBy = new TextBox
            {
                Location = new Point(590, 82),
                Size = new Size(250, 30)
            };

            btnGenerate = new Button
            {
                Text = "Generate",
                Location = new Point(30, 130),
                Size = new Size(120, 38)
            };
            StylePrimaryButton(btnGenerate);
            btnGenerate.Click += BtnGenerate_Click;

            btnExport = new Button
            {
                Text = "Export to Excel",
                Location = new Point(160, 130),
                Size = new Size(150, 38)
            };
            StylePrimaryButton(btnExport);
            btnExport.Click += BtnExport_Click;

            btnClose = new Button
            {
                Text = "Close",
                Location = new Point(320, 130),
                Size = new Size(100, 38)
            };
            StyleSecondaryButton(btnClose);
            btnClose.Click += (s, e) => Close();

            dgvReports = new DataGridView
            {
                Location = new Point(30, 190),
                Size = new Size(920, 380),
                ReadOnly = true,
                AllowUserToAddRows = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                BackgroundColor = Color.White
            };

            Controls.Add(lblTitle);
            Controls.Add(lblReportType);
            Controls.Add(cboReportType);
            Controls.Add(lblPreparedBy);
            Controls.Add(txtPreparedBy);
            Controls.Add(btnGenerate);
            Controls.Add(btnExport);
            Controls.Add(btnClose);
            Controls.Add(dgvReports);
        }

        private void BtnGenerate_Click(object? sender, EventArgs e)
        {
            GenerateReport();
        }

        private void GenerateReport()
        {
            try
            {
                string selectedReport = cboReportType.SelectedItem?.ToString() ?? "";
                string query = "";

                if (selectedReport == "Daily Sales Report")
                {
                    currentReportTitle = "Daily Sales Report";

                    query = @"
                        SELECT
                            sales_date AS 'Sales Date',
                            total_orders AS 'Total Orders',
                            gross_sales AS 'Gross Sales'
                        FROM v_daily_sales
                        ORDER BY sales_date DESC";
                }
                else if (selectedReport == "Order Receipts Report")
                {
                    currentReportTitle = "Order Receipts Report";

                    query = @"
                        SELECT
                            order_id AS 'Order ID',
                            order_datetime AS 'Order Date',
                            status AS 'Status',
                            customer_name AS 'Customer',
                            handled_by AS 'Handled By',
                            order_total AS 'Order Total'
                        FROM v_order_receipts
                        ORDER BY order_datetime DESC";
                }
                else if (selectedReport == "Top Selling Items Report")
                {
                    currentReportTitle = "Top Selling Items Report";

                    query = @"
                        SELECT
                            item_id AS 'Item ID',
                            item_name AS 'Item Name',
                            category AS 'Category',
                            total_qty_sold AS 'Quantity Sold',
                            total_revenue AS 'Total Revenue'
                        FROM v_top_selling_items
                        ORDER BY total_qty_sold DESC, total_revenue DESC";
                }
                else
                {
                    MessageBox.Show("Please select a valid report type.");
                    return;
                }

                using (MySqlConnection conn = Db.GetConnection())
                {
                    conn.Open();

                    MySqlDataAdapter adapter = new MySqlDataAdapter(query, conn);
                    currentReportTable = new DataTable();
                    adapter.Fill(currentReportTable);

                    dgvReports.DataSource = currentReportTable;
                }

                if (currentReportTable.Rows.Count == 0)
                {
                    MessageBox.Show("No records found for this report.");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error generating report: " + ex.Message);
            }
        }

        private void BtnExport_Click(object? sender, EventArgs e)
        {
            if (currentReportTable == null || currentReportTable.Rows.Count == 0)
            {
                MessageBox.Show("Please generate a report first before exporting.");
                return;
            }

            if (string.IsNullOrWhiteSpace(txtPreparedBy.Text))
            {
                MessageBox.Show("Please enter the name of the person who will sign the report.");
                return;
            }

            SaveFileDialog saveFileDialog = new SaveFileDialog
            {
                Filter = "Excel Workbook (*.xlsx)|*.xlsx",
                Title = "Save Excel Report",
                FileName = currentReportTitle.Replace(" ", "_") + "_" + DateTime.Now.ToString("yyyyMMdd_HHmmss") + ".xlsx"
            };

            if (saveFileDialog.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    ExportToExcelWithChart(saveFileDialog.FileName);
                    MessageBox.Show("Report exported successfully.");
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error exporting report: " + ex.Message);
                }
            }
        }

        private void ExportToExcelWithChart(string filePath)
        {
            ExcelPackage.License.SetNonCommercialPersonal("Student Project");

            using (ExcelPackage package = new ExcelPackage())
            {
                ExcelWorksheet reportSheet = package.Workbook.Worksheets.Add("Report");
                ExcelWorksheet graphSheet = package.Workbook.Worksheets.Add("Graph");

                BuildReportSheet(reportSheet);
                BuildGraphSheetWithChart(graphSheet);

                FileInfo fileInfo = new FileInfo(filePath);

                if (fileInfo.Exists)
                {
                    fileInfo.Delete();
                }

                package.SaveAs(fileInfo);
            }
        }

        private void BuildReportSheet(ExcelWorksheet worksheet)
        {
            int totalColumns = currentReportTable.Columns.Count;
            int headerRow = 8;

            worksheet.Cells[1, 1].Value = "RESTAURANT INFORMATION SYSTEM";
            worksheet.Cells[1, 1, 1, totalColumns].Merge = true;
            worksheet.Cells[1, 1].Style.Font.Bold = true;
            worksheet.Cells[1, 1].Style.Font.Size = 16;
            worksheet.Cells[1, 1].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;

            worksheet.Cells[2, 1].Value = "COMPANY LOGO PLACEHOLDER";
            worksheet.Cells[2, 1, 3, totalColumns].Merge = true;
            worksheet.Cells[2, 1].Style.Font.Italic = true;
            worksheet.Cells[2, 1].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
            worksheet.Cells[2, 1].Style.VerticalAlignment = ExcelVerticalAlignment.Center;
            worksheet.Cells[2, 1, 3, totalColumns].Style.Border.BorderAround(ExcelBorderStyle.Thin);

            worksheet.Cells[5, 1].Value = currentReportTitle;
            worksheet.Cells[5, 1, 5, totalColumns].Merge = true;
            worksheet.Cells[5, 1].Style.Font.Bold = true;
            worksheet.Cells[5, 1].Style.Font.Size = 14;
            worksheet.Cells[5, 1].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;

            worksheet.Cells[6, 1].Value = "Generated Date:";
            worksheet.Cells[6, 2].Value = DateTime.Now.ToString("yyyy-MM-dd hh:mm tt");

            for (int col = 0; col < currentReportTable.Columns.Count; col++)
            {
                worksheet.Cells[headerRow, col + 1].Value = currentReportTable.Columns[col].ColumnName;
                worksheet.Cells[headerRow, col + 1].Style.Font.Bold = true;
                worksheet.Cells[headerRow, col + 1].Style.Fill.PatternType = ExcelFillStyle.Solid;
                worksheet.Cells[headerRow, col + 1].Style.Fill.BackgroundColor.SetColor(Color.LightGray);
                worksheet.Cells[headerRow, col + 1].Style.Border.BorderAround(ExcelBorderStyle.Thin);
            }

            for (int row = 0; row < currentReportTable.Rows.Count; row++)
            {
                for (int col = 0; col < currentReportTable.Columns.Count; col++)
                {
                    object value = currentReportTable.Rows[row][col];

                    worksheet.Cells[headerRow + 1 + row, col + 1].Value =
                        value == DBNull.Value ? "" : value;

                    worksheet.Cells[headerRow + 1 + row, col + 1].Style.Border.BorderAround(ExcelBorderStyle.Thin);
                }
            }

            int signatureRow = headerRow + currentReportTable.Rows.Count + 4;

            worksheet.Cells[signatureRow, 1].Value = "Prepared / Signed By:";
            worksheet.Cells[signatureRow + 1, 1, signatureRow + 1, 3].Style.Border.Bottom.Style = ExcelBorderStyle.Thin;
            worksheet.Cells[signatureRow + 2, 1].Value = txtPreparedBy.Text.Trim();
            worksheet.Cells[signatureRow + 3, 1].Value = "Signature over Printed Name";

            worksheet.Cells.AutoFitColumns();
        }

        private void BuildGraphSheetWithChart(ExcelWorksheet worksheet)
        {
            worksheet.Cells[1, 1].Value = currentReportTitle + " - Graph";
            worksheet.Cells[1, 1, 1, 4].Merge = true;
            worksheet.Cells[1, 1].Style.Font.Bold = true;
            worksheet.Cells[1, 1].Style.Font.Size = 14;
            worksheet.Cells[1, 1].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;

            worksheet.Cells[3, 1].Value = "Label";
            worksheet.Cells[3, 2].Value = "Value";

            worksheet.Cells[3, 1, 3, 2].Style.Font.Bold = true;
            worksheet.Cells[3, 1, 3, 2].Style.Fill.PatternType = ExcelFillStyle.Solid;
            worksheet.Cells[3, 1, 3, 2].Style.Fill.BackgroundColor.SetColor(Color.LightGray);
            worksheet.Cells[3, 1, 3, 2].Style.Border.BorderAround(ExcelBorderStyle.Thin);

            for (int i = 0; i < currentReportTable.Rows.Count; i++)
            {
                if (currentReportTitle == "Daily Sales Report")
                {
                    worksheet.Cells[i + 4, 1].Value = currentReportTable.Rows[i]["Sales Date"].ToString();
                    worksheet.Cells[i + 4, 2].Value = Convert.ToDouble(currentReportTable.Rows[i]["Gross Sales"]);
                }
                else if (currentReportTitle == "Order Receipts Report")
                {
                    worksheet.Cells[i + 4, 1].Value = "Order #" + currentReportTable.Rows[i]["Order ID"].ToString();
                    worksheet.Cells[i + 4, 2].Value = Convert.ToDouble(currentReportTable.Rows[i]["Order Total"]);
                }
                else if (currentReportTitle == "Top Selling Items Report")
                {
                    worksheet.Cells[i + 4, 1].Value = currentReportTable.Rows[i]["Item Name"].ToString();
                    worksheet.Cells[i + 4, 2].Value = Convert.ToDouble(currentReportTable.Rows[i]["Quantity Sold"]);
                }
            }

            int lastRow = currentReportTable.Rows.Count + 3;

            worksheet.Cells[3, 1, lastRow, 2].Style.Border.Top.Style = ExcelBorderStyle.Thin;
            worksheet.Cells[3, 1, lastRow, 2].Style.Border.Bottom.Style = ExcelBorderStyle.Thin;
            worksheet.Cells[3, 1, lastRow, 2].Style.Border.Left.Style = ExcelBorderStyle.Thin;
            worksheet.Cells[3, 1, lastRow, 2].Style.Border.Right.Style = ExcelBorderStyle.Thin;

            ExcelChart chart = worksheet.Drawings.AddChart("ReportChart", eChartType.ColumnClustered);
            chart.Title.Text = currentReportTitle;
            chart.SetPosition(3, 0, 4, 0);
            chart.SetSize(650, 350);

            ExcelRange valueRange = worksheet.Cells[4, 2, lastRow, 2];
            ExcelRange labelRange = worksheet.Cells[4, 1, lastRow, 1];

            ExcelChartSerie series = chart.Series.Add(valueRange, labelRange);

            if (currentReportTitle == "Daily Sales Report")
            {
                series.Header = "Gross Sales";
                chart.YAxis.Title.Text = "Gross Sales";
            }
            else if (currentReportTitle == "Order Receipts Report")
            {
                series.Header = "Order Total";
                chart.YAxis.Title.Text = "Order Total";
            }
            else if (currentReportTitle == "Top Selling Items Report")
            {
                series.Header = "Quantity Sold";
                chart.YAxis.Title.Text = "Quantity Sold";
            }

            chart.XAxis.Title.Text = "Label";

            worksheet.Cells.AutoFitColumns();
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