using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using SmartGymManagementSystem.BL;

namespace SmartGymManagementSystem.AdminForms  // CHANGE THIS
{
    public partial class DashboardForm : Form
    {
        private System.ComponentModel.IContainer components = null;

        // Header Controls
        private System.Windows.Forms.Panel panelHeader;
        private System.Windows.Forms.Label lblWelcome;
        private System.Windows.Forms.Label lblUserRole;
        private System.Windows.Forms.Button btnLogout;

        // Sidebar Controls
        private System.Windows.Forms.Panel panelSidebar;
        private System.Windows.Forms.Button btnOverview;
        private System.Windows.Forms.Button btnMemberManagement;
        private System.Windows.Forms.Button btnTrainerManagement;
        private System.Windows.Forms.Button btnEquipmentManagement;
        private System.Windows.Forms.Button btnBilling;

        // Main Panel
        private System.Windows.Forms.Panel panelMain;

        // Overview Panel
        private System.Windows.Forms.Panel panelOverview;
        private System.Windows.Forms.Label lblStatsTitle;

        // Statistics Cards
        private System.Windows.Forms.Panel cardActiveMembers;
        private System.Windows.Forms.Label lblActiveMembersValue;
        private System.Windows.Forms.Label lblActiveMembersTitle;
        private System.Windows.Forms.Panel cardTotalTrainers;
        private System.Windows.Forms.Label lblTotalTrainersValue;
        private System.Windows.Forms.Label lblTotalTrainersTitle;
        private System.Windows.Forms.Panel cardMonthlyRevenue;
        private System.Windows.Forms.Label lblMonthlyRevenueValue;
        private System.Windows.Forms.Label lblMonthlyRevenueTitle;
        private System.Windows.Forms.Panel cardExpiringSoon;
        private System.Windows.Forms.Label lblExpiringMembersValue;
        private System.Windows.Forms.Label lblExpiringMembersTitle;

        // Expiring Members List
        private System.Windows.Forms.Label lblExpiryListTitle;
        private System.Windows.Forms.FlowLayoutPanel flowExpiryCards;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.panelHeader = new System.Windows.Forms.Panel();
            this.lblWelcome = new System.Windows.Forms.Label();
            this.lblUserRole = new System.Windows.Forms.Label();
            this.btnLogout = new System.Windows.Forms.Button();
            this.panelSidebar = new System.Windows.Forms.Panel();
            this.btnOverview = new System.Windows.Forms.Button();
            this.btnMemberManagement = new System.Windows.Forms.Button();
            this.btnTrainerManagement = new System.Windows.Forms.Button();
            this.btnEquipmentManagement = new System.Windows.Forms.Button();
            this.btnBilling = new System.Windows.Forms.Button();
            this.panelMain = new System.Windows.Forms.Panel();
            this.panelOverview = new System.Windows.Forms.Panel();
            this.lblStatsTitle = new System.Windows.Forms.Label();
            this.cardActiveMembers = new System.Windows.Forms.Panel();
            this.lblActiveMembersTitle = new System.Windows.Forms.Label();
            this.lblActiveMembersValue = new System.Windows.Forms.Label();
            this.cardTotalTrainers = new System.Windows.Forms.Panel();
            this.lblTotalTrainersTitle = new System.Windows.Forms.Label();
            this.lblTotalTrainersValue = new System.Windows.Forms.Label();
            this.cardMonthlyRevenue = new System.Windows.Forms.Panel();
            this.lblMonthlyRevenueTitle = new System.Windows.Forms.Label();
            this.lblMonthlyRevenueValue = new System.Windows.Forms.Label();
            this.cardExpiringSoon = new System.Windows.Forms.Panel();
            this.lblExpiringMembersTitle = new System.Windows.Forms.Label();
            this.lblExpiringMembersValue = new System.Windows.Forms.Label();
            this.lblExpiryListTitle = new System.Windows.Forms.Label();
            this.flowExpiryCards = new System.Windows.Forms.FlowLayoutPanel();

