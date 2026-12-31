using System.Drawing;
using System.Windows.Forms;

namespace SmartGymManagementSystem.MemberForms
{
    partial class MemberDashboardForm
    {
        private System.ComponentModel.IContainer components = null;

        // Header Controls
        private Panel panelHeader;
        private Label lblTitle;
        private Label lblUserName;
        private Button btnLogout;
        private Button btnRefresh;

        // Main Panel
        private Panel panelMain;

        // Left Column Controls
        private Panel panelLeft;
        private GroupBox groupBasicInfo;
        private Label lblName;
        private Label lblNameValue;
        private Label lblMemberID;
        private Label lblMemberIDValue;
        private Label lblStatus;
        private Label lblStatusValue;

        private GroupBox groupMembership;
        private Label lblPlan;
        private Label lblPlanValue;
        private Label lblJoinDate;
        private Label lblJoinDateValue;
        private Label lblExpiryDate;
        private Label lblExpiryDateValue;

        // Right Column Controls
        private Panel panelRight;
        private GroupBox groupFitness;
        private Label lblHeight;
        private Label lblHeightValue;
        private Label lblWeight;
        private Label lblWeightValue;
        private Label lblBMI;
        private Label lblBMIValue;
        private Label lblBMIStatus;
        private Label lblBMIStatusValue;
        private Button btnViewFullCard;

        private GroupBox groupTrainer;
        private Label lblTrainer;
        private Label lblTrainerValue;
        private Label lblTrainerSpecialization;
        private Label lblTrainerSpecializationValue;
        private Label lblTrainerExperience;
        private Label lblTrainerExperienceValue;

        // Bottom Controls
        private Panel panelBottom;
        private GroupBox groupCountdown;
        private Label lblDaysLeft;
        private Label lblPercentage;
        private ProgressBar progressExpiry;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.panelHeader = new Panel();
            this.lblTitle = new Label();
            this.lblUserName = new Label();
            this.btnLogout = new Button();
            this.btnRefresh = new Button();
            this.panelMain = new Panel();
            this.panelLeft = new Panel();
            this.groupBasicInfo = new GroupBox();
            this.lblName = new Label();
            this.lblNameValue = new Label();
            this.lblMemberID = new Label();
            this.lblMemberIDValue = new Label();
            this.lblStatus = new Label();
            this.lblStatusValue = new Label();
            this.groupMembership = new GroupBox();
            this.lblPlan = new Label();
            this.lblPlanValue = new Label();
            this.lblJoinDate = new Label();
            this.lblJoinDateValue = new Label();
            this.lblExpiryDate = new Label();
            this.lblExpiryDateValue = new Label();
            this.panelRight = new Panel();
            this.groupFitness = new GroupBox();
            this.lblHeight = new Label();
            this.lblHeightValue = new Label();
            this.lblWeight = new Label();
            this.lblWeightValue = new Label();
            this.lblBMI = new Label();
            this.lblBMIValue = new Label();
            this.lblBMIStatus = new Label();
            this.lblBMIStatusValue = new Label();
            this.btnViewFullCard = new Button();
            this.groupTrainer = new GroupBox();
            this.lblTrainer = new Label();
            this.lblTrainerValue = new Label();
            this.lblTrainerSpecialization = new Label();
            this.lblTrainerSpecializationValue = new Label();
            this.lblTrainerExperience = new Label();
            this.lblTrainerExperienceValue = new Label();
            this.panelBottom = new Panel();
            this.groupCountdown = new GroupBox();
            this.lblDaysLeft = new Label();
            this.progressExpiry = new ProgressBar();
            this.lblPercentage = new Label();

            this.panelHeader.SuspendLayout();
            this.panelMain.SuspendLayout();
            this.panelLeft.SuspendLayout();
            this.groupBasicInfo.SuspendLayout();
            this.groupMembership.SuspendLayout();
            this.panelRight.SuspendLayout();
            this.groupFitness.SuspendLayout();
            this.groupTrainer.SuspendLayout();
            this.panelBottom.SuspendLayout();
            this.groupCountdown.SuspendLayout();
            this.SuspendLayout();

