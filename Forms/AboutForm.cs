using System.Drawing;
using System.Windows.Forms;

namespace RestaurantIS.Forms
{
    public class AboutForm : Form
    {
        public AboutForm()
        {
            Text = "About the Program";
            StartPosition = FormStartPosition.CenterParent;
            Size = new Size(620, 430);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            BackColor = Color.FromArgb(245, 247, 250);

            Panel header = new Panel
            {
                Dock = DockStyle.Top,
                Height = 75,
                BackColor = Color.FromArgb(30, 58, 138)
            };

            Label lblTitle = new Label
            {
                Text = "Restaurant Information System",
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

            Panel content = new Panel
            {
                BackColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle,
                Location = new Point(40, 100),
                Size = new Size(520, 210)
            };

            Label lblSystemName = new Label
            {
                Text = "System Overview",
                Font = new Font("Segoe UI", 11, FontStyle.Bold),
                Location = new Point(20, 18),
                AutoSize = true
            };

            Label lblInfo = new Label
            {
                Text =
                    "This system manages:\n\n" +
                    "• User Login\n" +
                    "• Password Recovery\n" +
                    "• Dashboard Summaries\n" +
                    "• Report Generation\n\n" +
                    "Developed using:\n" +
                    "• C# Windows Forms\n" +
                    "• VS Code\n" +
                    "• MySQL Workbench",
                Font = new Font("Segoe UI", 10),
                ForeColor = Color.FromArgb(31, 41, 55),
                Location = new Point(20, 50),
                Size = new Size(470, 140)
            };

            content.Controls.Add(lblSystemName);
            content.Controls.Add(lblInfo);

            Button btnClose = new Button
            {
                Text = "Close",
                Size = new Size(120, 40),
                Location = new Point(245, 335),
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(107, 114, 128),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 10, FontStyle.Bold)
            };
            btnClose.FlatAppearance.BorderSize = 0;
            btnClose.Click += (s, e) => Close();

            Controls.Add(header);
            Controls.Add(content);
            Controls.Add(btnClose);
        }
    }
}