using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using SmartGymManagementSystem.BL;

namespace SmartGymManagementSystem.AdminForms  // CHANGE THIS
{
    public partial class DashboardForm : Form
    {
        private Dashboard dashboardLogic;
        private Member memberLogic;
        private string userRole;
        private string userName;

        public DashboardForm(string role, string name)
        {
            InitializeComponent();
            dashboardLogic = new Dashboard();
            memberLogic = new Member();
            userRole = role;
            userName = name;
            SetupForm();
            LoadDashboardData();
            ShowOverview();

            // Manually connect button events if needed
            ConnectButtonEvents();
        }

        private void ConnectButtonEvents()
        {
            // Make sure all buttons have click events
            if (btnOverview != null)
                btnOverview.Click += btnOverview_Click;

            if (btnMemberManagement != null)
                btnMemberManagement.Click += btnMemberManagement_Click;

            if (btnTrainerManagement != null)
                btnTrainerManagement.Click += btnTrainerManagement_Click;

            if (btnEquipmentManagement != null)
                btnEquipmentManagement.Click += btnEquipmentManagement_Click;

            if (btnBilling != null)
                btnBilling.Click += btnBilling_Click;

            if (btnLogout != null)
                btnLogout.Click += btnLogout_Click;
        }

        private void SetupForm()
        {
            this.Text = "Smart Gym Management System - Dashboard";
            this.StartPosition = FormStartPosition.CenterScreen;
            this.WindowState = FormWindowState.Maximized;

            if (lblWelcome != null)
                lblWelcome.Text = $"Welcome, {userName}";

            if (lblUserRole != null)
            {
                lblUserRole.Text = userRole;
                if (userRole == "Admin")
                    lblUserRole.BackColor = Color.FromArgb(220, 50, 50);
                else
                    lblUserRole.BackColor = Color.FromArgb(50, 150, 50);
            }

            if (userRole != "Admin")
            {
                if (btnMemberManagement != null)
                {
                    btnMemberManagement.Enabled = false;
                    btnMemberManagement.BackColor = Color.FromArgb(60, 60, 60);
                }
                if (btnTrainerManagement != null)
                {
                    btnTrainerManagement.Enabled = false;
                    btnTrainerManagement.BackColor = Color.FromArgb(60, 60, 60);
                }
                if (btnBilling != null)
                {
                    btnBilling.Enabled = false;
                    btnBilling.BackColor = Color.FromArgb(60, 60, 60);
                }
            }
        }

        private void ShowOverview()
        {
            if (panelMain != null && panelOverview != null)
            {
                panelMain.Controls.Clear();
                panelMain.Controls.Add(panelOverview);
                panelOverview.Dock = DockStyle.Fill;
                panelOverview.Visible = true;
                HighlightButton(btnOverview);
            }
        }

        private void HighlightButton(Button activeButton)
        {
            Button[] buttons = { btnOverview, btnMemberManagement, btnTrainerManagement, btnEquipmentManagement, btnBilling };
            foreach (Button btn in buttons)
            {
                if (btn != null)
                {
                    if (btn == activeButton)
                        btn.BackColor = Color.FromArgb(220, 50, 50);
                    else
                        btn.BackColor = Color.FromArgb(45, 45, 50);
                }
            }
        }

