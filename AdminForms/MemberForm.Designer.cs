using System.Drawing;
using System.Windows.Forms;

namespace SmartGymManagementSystem.AdminForms
{
    partial class MemberForm
    {
        private System.ComponentModel.IContainer components = null;

        // Declare all controls
        private Panel panelHeader;
        private Label lblTitle;
        private Button btnClose;
        private GroupBox groupMemberDetails;
        private Label lblMemberID;
        private TextBox txtMemberID;
        private Label lblFullName;
        private TextBox txtFullName;
        private Label lblAge;
        private TextBox txtAge;
        private Label lblPhone;
        private TextBox txtPhone;
        private Label lblPlanType;
        private ComboBox cmbPlanType;
        private Label lblTrainer;
        private ComboBox cmbTrainer;
        private Label lblRegDate;
        private DateTimePicker dtpRegistrationDate;
        private Label lblExpiryDate;
        private DateTimePicker dtpExpiryDate;
        private Label lblHeight;
        private TextBox txtHeight;
        private Label lblWeight;
        private TextBox txtWeight;
        private Label lblBMI;
        private Label lblBMIStatus;
        private Button btnAdd;
        private Button btnSave;
        private Button btnUpdate;
        private Button btnDelete;
        private Button btnRefresh;
        private Button btnCloseForm;
        private Button btnViewFitnessCard;
        private GroupBox groupSearch;
        private TextBox txtSearch;
        private Button btnSearch;
        private GroupBox groupMembersList;
        private DataGridView dgvMembers;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.panelHeader = new Panel();
            this.lblTitle = new Label();
            this.btnClose = new Button();
            this.groupMemberDetails = new GroupBox();
            this.btnViewFitnessCard = new Button();
            this.lblBMIStatus = new Label();
            this.lblBMI = new Label();
            this.lblWeight = new Label();
            this.txtWeight = new TextBox();
            this.lblHeight = new Label();
            this.txtHeight = new TextBox();
            this.lblExpiryDate = new Label();
            this.dtpExpiryDate = new DateTimePicker();
            this.lblRegDate = new Label();
            this.dtpRegistrationDate = new DateTimePicker();
            this.lblTrainer = new Label();
            this.cmbTrainer = new ComboBox();
            this.lblPlanType = new Label();
            this.cmbPlanType = new ComboBox();
            this.lblPhone = new Label();
            this.txtPhone = new TextBox();
            this.lblAge = new Label();
            this.txtAge = new TextBox();
            this.lblFullName = new Label();
            this.txtFullName = new TextBox();
            this.lblMemberID = new Label();
            this.txtMemberID = new TextBox();
            this.btnAdd = new Button();
            this.btnSave = new Button();
            this.btnUpdate = new Button();
            this.btnDelete = new Button();
            this.btnRefresh = new Button();
            this.btnCloseForm = new Button();
            this.groupSearch = new GroupBox();
            this.btnSearch = new Button();
            this.txtSearch = new TextBox();
            this.groupMembersList = new GroupBox();
            this.dgvMembers = new DataGridView();