            // ========== panelHeader ==========
            this.panelHeader.BackColor = Color.FromArgb(25, 25, 25);
            this.panelHeader.Controls.Add(this.lblTitle);
            this.panelHeader.Controls.Add(this.lblUserName);
            this.panelHeader.Controls.Add(this.btnLogout);
            this.panelHeader.Controls.Add(this.btnRefresh);
            this.panelHeader.Dock = DockStyle.Top;
            this.panelHeader.Location = new Point(0, 0);
            this.panelHeader.Name = "panelHeader";
            this.panelHeader.Size = new Size(1200, 70);

            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            this.lblTitle.ForeColor = Color.White;
            this.lblTitle.Location = new Point(30, 15);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new Size(280, 32);
            this.lblTitle.Text = "🏋️ MEMBER DASHBOARD";

            this.lblUserName.AutoSize = true;
            this.lblUserName.Font = new Font("Segoe UI", 11F);
            this.lblUserName.ForeColor = Color.FromArgb(200, 200, 200);
            this.lblUserName.Location = new Point(30, 45);
            this.lblUserName.Name = "lblUserName";
            this.lblUserName.Size = new Size(120, 20);
            this.lblUserName.Text = "Welcome, Member";

            this.btnRefresh.BackColor = Color.FromArgb(64, 64, 64);
            this.btnRefresh.FlatStyle = FlatStyle.Flat;
            this.btnRefresh.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            this.btnRefresh.ForeColor = Color.White;
            this.btnRefresh.Location = new Point(1020, 18);
            this.btnRefresh.Name = "btnRefresh";
            this.btnRefresh.Size = new Size(90, 35);
            this.btnRefresh.Text = "🔄 REFRESH";
            this.btnRefresh.UseVisualStyleBackColor = false;
            this.btnRefresh.Cursor = Cursors.Hand;
            this.btnRefresh.Click += new System.EventHandler(this.btnRefresh_Click);

            this.btnLogout.BackColor = Color.FromArgb(220, 50, 50);
            this.btnLogout.FlatStyle = FlatStyle.Flat;
            this.btnLogout.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            this.btnLogout.ForeColor = Color.White;
            this.btnLogout.Location = new Point(1120, 18);
            this.btnLogout.Name = "btnLogout";
            this.btnLogout.Size = new Size(80, 35);
            this.btnLogout.Text = "LOGOUT";
            this.btnLogout.UseVisualStyleBackColor = false;
            this.btnLogout.Cursor = Cursors.Hand;
            this.btnLogout.Click += new System.EventHandler(this.btnLogout_Click);

            // ========== panelMain ==========
            this.panelMain.BackColor = Color.FromArgb(18, 18, 18);
            this.panelMain.Controls.Add(this.panelLeft);
            this.panelMain.Controls.Add(this.panelRight);
            this.panelMain.Controls.Add(this.panelBottom);
            this.panelMain.Dock = DockStyle.Fill;
            this.panelMain.Location = new Point(0, 70);
            this.panelMain.Name = "panelMain";
            this.panelMain.Padding = new Padding(20);
            this.panelMain.Size = new Size(1200, 630);

            // ========== panelLeft ==========
            this.panelLeft.Controls.Add(this.groupBasicInfo);
            this.panelLeft.Controls.Add(this.groupMembership);
            this.panelLeft.Location = new Point(20, 20);
            this.panelLeft.Name = "panelLeft";
            this.panelLeft.Size = new Size(370, 400);

            // groupBasicInfo
            this.groupBasicInfo.BackColor = Color.FromArgb(30, 30, 35);
            this.groupBasicInfo.Controls.Add(this.lblName);
            this.groupBasicInfo.Controls.Add(this.lblNameValue);
            this.groupBasicInfo.Controls.Add(this.lblMemberID);
            this.groupBasicInfo.Controls.Add(this.lblMemberIDValue);
            this.groupBasicInfo.Controls.Add(this.lblStatus);
            this.groupBasicInfo.Controls.Add(this.lblStatusValue);
            this.groupBasicInfo.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            this.groupBasicInfo.ForeColor = Color.White;
            this.groupBasicInfo.Location = new Point(0, 0);
            this.groupBasicInfo.Name = "groupBasicInfo";
            this.groupBasicInfo.Size = new Size(370, 180);
            this.groupBasicInfo.Text = "  BASIC INFORMATION  ";