        private void LoadDashboardData()
        {
            try
            {
                DataTable stats = dashboardLogic.GetDashboardStats();
                foreach (DataRow row in stats.Rows)
                {
                    string metric = row["Metric"].ToString();
                    string value = row["Value"].ToString();

                    switch (metric)
                    {
                        case "Active Members":
                            if (lblActiveMembersValue != null)
                                lblActiveMembersValue.Text = value;
                            break;
                        case "Total Trainers":
                            if (lblTotalTrainersValue != null)
                                lblTotalTrainersValue.Text = value;
                            break;
                        case "Monthly Revenue":
                            if (lblMonthlyRevenueValue != null)
                                lblMonthlyRevenueValue.Text = value;
                            break;
                        case "Expiring Soon":
                            if (lblExpiringMembersValue != null)
                                lblExpiringMembersValue.Text = value;
                            break;
                    }
                }

                DataTable expiring = memberLogic.GetExpiringMembers();
                if (flowExpiryCards != null)
                {
                    flowExpiryCards.Controls.Clear();

                    if (expiring.Rows.Count == 0)
                    {
                        Label lblNoData = new Label();
                        lblNoData.Text = "✓ No members expiring soon!";
                        lblNoData.ForeColor = Color.FromArgb(100, 200, 100);
                        lblNoData.Font = new Font("Segoe UI", 12F);
                        lblNoData.AutoSize = true;
                        lblNoData.Padding = new Padding(10);
                        flowExpiryCards.Controls.Add(lblNoData);
                    }
                    else
                    {
                        foreach (DataRow row in expiring.Rows)
                        {
                            Panel card = CreateExpiryCard(row);
                            flowExpiryCards.Controls.Add(card);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading dashboard: {ex.Message}", "Error",
                              MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private Panel CreateExpiryCard(DataRow row)
        {
            Panel card = new Panel();
            card.BackColor = Color.FromArgb(35, 35, 40);
            card.Size = new Size(280, 110);
            card.Margin = new Padding(10, 10, 10, 10);
            card.Padding = new Padding(10);

            Label lblName = new Label();
            lblName.Text = row["FullName"].ToString();
            lblName.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblName.ForeColor = Color.White;
            lblName.Location = new Point(10, 10);
            lblName.Size = new Size(260, 25);

            Label lblPhone = new Label();
            lblPhone.Text = $"📞 {row["Phone"]}";
            lblPhone.Font = new Font("Segoe UI", 9F);
            lblPhone.ForeColor = Color.FromArgb(180, 180, 180);
            lblPhone.Location = new Point(10, 40);
            lblPhone.Size = new Size(260, 20);

            DateTime expiryDate = Convert.ToDateTime(row["ExpiryDate"]);
            int daysLeft = (expiryDate - DateTime.Now).Days;

            Label lblExpiry = new Label();
            if (daysLeft <= 0)
            {
                lblExpiry.Text = $"❌ Expired on: {expiryDate.ToShortDateString()}";
                lblExpiry.ForeColor = Color.FromArgb(255, 80, 80);
                card.BackColor = Color.FromArgb(80, 35, 35);
            }
            else
            {
                lblExpiry.Text = $"⚠️ Expires: {expiryDate.ToShortDateString()} ({daysLeft} days left)";
                if (daysLeft <= 7)
                {
                    lblExpiry.ForeColor = Color.FromArgb(255, 120, 50);
                    card.BackColor = Color.FromArgb(70, 50, 30);
                }
                else
                {
                    lblExpiry.ForeColor = Color.FromArgb(255, 200, 50);
                }
            }
            lblExpiry.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblExpiry.Location = new Point(10, 65);
            lblExpiry.Size = new Size(260, 25);

            card.Controls.Add(lblName);
            card.Controls.Add(lblPhone);
            card.Controls.Add(lblExpiry);

            // Make card clickable
            card.Cursor = Cursors.Hand;
            card.Click += (s, e) => {
                // Optional: Show member details when card is clicked
                MessageBox.Show($"Member: {row["FullName"]}\nPhone: {row["Phone"]}\nExpiry: {expiryDate.ToShortDateString()}",
                              "Member Details", MessageBoxButtons.OK, MessageBoxIcon.Information);
            };

            return card;
        }

        // ========== BUTTON CLICK EVENT HANDLERS ==========

        private void btnOverview_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Opening Overview...", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
            ShowOverview();
            LoadDashboardData();
            HighlightButton(btnOverview);
        }

        private void btnMemberManagement_Click(object sender, EventArgs e)
        {
            try
            {
                MessageBox.Show("Opening Member Management...", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
                MemberForm memberForm = new MemberForm(userRole);
                memberForm.ShowDialog();
                LoadDashboardData();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnTrainerManagement_Click(object sender, EventArgs e)
        {
            try
            {
                MessageBox.Show("Opening Trainer Management...", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
                TrainerForm trainerForm = new TrainerForm();
                trainerForm.ShowDialog();
                LoadDashboardData();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnEquipmentManagement_Click(object sender, EventArgs e)
        {
            try
            {
                MessageBox.Show("Opening Equipment Management...", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
                EquipmentForm equipmentForm = new EquipmentForm();
                equipmentForm.ShowDialog();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnBilling_Click(object sender, EventArgs e)
        {
            try
            {
                MessageBox.Show("Opening Billing Section...", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
                BillingForm billingForm = new BillingForm();
                billingForm.ShowDialog();
                LoadDashboardData();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show("Are you sure you want to logout?", "Confirm Logout",
                                  MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                LoginForm login = new LoginForm();
                login.Show();
                this.Close();
            }
        }
    }
}