            this.panelHeader.SuspendLayout();
            this.panelSidebar.SuspendLayout();
            this.panelMain.SuspendLayout();
            this.panelOverview.SuspendLayout();
            this.cardActiveMembers.SuspendLayout();
            this.cardTotalTrainers.SuspendLayout();
            this.cardMonthlyRevenue.SuspendLayout();
            this.cardExpiringSoon.SuspendLayout();
            this.SuspendLayout();

            // ========== panelHeader ==========
            this.panelHeader.BackColor = System.Drawing.Color.FromArgb(25, 25, 25);
            this.panelHeader.Controls.Add(this.lblWelcome);
            this.panelHeader.Controls.Add(this.lblUserRole);
            this.panelHeader.Controls.Add(this.btnLogout);
            this.panelHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelHeader.Location = new System.Drawing.Point(0, 0);
            this.panelHeader.Name = "panelHeader";
            this.panelHeader.Size = new System.Drawing.Size(1200, 70);
            this.panelHeader.TabIndex = 0;

            this.lblWelcome.AutoSize = true;
            this.lblWelcome.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblWelcome.ForeColor = System.Drawing.Color.White;
            this.lblWelcome.Location = new System.Drawing.Point(30, 20);
            this.lblWelcome.Name = "lblWelcome";
            this.lblWelcome.Size = new System.Drawing.Size(156, 30);
            this.lblWelcome.TabIndex = 0;
            this.lblWelcome.Text = "Welcome, admin";

            this.lblUserRole.BackColor = System.Drawing.Color.FromArgb(220, 50, 50);
            this.lblUserRole.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblUserRole.ForeColor = System.Drawing.Color.White;
            this.lblUserRole.Location = new System.Drawing.Point(30, 45);
            this.lblUserRole.Name = "lblUserRole";
            this.lblUserRole.Padding = new System.Windows.Forms.Padding(10, 3, 10, 3);
            this.lblUserRole.Size = new System.Drawing.Size(70, 25);
            this.lblUserRole.TabIndex = 1;
            this.lblUserRole.Text = "Admin";
            this.lblUserRole.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;

            this.btnLogout.BackColor = System.Drawing.Color.FromArgb(220, 50, 50);
            this.btnLogout.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLogout.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnLogout.ForeColor = System.Drawing.Color.White;
            this.btnLogout.Location = new System.Drawing.Point(1100, 20);
            this.btnLogout.Name = "btnLogout";
            this.btnLogout.Size = new System.Drawing.Size(80, 35);
            this.btnLogout.TabIndex = 2;
            this.btnLogout.Text = "Logout";
            this.btnLogout.UseVisualStyleBackColor = false;
            this.btnLogout.Cursor = System.Windows.Forms.Cursors.Hand;

            // ========== panelSidebar ==========
            this.panelSidebar.BackColor = System.Drawing.Color.FromArgb(30, 30, 35);
            this.panelSidebar.Controls.Add(this.btnOverview);
            this.panelSidebar.Controls.Add(this.btnMemberManagement);
            this.panelSidebar.Controls.Add(this.btnTrainerManagement);
            this.panelSidebar.Controls.Add(this.btnEquipmentManagement);
            this.panelSidebar.Controls.Add(this.btnBilling);
            this.panelSidebar.Dock = System.Windows.Forms.DockStyle.Left;
            this.panelSidebar.Location = new System.Drawing.Point(0, 70);
            this.panelSidebar.Name = "panelSidebar";
            this.panelSidebar.Size = new System.Drawing.Size(220, 650);
            this.panelSidebar.TabIndex = 1;

            // btnOverview
            this.btnOverview.BackColor = System.Drawing.Color.FromArgb(220, 50, 50);
            this.btnOverview.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnOverview.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.btnOverview.ForeColor = System.Drawing.Color.White;
            this.btnOverview.Location = new System.Drawing.Point(0, 0);
            this.btnOverview.Name = "btnOverview";
            this.btnOverview.Padding = new System.Windows.Forms.Padding(20, 0, 0, 0);
            this.btnOverview.Size = new System.Drawing.Size(220, 50);
            this.btnOverview.TabIndex = 0;
            this.btnOverview.Text = "📊  Overview";
            this.btnOverview.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnOverview.UseVisualStyleBackColor = false;
            this.btnOverview.Cursor = System.Windows.Forms.Cursors.Hand;