            int yPos = 35;
            this.lblName.Location = new Point(20, yPos);
            this.lblName.Size = new Size(120, 25);
            this.lblName.Text = "Full Name:";
            this.lblNameValue.Location = new Point(150, yPos);
            this.lblNameValue.Size = new Size(200, 25);
            this.lblNameValue.Text = "--";

            yPos += 45;
            this.lblMemberID.Location = new Point(20, yPos);
            this.lblMemberID.Size = new Size(120, 25);
            this.lblMemberID.Text = "Member ID:";
            this.lblMemberIDValue.Location = new Point(150, yPos);
            this.lblMemberIDValue.Size = new Size(200, 25);
            this.lblMemberIDValue.Text = "--";

            yPos += 45;
            this.lblStatus.Location = new Point(20, yPos);
            this.lblStatus.Size = new Size(120, 25);
            this.lblStatus.Text = "Status:";
            this.lblStatusValue.Location = new Point(150, yPos);
            this.lblStatusValue.Size = new Size(180, 35);
            this.lblStatusValue.Text = "--";
            this.lblStatusValue.TextAlign = ContentAlignment.MiddleCenter;

            // groupMembership
            this.groupMembership.BackColor = Color.FromArgb(30, 30, 35);
            this.groupMembership.Controls.Add(this.lblPlan);
            this.groupMembership.Controls.Add(this.lblPlanValue);
            this.groupMembership.Controls.Add(this.lblJoinDate);
            this.groupMembership.Controls.Add(this.lblJoinDateValue);
            this.groupMembership.Controls.Add(this.lblExpiryDate);
            this.groupMembership.Controls.Add(this.lblExpiryDateValue);
            this.groupMembership.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            this.groupMembership.ForeColor = Color.White;
            this.groupMembership.Location = new Point(0, 190);
            this.groupMembership.Name = "groupMembership";
            this.groupMembership.Size = new Size(370, 210);
            this.groupMembership.Text = "  MEMBERSHIP DETAILS  ";

            yPos = 35;
            this.lblPlan.Location = new Point(20, yPos);
            this.lblPlan.Size = new Size(120, 25);
            this.lblPlan.Text = "Plan Type:";
            this.lblPlanValue.Location = new Point(150, yPos);
            this.lblPlanValue.Size = new Size(200, 25);
            this.lblPlanValue.Text = "--";

            yPos += 45;
            this.lblJoinDate.Location = new Point(20, yPos);
            this.lblJoinDate.Size = new Size(120, 25);
            this.lblJoinDate.Text = "Join Date:";
            this.lblJoinDateValue.Location = new Point(150, yPos);
            this.lblJoinDateValue.Size = new Size(200, 25);
            this.lblJoinDateValue.Text = "--";

            yPos += 45;
            this.lblExpiryDate.Location = new Point(20, yPos);
            this.lblExpiryDate.Size = new Size(120, 25);
            this.lblExpiryDate.Text = "Expiry Date:";
            this.lblExpiryDateValue.Location = new Point(150, yPos);
            this.lblExpiryDateValue.Size = new Size(200, 25);
            this.lblExpiryDateValue.Text = "--";

            // ========== panelRight ==========
            this.panelRight.Controls.Add(this.groupFitness);
            this.panelRight.Controls.Add(this.groupTrainer);
            this.panelRight.Location = new Point(410, 20);
            this.panelRight.Name = "panelRight";
            this.panelRight.Size = new Size(370, 400);

