using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using SmartGymManagementSystem.BL;

namespace SmartGymManagementSystem.MemberForms
{
    public partial class MemberDashboardForm : Form
    {
        private Member memberLogic;
        private Trainer trainerLogic;
        private int memberID;
        private string memberName;
        private Timer expiryTimer;

        public MemberDashboardForm(int memID, string name)
        {
            InitializeComponent();
            memberLogic = new Member();
            trainerLogic = new Trainer();
            memberID = memID;
            memberName = name;

            // Set welcome message
            lblUserName.Text = $"Welcome, {name}";

            LoadMemberData();
            StartExpiryTimer();
        }

        private void LoadMemberData()
        {
            try
            {
                DataTable members = memberLogic.GetAllMembers();
                DataRow[] rows = members.Select($"MemberID = {memberID}");

                if (rows.Length > 0)
                {
                    DataRow row = rows[0];

                    lblNameValue.Text = row["FullName"].ToString();
                    lblMemberIDValue.Text = memberID.ToString();

                    string status = row["Status"].ToString();
                    DateTime expiryDate = Convert.ToDateTime(row["ExpiryDate"]);

                    if (status == "Expired" || expiryDate < DateTime.Now)
                    {
                        lblStatusValue.BackColor = Color.FromArgb(220, 50, 50);
                        lblStatusValue.Text = "❌ EXPIRED";
                    }
                    else
                    {
                        lblStatusValue.BackColor = Color.FromArgb(50, 150, 50);
                        lblStatusValue.Text = "✅ ACTIVE";
                    }

                    lblPlanValue.Text = row["PlanType"].ToString();
                    DateTime joinDate = Convert.ToDateTime(row["RegistrationDate"]);
                    lblJoinDateValue.Text = joinDate.ToShortDateString();
                    lblExpiryDateValue.Text = expiryDate.ToShortDateString();

                    decimal height = Convert.ToDecimal(row["Height"]);
                    decimal weight = Convert.ToDecimal(row["Weight"]);
                    lblHeightValue.Text = $"{height} cm";
                    lblWeightValue.Text = $"{weight} kg";

                    decimal bmi = memberLogic.CalculateBMI(weight, height);
                    string bmiStatus = memberLogic.GetBMIStatus(bmi);
                    lblBMIValue.Text = $"{bmi:F2}";
                    lblBMIStatusValue.Text = bmiStatus;

                    if (bmiStatus == "Normal")
                        lblBMIStatusValue.BackColor = Color.FromArgb(50, 150, 50);
                    else if (bmiStatus == "Overweight" || bmiStatus == "Obese")
                        lblBMIStatusValue.BackColor = Color.FromArgb(220, 150, 50);
                    else
                        lblBMIStatusValue.BackColor = Color.FromArgb(220, 120, 30);

                    string trainerName = row["TrainerName"] != DBNull.Value ? row["TrainerName"].ToString() : "Not Assigned";
                    lblTrainerValue.Text = trainerName;

                    if (trainerName != "Not Assigned")
                    {
                        DataTable trainers = trainerLogic.GetAllTrainers();
                        DataRow[] trainerRows = trainers.Select($"FullName = '{trainerName}'");
                        if (trainerRows.Length > 0)
                        {
                            lblTrainerSpecializationValue.Text = trainerRows[0]["Specialization"].ToString();
                            lblTrainerExperienceValue.Text = $"{trainerRows[0]["Experience"]} years";
                        }
                    }

                    UpdateExpiryProgress(joinDate, expiryDate);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void UpdateExpiryProgress(DateTime joinDate, DateTime expiryDate)
        {
            DateTime today = DateTime.Now;

            if (today >= expiryDate)
            {
                progressExpiry.Value = 100;
                lblDaysLeft.Text = "⚠️ MEMBERSHIP EXPIRED ⚠️";
                lblDaysLeft.ForeColor = Color.FromArgb(255, 80, 80);
                lblPercentage.Text = "Please renew your membership";
            }
            else
            {
                int daysLeft = (expiryDate - today).Days;
                TimeSpan totalDuration = expiryDate - joinDate;
                TimeSpan elapsed = today - joinDate;
                int percentage = (int)((elapsed.TotalDays / totalDuration.TotalDays) * 100);
                if (percentage > 100) percentage = 100;

                progressExpiry.Value = percentage;
                lblDaysLeft.Text = $"{daysLeft} DAYS REMAINING";

                if (daysLeft <= 7)
                {
                    lblDaysLeft.ForeColor = Color.FromArgb(255, 80, 80);
                    progressExpiry.ForeColor = Color.FromArgb(255, 80, 80);
                }
                else if (daysLeft <= 30)
                {
                    lblDaysLeft.ForeColor = Color.FromArgb(255, 180, 50);
                    progressExpiry.ForeColor = Color.FromArgb(255, 180, 50);
                }
                else
                {
                    lblDaysLeft.ForeColor = Color.FromArgb(100, 255, 100);
                    progressExpiry.ForeColor = Color.FromArgb(50, 150, 50);
                }

                lblPercentage.Text = $"{percentage}% of membership used";
            }
        }

        private void StartExpiryTimer()
        {
            expiryTimer = new Timer();
            expiryTimer.Interval = 60000;
            expiryTimer.Tick += (s, e) => {
                try
                {
                    DataTable members = memberLogic.GetAllMembers();
                    DataRow[] rows = members.Select($"MemberID = {memberID}");
                    if (rows.Length > 0)
                    {
                        DateTime expiryDate = Convert.ToDateTime(rows[0]["ExpiryDate"]);
                        DateTime joinDate = Convert.ToDateTime(rows[0]["RegistrationDate"]);
                        UpdateExpiryProgress(joinDate, expiryDate);
                    }
                }
                catch { }
            };
            expiryTimer.Start();
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadMemberData();
            MessageBox.Show("Dashboard refreshed!", "Refresh", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnViewFullCard_Click(object sender, EventArgs e)
        {
            string fitnessCard = $@"
╔══════════════════════════════════════════════════════════════════════╗
║                         FITNESS CARD                                 ║
╠══════════════════════════════════════════════════════════════════════╣
║ Member ID: {memberID,-60}║
║ Name: {lblNameValue.Text,-60}║
║ Plan Type: {lblPlanValue.Text,-55}║
║ Height: {lblHeightValue.Text,-58}║
║ Weight: {lblWeightValue.Text,-58}║
║ BMI: {lblBMIValue.Text,-61}║
║ BMI Status: {lblBMIStatusValue.Text,-54}║
║ Trainer: {lblTrainerValue.Text,-57}║
║ Status: {lblStatusValue.Text,-57}║
║ Join Date: {lblJoinDateValue.Text,-55}║
║ Expiry Date: {lblExpiryDateValue.Text,-53}║
╚══════════════════════════════════════════════════════════════════════╝
";
            MessageBox.Show(fitnessCard, "Fitness Card", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            expiryTimer?.Stop();
            LoginForm login = new LoginForm();
            login.Show();
            this.Close();
        }
    }
}