            // btnMemberManagement
            this.btnMemberManagement.BackColor = System.Drawing.Color.FromArgb(45, 45, 50);
            this.btnMemberManagement.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnMemberManagement.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.btnMemberManagement.ForeColor = System.Drawing.Color.White;
            this.btnMemberManagement.Location = new System.Drawing.Point(0, 60);
            this.btnMemberManagement.Name = "btnMemberManagement";
            this.btnMemberManagement.Padding = new System.Windows.Forms.Padding(20, 0, 0, 0);
            this.btnMemberManagement.Size = new System.Drawing.Size(220, 50);
            this.btnMemberManagement.TabIndex = 1;
            this.btnMemberManagement.Text = "👥  Member Management";
            this.btnMemberManagement.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnMemberManagement.UseVisualStyleBackColor = false;
            this.btnMemberManagement.Cursor = System.Windows.Forms.Cursors.Hand;

            // btnTrainerManagement
            this.btnTrainerManagement.BackColor = System.Drawing.Color.FromArgb(45, 45, 50);
            this.btnTrainerManagement.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnTrainerManagement.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.btnTrainerManagement.ForeColor = System.Drawing.Color.White;
            this.btnTrainerManagement.Location = new System.Drawing.Point(0, 120);
            this.btnTrainerManagement.Name = "btnTrainerManagement";
            this.btnTrainerManagement.Padding = new System.Windows.Forms.Padding(20, 0, 0, 0);
            this.btnTrainerManagement.Size = new System.Drawing.Size(220, 50);
            this.btnTrainerManagement.TabIndex = 2;
            this.btnTrainerManagement.Text = "🏋️  Trainer Management";
            this.btnTrainerManagement.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnTrainerManagement.UseVisualStyleBackColor = false;
            this.btnTrainerManagement.Cursor = System.Windows.Forms.Cursors.Hand;

            // btnEquipmentManagement
            this.btnEquipmentManagement.BackColor = System.Drawing.Color.FromArgb(45, 45, 50);
            this.btnEquipmentManagement.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnEquipmentManagement.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.btnEquipmentManagement.ForeColor = System.Drawing.Color.White;
            this.btnEquipmentManagement.Location = new System.Drawing.Point(0, 180);
            this.btnEquipmentManagement.Name = "btnEquipmentManagement";
            this.btnEquipmentManagement.Padding = new System.Windows.Forms.Padding(20, 0, 0, 0);
            this.btnEquipmentManagement.Size = new System.Drawing.Size(220, 50);
            this.btnEquipmentManagement.TabIndex = 3;
            this.btnEquipmentManagement.Text = "⚙️  Equipment Management";
            this.btnEquipmentManagement.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnEquipmentManagement.UseVisualStyleBackColor = false;
            this.btnEquipmentManagement.Cursor = System.Windows.Forms.Cursors.Hand;

            // btnBilling
            this.btnBilling.BackColor = System.Drawing.Color.FromArgb(45, 45, 50);
            this.btnBilling.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnBilling.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.btnBilling.ForeColor = System.Drawing.Color.White;
            this.btnBilling.Location = new System.Drawing.Point(0, 240);
            this.btnBilling.Name = "btnBilling";
            this.btnBilling.Padding = new System.Windows.Forms.Padding(20, 0, 0, 0);
            this.btnBilling.Size = new System.Drawing.Size(220, 50);
            this.btnBilling.TabIndex = 4;
            this.btnBilling.Text = "💰  Billing";
            this.btnBilling.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnBilling.UseVisualStyleBackColor = false;
            this.btnBilling.Cursor = System.Windows.Forms.Cursors.Hand;