            // groupFitness
            this.groupFitness.BackColor = Color.FromArgb(30, 30, 35);
            this.groupFitness.Controls.Add(this.lblHeight);
            this.groupFitness.Controls.Add(this.lblHeightValue);
            this.groupFitness.Controls.Add(this.lblWeight);
            this.groupFitness.Controls.Add(this.lblWeightValue);
            this.groupFitness.Controls.Add(this.lblBMI);
            this.groupFitness.Controls.Add(this.lblBMIValue);
            this.groupFitness.Controls.Add(this.lblBMIStatus);
            this.groupFitness.Controls.Add(this.lblBMIStatusValue);
            this.groupFitness.Controls.Add(this.btnViewFullCard);
            this.groupFitness.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            this.groupFitness.ForeColor = Color.White;
            this.groupFitness.Location = new Point(0, 0);
            this.groupFitness.Name = "groupFitness";
            this.groupFitness.Size = new Size(370, 250);
            this.groupFitness.Text = "  FITNESS CARD  ";

            yPos = 35;
            this.lblHeight.Location = new Point(20, yPos);
            this.lblHeight.Size = new Size(120, 25);
            this.lblHeight.Text = "Height:";
            this.lblHeightValue.Location = new Point(150, yPos);
            this.lblHeightValue.Size = new Size(200, 25);
            this.lblHeightValue.Text = "--";

            yPos += 40;
            this.lblWeight.Location = new Point(20, yPos);
            this.lblWeight.Size = new Size(120, 25);
            this.lblWeight.Text = "Weight:";
            this.lblWeightValue.Location = new Point(150, yPos);
            this.lblWeightValue.Size = new Size(200, 25);
            this.lblWeightValue.Text = "--";

            yPos += 40;
            this.lblBMI.Location = new Point(20, yPos);
            this.lblBMI.Size = new Size(120, 25);
            this.lblBMI.Text = "BMI:";
            this.lblBMIValue.Location = new Point(150, yPos);
            this.lblBMIValue.Size = new Size(200, 25);
            this.lblBMIValue.Text = "--";

            yPos += 40;
            this.lblBMIStatus.Location = new Point(20, yPos);
            this.lblBMIStatus.Size = new Size(120, 25);
            this.lblBMIStatus.Text = "BMI Status:";
            this.lblBMIStatusValue.Location = new Point(150, yPos);
            this.lblBMIStatusValue.Size = new Size(180, 35);
            this.lblBMIStatusValue.Text = "--";
            this.lblBMIStatusValue.TextAlign = ContentAlignment.MiddleCenter;

            yPos += 50;
            this.btnViewFullCard.BackColor = Color.FromArgb(220, 50, 50);
            this.btnViewFullCard.FlatStyle = FlatStyle.Flat;
            this.btnViewFullCard.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            this.btnViewFullCard.ForeColor = Color.White;
            this.btnViewFullCard.Location = new Point(85, yPos);
            this.btnViewFullCard.Name = "btnViewFullCard";
            this.btnViewFullCard.Size = new Size(200, 40);
            this.btnViewFullCard.Text = "📋 VIEW FULL CARD";
            this.btnViewFullCard.UseVisualStyleBackColor = false;
            this.btnViewFullCard.Cursor = Cursors.Hand;
            this.btnViewFullCard.Click += new System.EventHandler(this.btnViewFullCard_Click);

            // groupTrainer
            this.groupTrainer.BackColor = Color.FromArgb(30, 30, 35);
            this.groupTrainer.Controls.Add(this.lblTrainer);
            this.groupTrainer.Controls.Add(this.lblTrainerValue);
            this.groupTrainer.Controls.Add(this.lblTrainerSpecialization);
            this.groupTrainer.Controls.Add(this.lblTrainerSpecializationValue);
            this.groupTrainer.Controls.Add(this.lblTrainerExperience);
            this.groupTrainer.Controls.Add(this.lblTrainerExperienceValue);
            this.groupTrainer.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            this.groupTrainer.ForeColor = Color.White;
            this.groupTrainer.Location = new Point(0, 260);
            this.groupTrainer.Name = "groupTrainer";
            this.groupTrainer.Size = new Size(370, 140);
            this.groupTrainer.Text = "  MY TRAINER  ";

            yPos = 35;
            this.lblTrainer.Location = new Point(20, yPos);
            this.lblTrainer.Size = new Size(120, 25);
            this.lblTrainer.Text = "Trainer Name:";
            this.lblTrainerValue.Location = new Point(150, yPos);
            this.lblTrainerValue.Size = new Size(200, 25);
            this.lblTrainerValue.Text = "Not Assigned";