            this.panelHeader.SuspendLayout();
            this.groupMemberDetails.SuspendLayout();
            this.groupSearch.SuspendLayout();
            this.groupMembersList.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvMembers)).BeginInit();
            this.SuspendLayout();

            // ========== panelHeader ==========
            this.panelHeader.BackColor = System.Drawing.Color.FromArgb(25, 25, 25);
            this.panelHeader.Controls.Add(this.lblTitle);
            this.panelHeader.Controls.Add(this.btnClose);
            this.panelHeader.Dock = DockStyle.Top;
            this.panelHeader.Location = new Point(0, 0);
            this.panelHeader.Name = "panelHeader";
            this.panelHeader.Size = new Size(1300, 60);

            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            this.lblTitle.ForeColor = Color.White;
            this.lblTitle.Location = new Point(20, 15);
            this.lblTitle.Text = "Member Management";

            this.btnClose.BackColor = Color.FromArgb(220, 50, 50);
            this.btnClose.FlatStyle = FlatStyle.Flat;
            this.btnClose.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            this.btnClose.ForeColor = Color.White;
            this.btnClose.Location = new Point(1220, 12);
            this.btnClose.Size = new Size(60, 35);
            this.btnClose.Text = "X";
            this.btnClose.UseVisualStyleBackColor = false;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);

            // ========== groupMemberDetails ==========
            this.groupMemberDetails.BackColor = Color.FromArgb(30, 30, 35);
            this.groupMemberDetails.Controls.Add(this.btnViewFitnessCard);
            this.groupMemberDetails.Controls.Add(this.lblBMIStatus);
            this.groupMemberDetails.Controls.Add(this.lblBMI);
            this.groupMemberDetails.Controls.Add(this.lblWeight);
            this.groupMemberDetails.Controls.Add(this.txtWeight);
            this.groupMemberDetails.Controls.Add(this.lblHeight);
            this.groupMemberDetails.Controls.Add(this.txtHeight);
            this.groupMemberDetails.Controls.Add(this.lblExpiryDate);
            this.groupMemberDetails.Controls.Add(this.dtpExpiryDate);
            this.groupMemberDetails.Controls.Add(this.lblRegDate);
            this.groupMemberDetails.Controls.Add(this.dtpRegistrationDate);
            this.groupMemberDetails.Controls.Add(this.lblTrainer);
            this.groupMemberDetails.Controls.Add(this.cmbTrainer);
            this.groupMemberDetails.Controls.Add(this.lblPlanType);
            this.groupMemberDetails.Controls.Add(this.cmbPlanType);
            this.groupMemberDetails.Controls.Add(this.lblPhone);
            this.groupMemberDetails.Controls.Add(this.txtPhone);
            this.groupMemberDetails.Controls.Add(this.lblAge);
            this.groupMemberDetails.Controls.Add(this.txtAge);
            this.groupMemberDetails.Controls.Add(this.lblFullName);
            this.groupMemberDetails.Controls.Add(this.txtFullName);
            this.groupMemberDetails.Controls.Add(this.lblMemberID);
            this.groupMemberDetails.Controls.Add(this.txtMemberID);
            this.groupMemberDetails.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            this.groupMemberDetails.ForeColor = Color.White;
            this.groupMemberDetails.Location = new Point(20, 80);
            this.groupMemberDetails.Name = "groupMemberDetails";
            this.groupMemberDetails.Size = new Size(500, 450);
            this.groupMemberDetails.TabStop = false;
            this.groupMemberDetails.Text = "Member Details";

            int yPos = 35;
            int labelWidth = 100;
            int textWidth = 250;
            int xLabel = 20;
            int xText = 130;

            // Member ID
            this.lblMemberID.Location = new Point(xLabel, yPos);
            this.lblMemberID.Size = new Size(labelWidth, 25);
            this.lblMemberID.Text = "Member ID:";
            this.txtMemberID.Location = new Point(xText, yPos);
            this.txtMemberID.Size = new Size(textWidth, 25);
            this.txtMemberID.ReadOnly = true;
            this.txtMemberID.BackColor = Color.FromArgb(60, 60, 60);
            this.txtMemberID.ForeColor = Color.White;

            // Full Name
            yPos += 40;
            this.lblFullName.Location = new Point(xLabel, yPos);
            this.lblFullName.Size = new Size(labelWidth, 25);
            this.lblFullName.Text = "Full Name:*";
            this.txtFullName.Location = new Point(xText, yPos);
            this.txtFullName.Size = new Size(textWidth, 25);
            this.txtFullName.BackColor = Color.White;
            this.txtFullName.ForeColor = Color.Black;

            // Age
            yPos += 40;
            this.lblAge.Location = new Point(xLabel, yPos);
            this.lblAge.Size = new Size(labelWidth, 25);
            this.lblAge.Text = "Age:*";
            this.txtAge.Location = new Point(xText, yPos);
            this.txtAge.Size = new Size(textWidth, 25);
            this.txtAge.BackColor = Color.White;
            this.txtAge.ForeColor = Color.Black;

            // Phone
            yPos += 40;
            this.lblPhone.Location = new Point(xLabel, yPos);
            this.lblPhone.Size = new Size(labelWidth, 25);
            this.lblPhone.Text = "Phone:*";
            this.txtPhone.Location = new Point(xText, yPos);
            this.txtPhone.Size = new Size(textWidth, 25);
            this.txtPhone.BackColor = Color.White;
            this.txtPhone.ForeColor = Color.Black;

            // Plan Type
            yPos += 40;
            this.lblPlanType.Location = new Point(xLabel, yPos);
            this.lblPlanType.Size = new Size(labelWidth, 25);
            this.lblPlanType.Text = "Plan Type:*";
            this.cmbPlanType.Location = new Point(xText, yPos);
            this.cmbPlanType.Size = new Size(textWidth, 25);
            this.cmbPlanType.DropDownStyle = ComboBoxStyle.DropDownList;
            this.cmbPlanType.Items.AddRange(new object[] { "Basic", "Standard", "Premium" });
            this.cmbPlanType.BackColor = Color.White;

            // Trainer
            yPos += 40;
            this.lblTrainer.Location = new Point(xLabel, yPos);
            this.lblTrainer.Size = new Size(labelWidth, 25);
            this.lblTrainer.Text = "Trainer:";
            this.cmbTrainer.Location = new Point(xText, yPos);
            this.cmbTrainer.Size = new Size(textWidth, 25);
            this.cmbTrainer.DropDownStyle = ComboBoxStyle.DropDownList;
            this.cmbTrainer.BackColor = Color.White;

            // Registration Date
            yPos += 40;
            this.lblRegDate.Location = new Point(xLabel, yPos);
            this.lblRegDate.Size = new Size(labelWidth, 25);
            this.lblRegDate.Text = "Reg Date:";
            this.dtpRegistrationDate.Location = new Point(xText, yPos);
            this.dtpRegistrationDate.Size = new Size(textWidth, 25);
            this.dtpRegistrationDate.Format = DateTimePickerFormat.Short;

            // Expiry Date
            yPos += 40;
            this.lblExpiryDate.Location = new Point(xLabel, yPos);
            this.lblExpiryDate.Size = new Size(labelWidth, 25);
            this.lblExpiryDate.Text = "Expiry Date:";
            this.dtpExpiryDate.Location = new Point(xText, yPos);
            this.dtpExpiryDate.Size = new Size(textWidth, 25);
            this.dtpExpiryDate.Format = DateTimePickerFormat.Short;

            // Height
            yPos += 40;
            this.lblHeight.Location = new Point(xLabel, yPos);
            this.lblHeight.Size = new Size(labelWidth, 25);
            this.lblHeight.Text = "Height (cm):*";
            this.txtHeight.Location = new Point(xText, yPos);
            this.txtHeight.Size = new Size(textWidth, 25);
            this.txtHeight.BackColor = Color.White;
            this.txtHeight.TextChanged += new System.EventHandler(this.txtHeight_TextChanged);

            // Weight
            yPos += 40;
            this.lblWeight.Location = new Point(xLabel, yPos);
            this.lblWeight.Size = new Size(labelWidth, 25);
            this.lblWeight.Text = "Weight (kg):*";
            this.txtWeight.Location = new Point(xText, yPos);
            this.txtWeight.Size = new Size(textWidth, 25);
            this.txtWeight.BackColor = Color.White;
            this.txtWeight.TextChanged += new System.EventHandler(this.txtWeight_TextChanged);

            // BMI Labels
            yPos += 40;
            this.lblBMI.AutoSize = true;
            this.lblBMI.Location = new Point(xLabel, yPos);
            this.lblBMI.Text = "BMI: --";
            this.lblBMIStatus.AutoSize = true;
            this.lblBMIStatus.Location = new Point(xText, yPos);
            this.lblBMIStatus.Text = "Status: --";

            // View Fitness Card Button
            yPos += 50;
            this.btnViewFitnessCard.BackColor = Color.FromArgb(220, 50, 50);
            this.btnViewFitnessCard.FlatStyle = FlatStyle.Flat;
            this.btnViewFitnessCard.ForeColor = Color.White;
            this.btnViewFitnessCard.Location = new Point(xText, yPos);
            this.btnViewFitnessCard.Size = new Size(150, 35);
            this.btnViewFitnessCard.Text = "View Fitness Card";
            this.btnViewFitnessCard.UseVisualStyleBackColor = false;
            this.btnViewFitnessCard.Click += new System.EventHandler(this.btnViewFitnessCard_Click);

            // ========== Action Buttons ==========
            int btnY = 550;
            int btnWidth = 95;
            int startX = 30;

            this.btnAdd.BackColor = Color.FromArgb(60, 60, 60);
            this.btnAdd.FlatStyle = FlatStyle.Flat;
            this.btnAdd.ForeColor = Color.White;
            this.btnAdd.Location = new Point(startX, btnY);
            this.btnAdd.Size = new Size(btnWidth, 40);
            this.btnAdd.Text = "Add New";
            this.btnAdd.UseVisualStyleBackColor = false;
            this.btnAdd.Click += new System.EventHandler(this.btnAdd_Click);

            this.btnSave.BackColor = Color.FromArgb(50, 150, 50);
            this.btnSave.FlatStyle = FlatStyle.Flat;
            this.btnSave.ForeColor = Color.White;
            this.btnSave.Location = new Point(startX + btnWidth + 10, btnY);
            this.btnSave.Size = new Size(btnWidth, 40);
            this.btnSave.Text = "Save";
            this.btnSave.UseVisualStyleBackColor = false;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);

            this.btnUpdate.BackColor = Color.FromArgb(220, 150, 50);
            this.btnUpdate.FlatStyle = FlatStyle.Flat;
            this.btnUpdate.ForeColor = Color.White;
            this.btnUpdate.Location = new Point(startX + (btnWidth + 10) * 2, btnY);
            this.btnUpdate.Size = new Size(btnWidth, 40);
            this.btnUpdate.Text = "Update";
            this.btnUpdate.UseVisualStyleBackColor = false;
            this.btnUpdate.Click += new System.EventHandler(this.btnUpdate_Click);

            this.btnDelete.BackColor = Color.FromArgb(220, 50, 50);
            this.btnDelete.FlatStyle = FlatStyle.Flat;
            this.btnDelete.ForeColor = Color.White;
            this.btnDelete.Location = new Point(startX + (btnWidth + 10) * 3, btnY);
            this.btnDelete.Size = new Size(btnWidth, 40);
            this.btnDelete.Text = "Delete";
            this.btnDelete.UseVisualStyleBackColor = false;
            this.btnDelete.Click += new System.EventHandler(this.btnDelete_Click);

            this.btnRefresh.BackColor = Color.FromArgb(64, 64, 64);
            this.btnRefresh.FlatStyle = FlatStyle.Flat;
            this.btnRefresh.ForeColor = Color.White;
            this.btnRefresh.Location = new Point(startX + (btnWidth + 10) * 4, btnY);
            this.btnRefresh.Size = new Size(btnWidth, 40);
            this.btnRefresh.Text = "Refresh";
            this.btnRefresh.UseVisualStyleBackColor = false;
            this.btnRefresh.Click += new System.EventHandler(this.btnRefresh_Click);

            this.btnCloseForm.BackColor = Color.FromArgb(220, 50, 50);
            this.btnCloseForm.FlatStyle = FlatStyle.Flat;
            this.btnCloseForm.ForeColor = Color.White;
            this.btnCloseForm.Location = new Point(startX + (btnWidth + 10) * 5, btnY);
            this.btnCloseForm.Size = new Size(btnWidth, 40);
            this.btnCloseForm.Text = "Close";
            this.btnCloseForm.UseVisualStyleBackColor = false;
            this.btnCloseForm.Click += new System.EventHandler(this.btnClose_Click);

            // ========== groupSearch ==========
            this.groupSearch.BackColor = Color.FromArgb(30, 30, 30);
            this.groupSearch.Controls.Add(this.btnSearch);
            this.groupSearch.Controls.Add(this.txtSearch);
            this.groupSearch.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            this.groupSearch.ForeColor = Color.White;
            this.groupSearch.Location = new Point(540, 80);
            this.groupSearch.Name = "groupSearch";
            this.groupSearch.Size = new Size(720, 60);
            this.groupSearch.TabStop = false;
            this.groupSearch.Text = "Search Member";

            this.txtSearch.Location = new Point(20, 25);
            this.txtSearch.Size = new Size(550, 25);
            this.txtSearch.BackColor = Color.White;

            this.btnSearch.BackColor = Color.FromArgb(220, 50, 50);
            this.btnSearch.FlatStyle = FlatStyle.Flat;
            this.btnSearch.ForeColor = Color.White;
            this.btnSearch.Location = new Point(580, 22);
            this.btnSearch.Size = new Size(120, 30);
            this.btnSearch.Text = "Search";
            this.btnSearch.UseVisualStyleBackColor = false;
            this.btnSearch.Click += new System.EventHandler(this.btnSearch_Click);

            // ========== groupMembersList ==========
            this.groupMembersList.BackColor = Color.FromArgb(30, 30, 30);
            this.groupMembersList.Controls.Add(this.dgvMembers);
            this.groupMembersList.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            this.groupMembersList.ForeColor = Color.White;
            this.groupMembersList.Location = new Point(540, 150);
            this.groupMembersList.Name = "groupMembersList";
            this.groupMembersList.Size = new Size(720, 470);
            this.groupMembersList.TabStop = false;
            this.groupMembersList.Text = "Members List";

            // dgvMembers
            this.dgvMembers.BackgroundColor = Color.FromArgb(40, 40, 40);
            this.dgvMembers.BorderStyle = BorderStyle.None;
            this.dgvMembers.GridColor = Color.FromArgb(60, 60, 60);
            this.dgvMembers.Location = new Point(10, 25);
            this.dgvMembers.Name = "dgvMembers";
            this.dgvMembers.Size = new Size(700, 430);
            this.dgvMembers.RowHeadersVisible = false;
            this.dgvMembers.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            this.dgvMembers.TabIndex = 0;
            this.dgvMembers.SelectionChanged += new System.EventHandler(this.dgvMembers_SelectionChanged);

            // ========== MemberForm ==========
            this.AutoScaleDimensions = new SizeF(6F, 13F);
            this.AutoScaleMode = AutoScaleMode.Font;
            this.BackColor = Color.FromArgb(18, 18, 18);
            this.ClientSize = new Size(1300, 650);
            this.Controls.Add(this.groupMembersList);
            this.Controls.Add(this.groupSearch);
            this.Controls.Add(this.btnCloseForm);
            this.Controls.Add(this.btnRefresh);
            this.Controls.Add(this.btnDelete);
            this.Controls.Add(this.btnUpdate);
            this.Controls.Add(this.btnSave);
            this.Controls.Add(this.btnAdd);
            this.Controls.Add(this.groupMemberDetails);
            this.Controls.Add(this.panelHeader);
            this.Name = "MemberForm";
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "Member Management";

            this.panelHeader.ResumeLayout(false);
            this.panelHeader.PerformLayout();
            this.groupMemberDetails.ResumeLayout(false);
            this.groupMemberDetails.PerformLayout();
            this.groupSearch.ResumeLayout(false);
            this.groupSearch.PerformLayout();
            this.groupMembersList.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvMembers)).EndInit();
            this.ResumeLayout(false);
        }
    }
}