            // ========== panelMain ==========
            this.panelMain.BackColor = System.Drawing.Color.FromArgb(18, 18, 18);
            this.panelMain.Controls.Add(this.panelOverview);
            this.panelMain.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelMain.Location = new System.Drawing.Point(220, 70);
            this.panelMain.Name = "panelMain";
            this.panelMain.Padding = new System.Windows.Forms.Padding(20);
            this.panelMain.Size = new System.Drawing.Size(980, 650);
            this.panelMain.TabIndex = 2;

            // ========== panelOverview ==========
            this.panelOverview.BackColor = System.Drawing.Color.FromArgb(18, 18, 18);
            this.panelOverview.Controls.Add(this.lblStatsTitle);
            this.panelOverview.Controls.Add(this.cardActiveMembers);
            this.panelOverview.Controls.Add(this.cardTotalTrainers);
            this.panelOverview.Controls.Add(this.cardMonthlyRevenue);
            this.panelOverview.Controls.Add(this.cardExpiringSoon);
            this.panelOverview.Controls.Add(this.lblExpiryListTitle);
            this.panelOverview.Controls.Add(this.flowExpiryCards);
            this.panelOverview.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelOverview.Location = new System.Drawing.Point(20, 20);
            this.panelOverview.Name = "panelOverview";
            this.panelOverview.Size = new System.Drawing.Size(940, 610);
            this.panelOverview.TabIndex = 0;

            // lblStatsTitle
            this.lblStatsTitle.AutoSize = true;
            this.lblStatsTitle.Font = new System.Drawing.Font("Segoe UI", 20F, System.Drawing.FontStyle.Bold);
            this.lblStatsTitle.ForeColor = System.Drawing.Color.White;
            this.lblStatsTitle.Location = new System.Drawing.Point(0, 0);
            this.lblStatsTitle.Name = "lblStatsTitle";
            this.lblStatsTitle.Size = new System.Drawing.Size(242, 37);
            this.lblStatsTitle.TabIndex = 0;
            this.lblStatsTitle.Text = "Dashboard Statistics";

            // ========== Card 1 - Active Members ==========
            this.cardActiveMembers.BackColor = System.Drawing.Color.FromArgb(30, 30, 35);
            this.cardActiveMembers.Controls.Add(this.lblActiveMembersTitle);
            this.cardActiveMembers.Controls.Add(this.lblActiveMembersValue);
            this.cardActiveMembers.Location = new System.Drawing.Point(0, 50);
            this.cardActiveMembers.Name = "cardActiveMembers";
            this.cardActiveMembers.Padding = new System.Windows.Forms.Padding(15);
            this.cardActiveMembers.Size = new System.Drawing.Size(220, 120);
            this.cardActiveMembers.TabIndex = 1;

            this.lblActiveMembersTitle.AutoSize = true;
            this.lblActiveMembersTitle.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblActiveMembersTitle.ForeColor = System.Drawing.Color.FromArgb(180, 180, 180);
            this.lblActiveMembersTitle.Location = new System.Drawing.Point(15, 15);
            this.lblActiveMembersTitle.Name = "lblActiveMembersTitle";
            this.lblActiveMembersTitle.Size = new System.Drawing.Size(103, 19);
            this.lblActiveMembersTitle.TabIndex = 0;
            this.lblActiveMembersTitle.Text = "Active Members";

            this.lblActiveMembersValue.Font = new System.Drawing.Font("Segoe UI", 28F, System.Drawing.FontStyle.Bold);
            this.lblActiveMembersValue.ForeColor = System.Drawing.Color.FromArgb(220, 50, 50);
            this.lblActiveMembersValue.Location = new System.Drawing.Point(15, 45);
            this.lblActiveMembersValue.Name = "lblActiveMembersValue";
            this.lblActiveMembersValue.Size = new System.Drawing.Size(190, 60);
            this.lblActiveMembersValue.TabIndex = 1;
            this.lblActiveMembersValue.Text = "0";
            this.lblActiveMembersValue.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;