            yPos += 40;
            this.lblTrainerSpecialization.Location = new Point(20, yPos);
            this.lblTrainerSpecialization.Size = new Size(120, 25);
            this.lblTrainerSpecialization.Text = "Specialization:";
            this.lblTrainerSpecializationValue.Location = new Point(150, yPos);
            this.lblTrainerSpecializationValue.Size = new Size(200, 25);
            this.lblTrainerSpecializationValue.Text = "--";

            yPos += 40;
            this.lblTrainerExperience.Location = new Point(20, yPos);
            this.lblTrainerExperience.Size = new Size(120, 25);
            this.lblTrainerExperience.Text = "Experience:";
            this.lblTrainerExperienceValue.Location = new Point(150, yPos);
            this.lblTrainerExperienceValue.Size = new Size(200, 25);
            this.lblTrainerExperienceValue.Text = "--";

            // ========== panelBottom ==========
            this.panelBottom.Controls.Add(this.groupCountdown);
            this.panelBottom.Location = new Point(20, 440);
            this.panelBottom.Name = "panelBottom";
            this.panelBottom.Size = new Size(760, 180);

            // groupCountdown
            this.groupCountdown.BackColor = Color.FromArgb(30, 30, 35);
            this.groupCountdown.Controls.Add(this.lblDaysLeft);
            this.groupCountdown.Controls.Add(this.progressExpiry);
            this.groupCountdown.Controls.Add(this.lblPercentage);
            this.groupCountdown.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            this.groupCountdown.ForeColor = Color.White;
            this.groupCountdown.Location = new Point(0, 0);
            this.groupCountdown.Name = "groupCountdown";
            this.groupCountdown.Size = new Size(760, 180);
            this.groupCountdown.Text = "  MEMBERSHIP COUNTDOWN  ";

            this.lblDaysLeft.Font = new Font("Segoe UI", 22F, FontStyle.Bold);
            this.lblDaysLeft.Location = new Point(20, 30);
            this.lblDaysLeft.Name = "lblDaysLeft";
            this.lblDaysLeft.Size = new Size(720, 50);
            this.lblDaysLeft.Text = "Calculating...";
            this.lblDaysLeft.TextAlign = ContentAlignment.MiddleCenter;

            this.progressExpiry.Location = new Point(50, 100);
            this.progressExpiry.Name = "progressExpiry";
            this.progressExpiry.Size = new Size(660, 30);
            this.progressExpiry.TabIndex = 0;
            this.progressExpiry.Value = 0;

            this.lblPercentage.Font = new Font("Segoe UI", 10F);
            this.lblPercentage.ForeColor = Color.FromArgb(180, 180, 180);
            this.lblPercentage.Location = new Point(50, 140);
            this.lblPercentage.Name = "lblPercentage";
            this.lblPercentage.Size = new Size(660, 25);
            this.lblPercentage.Text = "Loading...";
            this.lblPercentage.TextAlign = ContentAlignment.MiddleCenter;

            // MemberDashboardForm
            this.AutoScaleDimensions = new SizeF(6F, 13F);
            this.AutoScaleMode = AutoScaleMode.Font;
            this.ClientSize = new Size(1200, 700);
            this.Controls.Add(this.panelMain);
            this.Controls.Add(this.panelHeader);
            this.Name = "MemberDashboardForm";
            this.Text = "Member Dashboard";
            this.WindowState = FormWindowState.Maximized;

            this.panelHeader.ResumeLayout(false);
            this.panelHeader.PerformLayout();
            this.panelMain.ResumeLayout(false);
            this.panelLeft.ResumeLayout(false);
            this.groupBasicInfo.ResumeLayout(false);
            this.groupMembership.ResumeLayout(false);
            this.panelRight.ResumeLayout(false);
            this.groupFitness.ResumeLayout(false);
            this.groupTrainer.ResumeLayout(false);
            this.panelBottom.ResumeLayout(false);
            this.groupCountdown.ResumeLayout(false);
            this.ResumeLayout(false);
        }
    }
}