            // ========== Card 2 - Total Trainers ==========
            this.cardTotalTrainers.BackColor = System.Drawing.Color.FromArgb(30, 30, 35);
            this.cardTotalTrainers.Controls.Add(this.lblTotalTrainersTitle);
            this.cardTotalTrainers.Controls.Add(this.lblTotalTrainersValue);
            this.cardTotalTrainers.Location = new System.Drawing.Point(240, 50);
            this.cardTotalTrainers.Name = "cardTotalTrainers";
            this.cardTotalTrainers.Padding = new System.Windows.Forms.Padding(15);
            this.cardTotalTrainers.Size = new System.Drawing.Size(220, 120);
            this.cardTotalTrainers.TabIndex = 2;

            this.lblTotalTrainersTitle.AutoSize = true;
            this.lblTotalTrainersTitle.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblTotalTrainersTitle.ForeColor = System.Drawing.Color.FromArgb(180, 180, 180);
            this.lblTotalTrainersTitle.Location = new System.Drawing.Point(15, 15);
            this.lblTotalTrainersTitle.Name = "lblTotalTrainersTitle";
            this.lblTotalTrainersTitle.Size = new System.Drawing.Size(93, 19);
            this.lblTotalTrainersTitle.TabIndex = 0;
            this.lblTotalTrainersTitle.Text = "Total Trainers";

            this.lblTotalTrainersValue.Font = new System.Drawing.Font("Segoe UI", 28F, System.Drawing.FontStyle.Bold);
            this.lblTotalTrainersValue.ForeColor = System.Drawing.Color.FromArgb(220, 50, 50);
            this.lblTotalTrainersValue.Location = new System.Drawing.Point(15, 45);
            this.lblTotalTrainersValue.Name = "lblTotalTrainersValue";
            this.lblTotalTrainersValue.Size = new System.Drawing.Size(190, 60);
            this.lblTotalTrainersValue.TabIndex = 1;
            this.lblTotalTrainersValue.Text = "0";
            this.lblTotalTrainersValue.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;

            // ========== Card 3 - Monthly Revenue ==========
            this.cardMonthlyRevenue.BackColor = System.Drawing.Color.FromArgb(30, 30, 35);
            this.cardMonthlyRevenue.Controls.Add(this.lblMonthlyRevenueTitle);
            this.cardMonthlyRevenue.Controls.Add(this.lblMonthlyRevenueValue);
            this.cardMonthlyRevenue.Location = new System.Drawing.Point(480, 50);
            this.cardMonthlyRevenue.Name = "cardMonthlyRevenue";
            this.cardMonthlyRevenue.Padding = new System.Windows.Forms.Padding(15);
            this.cardMonthlyRevenue.Size = new System.Drawing.Size(220, 120);
            this.cardMonthlyRevenue.TabIndex = 3;

            this.lblMonthlyRevenueTitle.AutoSize = true;
            this.lblMonthlyRevenueTitle.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblMonthlyRevenueTitle.ForeColor = System.Drawing.Color.FromArgb(180, 180, 180);
            this.lblMonthlyRevenueTitle.Location = new System.Drawing.Point(15, 15);
            this.lblMonthlyRevenueTitle.Name = "lblMonthlyRevenueTitle";
            this.lblMonthlyRevenueTitle.Size = new System.Drawing.Size(108, 19);
            this.lblMonthlyRevenueTitle.TabIndex = 0;
            this.lblMonthlyRevenueTitle.Text = "Monthly Revenue";

            this.lblMonthlyRevenueValue.Font = new System.Drawing.Font("Segoe UI", 22F, System.Drawing.FontStyle.Bold);
            this.lblMonthlyRevenueValue.ForeColor = System.Drawing.Color.FromArgb(220, 50, 50);
            this.lblMonthlyRevenueValue.Location = new System.Drawing.Point(15, 45);
            this.lblMonthlyRevenueValue.Name = "lblMonthlyRevenueValue";
            this.lblMonthlyRevenueValue.Size = new System.Drawing.Size(190, 60);
            this.lblMonthlyRevenueValue.TabIndex = 1;
            this.lblMonthlyRevenueValue.Text = "Rs. 0";
            this.lblMonthlyRevenueValue.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;

            // ========== Card 4 - Expiring Soon ==========
            this.cardExpiringSoon.BackColor = System.Drawing.Color.FromArgb(30, 30, 35);
            this.cardExpiringSoon.Controls.Add(this.lblExpiringMembersTitle);
            this.cardExpiringSoon.Controls.Add(this.lblExpiringMembersValue);
            this.cardExpiringSoon.Location = new System.Drawing.Point(720, 50);
            this.cardExpiringSoon.Name = "cardExpiringSoon";
            this.cardExpiringSoon.Padding = new System.Windows.Forms.Padding(15);
            this.cardExpiringSoon.Size = new System.Drawing.Size(220, 120);
            this.cardExpiringSoon.TabIndex = 4;

            this.lblExpiringMembersTitle.AutoSize = true;
            this.lblExpiringMembersTitle.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblExpiringMembersTitle.ForeColor = System.Drawing.Color.FromArgb(180, 180, 180);
            this.lblExpiringMembersTitle.Location = new System.Drawing.Point(15, 15);
            this.lblExpiringMembersTitle.Name = "lblExpiringMembersTitle";
            this.lblExpiringMembersTitle.Size = new System.Drawing.Size(96, 19);
            this.lblExpiringMembersTitle.TabIndex = 0;
            this.lblExpiringMembersTitle.Text = "Expiring Soon";

            this.lblExpiringMembersValue.Font = new System.Drawing.Font("Segoe UI", 28F, System.Drawing.FontStyle.Bold);
            this.lblExpiringMembersValue.ForeColor = System.Drawing.Color.FromArgb(255, 100, 50);
            this.lblExpiringMembersValue.Location = new System.Drawing.Point(15, 45);
            this.lblExpiringMembersValue.Name = "lblExpiringMembersValue";
            this.lblExpiringMembersValue.Size = new System.Drawing.Size(190, 60);
            this.lblExpiringMembersValue.TabIndex = 1;
            this.lblExpiringMembersValue.Text = "0";
            this.lblExpiringMembersValue.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;

            // lblExpiryListTitle
            this.lblExpiryListTitle.AutoSize = true;
            this.lblExpiryListTitle.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.lblExpiryListTitle.ForeColor = System.Drawing.Color.White;
            this.lblExpiryListTitle.Location = new System.Drawing.Point(0, 190);
            this.lblExpiryListTitle.Name = "lblExpiryListTitle";
            this.lblExpiryListTitle.Size = new System.Drawing.Size(197, 25);
            this.lblExpiryListTitle.TabIndex = 5;
            this.lblExpiryListTitle.Text = "Members Expiring Soon";

            // flowExpiryCards
            this.flowExpiryCards.AutoScroll = true;
            this.flowExpiryCards.BackColor = System.Drawing.Color.FromArgb(20, 20, 20);
            this.flowExpiryCards.Location = new System.Drawing.Point(0, 230);
            this.flowExpiryCards.Name = "flowExpiryCards";
            this.flowExpiryCards.Padding = new System.Windows.Forms.Padding(5);
            this.flowExpiryCards.Size = new System.Drawing.Size(940, 380);
            this.flowExpiryCards.TabIndex = 6;

            // DashboardForm
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1200, 720);
            this.Controls.Add(this.panelMain);
            this.Controls.Add(this.panelSidebar);
            this.Controls.Add(this.panelHeader);
            this.Name = "DashboardForm";
            this.Text = "Smart Gym Management System";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;

            this.panelHeader.ResumeLayout(false);
            this.panelHeader.PerformLayout();
            this.panelSidebar.ResumeLayout(false);
            this.panelMain.ResumeLayout(false);
            this.panelOverview.ResumeLayout(false);
            this.panelOverview.PerformLayout();
            this.cardActiveMembers.ResumeLayout(false);
            this.cardActiveMembers.PerformLayout();
            this.cardTotalTrainers.ResumeLayout(false);
            this.cardTotalTrainers.PerformLayout();
            this.cardMonthlyRevenue.ResumeLayout(false);
            this.cardMonthlyRevenue.PerformLayout();
            this.cardExpiringSoon.ResumeLayout(false);
            this.cardExpiringSoon.PerformLayout();
            this.ResumeLayout(false);
        }
    }
}