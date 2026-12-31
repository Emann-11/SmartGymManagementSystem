using System.Drawing;
using System.Windows.Forms;

namespace SmartGymManagementSystem.AdminForms
{
    partial class TrainerForm
    {
        private System.ComponentModel.IContainer components = null;

        // Header Controls
        private Panel panelHeader;
        private Label lblTitle;
        private Button btnClose;

        // Main Panel
        private Panel panelMain;

        // Left Panel - Trainer Details
        private Panel panelLeft;
        private GroupBox groupTrainerDetails;
        private Label lblTrainerID;
        private TextBox txtTrainerID;
        private Label lblFullName;
        private TextBox txtFullName;
        private Label lblSpecialization;
        private TextBox txtSpecialization;
        private Label lblPhone;
        private TextBox txtPhone;
        private Label lblEmail;
        private TextBox txtEmail;
        private Label lblExperience;
        private TextBox txtExperience;
        private Label lblJoiningDate;
        private DateTimePicker dtpJoiningDate;

        // Buttons
        private Button btnAdd;
        private Button btnSave;
        private Button btnUpdate;
        private Button btnDelete;
        private Button btnRefresh;
        private Button btnCloseForm;

        // Right Panel - Trainers List & Assigned Members
        private Panel panelRight;
        private GroupBox groupTrainersList;
        private DataGridView dgvTrainers;
        private GroupBox groupAssignedMembers;
        private DataGridView dgvAssignedMembers;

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
            this.panelMain = new Panel();
            this.panelLeft = new Panel();
            this.groupTrainerDetails = new GroupBox();
            this.lblJoiningDate = new Label();
            this.dtpJoiningDate = new DateTimePicker();
            this.lblExperience = new Label();
            this.txtExperience = new TextBox();
            this.lblEmail = new Label();
            this.txtEmail = new TextBox();
            this.lblPhone = new Label();
            this.txtPhone = new TextBox();
            this.lblSpecialization = new Label();
            this.txtSpecialization = new TextBox();
            this.lblFullName = new Label();
            this.txtFullName = new TextBox();
            this.lblTrainerID = new Label();
            this.txtTrainerID = new TextBox();
            this.btnAdd = new Button();
            this.btnSave = new Button();
            this.btnUpdate = new Button();
            this.btnDelete = new Button();
            this.btnRefresh = new Button();
            this.btnCloseForm = new Button();
            this.panelRight = new Panel();
            this.groupTrainersList = new GroupBox();
            this.dgvTrainers = new DataGridView();
            this.groupAssignedMembers = new GroupBox();
            this.dgvAssignedMembers = new DataGridView();

            this.panelHeader.SuspendLayout();
            this.panelMain.SuspendLayout();
            this.panelLeft.SuspendLayout();
            this.groupTrainerDetails.SuspendLayout();
            this.panelRight.SuspendLayout();
            this.groupTrainersList.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvTrainers)).BeginInit();
            this.groupAssignedMembers.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvAssignedMembers)).BeginInit();
            this.SuspendLayout();

            // ========== FORM ==========
            this.ClientSize = new Size(1300, 700);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.FromArgb(18, 18, 18);
            this.Text = "Trainer Management";

            // ========== panelHeader ==========
            this.panelHeader.BackColor = Color.FromArgb(25, 25, 25);
            this.panelHeader.Controls.Add(this.lblTitle);
            this.panelHeader.Controls.Add(this.btnClose);
            this.panelHeader.Dock = DockStyle.Top;
            this.panelHeader.Height = 60;

            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            this.lblTitle.ForeColor = Color.White;
            this.lblTitle.Location = new Point(20, 15);
            this.lblTitle.Text = "Trainer Management";

            this.btnClose.BackColor = Color.FromArgb(220, 50, 50);
            this.btnClose.FlatStyle = FlatStyle.Flat;
            this.btnClose.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            this.btnClose.ForeColor = Color.White;
            this.btnClose.Location = new Point(1220, 12);
            this.btnClose.Size = new Size(60, 35);
            this.btnClose.Text = "X";
            this.btnClose.UseVisualStyleBackColor = false;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);

            // ========== panelMain ==========
            this.panelMain.BackColor = Color.FromArgb(18, 18, 18);
            this.panelMain.Controls.Add(this.panelLeft);
            this.panelMain.Controls.Add(this.panelRight);
            this.panelMain.Dock = DockStyle.Fill;
            this.panelMain.Padding = new Padding(20);

            // ========== panelLeft ==========
            this.panelLeft.BackColor = Color.FromArgb(18, 18, 18);
            this.panelLeft.Controls.Add(this.groupTrainerDetails);
            this.panelLeft.Controls.Add(this.btnAdd);
            this.panelLeft.Controls.Add(this.btnSave);
            this.panelLeft.Controls.Add(this.btnUpdate);
            this.panelLeft.Controls.Add(this.btnDelete);
            this.panelLeft.Controls.Add(this.btnRefresh);
            this.panelLeft.Controls.Add(this.btnCloseForm);
            this.panelLeft.Location = new Point(20, 20);
            this.panelLeft.Size = new Size(450, 620);

            // ========== groupTrainerDetails ==========
            this.groupTrainerDetails.BackColor = Color.FromArgb(30, 30, 35);
            this.groupTrainerDetails.Controls.Add(this.lblJoiningDate);
            this.groupTrainerDetails.Controls.Add(this.dtpJoiningDate);
            this.groupTrainerDetails.Controls.Add(this.lblExperience);
            this.groupTrainerDetails.Controls.Add(this.txtExperience);
            this.groupTrainerDetails.Controls.Add(this.lblEmail);
            this.groupTrainerDetails.Controls.Add(this.txtEmail);
            this.groupTrainerDetails.Controls.Add(this.lblPhone);
            this.groupTrainerDetails.Controls.Add(this.txtPhone);
            this.groupTrainerDetails.Controls.Add(this.lblSpecialization);
            this.groupTrainerDetails.Controls.Add(this.txtSpecialization);
            this.groupTrainerDetails.Controls.Add(this.lblFullName);
            this.groupTrainerDetails.Controls.Add(this.txtFullName);
            this.groupTrainerDetails.Controls.Add(this.lblTrainerID);
            this.groupTrainerDetails.Controls.Add(this.txtTrainerID);
            this.groupTrainerDetails.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            this.groupTrainerDetails.ForeColor = Color.White;
            this.groupTrainerDetails.Location = new Point(0, 0);
            this.groupTrainerDetails.Size = new Size(450, 450);
            this.groupTrainerDetails.Text = " Trainer Details ";

            int yPos = 35;
            int labelWidth = 120;
            int textWidth = 280;
            int xLabel = 20;
            int xText = 150;

            // Trainer ID
            this.lblTrainerID.Location = new Point(xLabel, yPos);
            this.lblTrainerID.Size = new Size(labelWidth, 25);
            this.lblTrainerID.Text = "Trainer ID:";
            this.txtTrainerID.Location = new Point(xText, yPos);
            this.txtTrainerID.Size = new Size(textWidth, 25);
            this.txtTrainerID.ReadOnly = true;
            this.txtTrainerID.BackColor = Color.FromArgb(60, 60, 60);
            this.txtTrainerID.ForeColor = Color.White;

            // Full Name
            yPos += 45;
            this.lblFullName.Location = new Point(xLabel, yPos);
            this.lblFullName.Size = new Size(labelWidth, 25);
            this.lblFullName.Text = "Full Name:*";
            this.txtFullName.Location = new Point(xText, yPos);
            this.txtFullName.Size = new Size(textWidth, 25);
            this.txtFullName.BackColor = Color.White;
            this.txtFullName.ForeColor = Color.Black;

            // Specialization
            yPos += 45;
            this.lblSpecialization.Location = new Point(xLabel, yPos);
            this.lblSpecialization.Size = new Size(labelWidth, 25);
            this.lblSpecialization.Text = "Specialization:";
            this.txtSpecialization.Location = new Point(xText, yPos);
            this.txtSpecialization.Size = new Size(textWidth, 25);
            this.txtSpecialization.BackColor = Color.White;
            this.txtSpecialization.ForeColor = Color.Black;

            // Phone
            yPos += 45;
            this.lblPhone.Location = new Point(xLabel, yPos);
            this.lblPhone.Size = new Size(labelWidth, 25);
            this.lblPhone.Text = "Phone:*";
            this.txtPhone.Location = new Point(xText, yPos);
            this.txtPhone.Size = new Size(textWidth, 25);
            this.txtPhone.BackColor = Color.White;
            this.txtPhone.ForeColor = Color.Black;

            // Email
            yPos += 45;
            this.lblEmail.Location = new Point(xLabel, yPos);
            this.lblEmail.Size = new Size(labelWidth, 25);
            this.lblEmail.Text = "Email:";
            this.txtEmail.Location = new Point(xText, yPos);
            this.txtEmail.Size = new Size(textWidth, 25);
            this.txtEmail.BackColor = Color.White;
            this.txtEmail.ForeColor = Color.Black;

            // Experience
            yPos += 45;
            this.lblExperience.Location = new Point(xLabel, yPos);
            this.lblExperience.Size = new Size(labelWidth, 25);
            this.lblExperience.Text = "Experience (yrs):";
            this.txtExperience.Location = new Point(xText, yPos);
            this.txtExperience.Size = new Size(textWidth, 25);
            this.txtExperience.BackColor = Color.White;
            this.txtExperience.ForeColor = Color.Black;

            // Joining Date
            yPos += 45;
            this.lblJoiningDate.Location = new Point(xLabel, yPos);
            this.lblJoiningDate.Size = new Size(labelWidth, 25);
            this.lblJoiningDate.Text = "Joining Date:";
            this.dtpJoiningDate.Location = new Point(xText, yPos);
            this.dtpJoiningDate.Size = new Size(textWidth, 25);
            this.dtpJoiningDate.Format = DateTimePickerFormat.Short;

            // ========== BUTTONS ==========
            int btnY = 470;
            int btnWidth = 85;
            int startX = 10;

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
            this.btnSave.Location = new Point(startX + btnWidth + 5, btnY);
            this.btnSave.Size = new Size(btnWidth, 40);
            this.btnSave.Text = "Save";
            this.btnSave.UseVisualStyleBackColor = false;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);

            this.btnUpdate.BackColor = Color.FromArgb(220, 150, 50);
            this.btnUpdate.FlatStyle = FlatStyle.Flat;
            this.btnUpdate.ForeColor = Color.White;
            this.btnUpdate.Location = new Point(startX + (btnWidth + 5) * 2, btnY);
            this.btnUpdate.Size = new Size(btnWidth, 40);
            this.btnUpdate.Text = "Update";
            this.btnUpdate.UseVisualStyleBackColor = false;
            this.btnUpdate.Click += new System.EventHandler(this.btnUpdate_Click);

            this.btnDelete.BackColor = Color.FromArgb(220, 50, 50);
            this.btnDelete.FlatStyle = FlatStyle.Flat;
            this.btnDelete.ForeColor = Color.White;
            this.btnDelete.Location = new Point(startX + (btnWidth + 5) * 3, btnY);
            this.btnDelete.Size = new Size(btnWidth, 40);
            this.btnDelete.Text = "Delete";
            this.btnDelete.UseVisualStyleBackColor = false;
            this.btnDelete.Click += new System.EventHandler(this.btnDelete_Click);

            this.btnRefresh.BackColor = Color.FromArgb(64, 64, 64);
            this.btnRefresh.FlatStyle = FlatStyle.Flat;
            this.btnRefresh.ForeColor = Color.White;
            this.btnRefresh.Location = new Point(startX + (btnWidth + 5) * 4, btnY);
            this.btnRefresh.Size = new Size(btnWidth, 40);
            this.btnRefresh.Text = "Refresh";
            this.btnRefresh.UseVisualStyleBackColor = false;
            this.btnRefresh.Click += new System.EventHandler(this.btnRefresh_Click);

            this.btnCloseForm.BackColor = Color.FromArgb(220, 50, 50);
            this.btnCloseForm.FlatStyle = FlatStyle.Flat;
            this.btnCloseForm.ForeColor = Color.White;
            this.btnCloseForm.Location = new Point(startX + (btnWidth + 5) * 5, btnY);
            this.btnCloseForm.Size = new Size(btnWidth, 40);
            this.btnCloseForm.Text = "Close";
            this.btnCloseForm.UseVisualStyleBackColor = false;
            this.btnCloseForm.Click += new System.EventHandler(this.btnClose_Click);

            // ========== panelRight ==========
            this.panelRight.BackColor = Color.FromArgb(18, 18, 18);
            this.panelRight.Controls.Add(this.groupTrainersList);
            this.panelRight.Controls.Add(this.groupAssignedMembers);
            this.panelRight.Location = new Point(490, 20);
            this.panelRight.Size = new Size(770, 620);

            // ========== groupTrainersList ==========
            this.groupTrainersList.BackColor = Color.FromArgb(30, 30, 35);
            this.groupTrainersList.Controls.Add(this.dgvTrainers);
            this.groupTrainersList.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            this.groupTrainersList.ForeColor = Color.White;
            this.groupTrainersList.Location = new Point(0, 0);
            this.groupTrainersList.Size = new Size(770, 350);
            this.groupTrainersList.Text = " Trainers List ";

            this.dgvTrainers.BackgroundColor = Color.FromArgb(40, 40, 40);
            this.dgvTrainers.BorderStyle = BorderStyle.None;
            this.dgvTrainers.GridColor = Color.FromArgb(60, 60, 60);
            this.dgvTrainers.Location = new Point(10, 30);
            this.dgvTrainers.Name = "dgvTrainers";
            this.dgvTrainers.Size = new Size(750, 300);
            this.dgvTrainers.RowHeadersVisible = false;
            this.dgvTrainers.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            this.dgvTrainers.TabIndex = 0;
            this.dgvTrainers.SelectionChanged += new System.EventHandler(this.dgvTrainers_SelectionChanged);

            // ========== groupAssignedMembers ==========
            this.groupAssignedMembers.BackColor = Color.FromArgb(30, 30, 35);
            this.groupAssignedMembers.Controls.Add(this.dgvAssignedMembers);
            this.groupAssignedMembers.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            this.groupAssignedMembers.ForeColor = Color.White;
            this.groupAssignedMembers.Location = new Point(0, 360);
            this.groupAssignedMembers.Size = new Size(770, 260);
            this.groupAssignedMembers.Text = " Assigned Members ";

            this.dgvAssignedMembers.BackgroundColor = Color.FromArgb(40, 40, 40);
            this.dgvAssignedMembers.BorderStyle = BorderStyle.None;
            this.dgvAssignedMembers.GridColor = Color.FromArgb(60, 60, 60);
            this.dgvAssignedMembers.Location = new Point(10, 30);
            this.dgvAssignedMembers.Name = "dgvAssignedMembers";
            this.dgvAssignedMembers.Size = new Size(750, 210);
            this.dgvAssignedMembers.RowHeadersVisible = false;
            this.dgvAssignedMembers.ReadOnly = true;

            // Add controls to form
            this.Controls.Add(this.panelMain);
            this.Controls.Add(this.panelHeader);

            // Cleanup
            this.panelHeader.ResumeLayout(false);
            this.panelHeader.PerformLayout();
            this.panelMain.ResumeLayout(false);
            this.panelLeft.ResumeLayout(false);
            this.groupTrainerDetails.ResumeLayout(false);
            this.groupTrainerDetails.PerformLayout();
            this.panelRight.ResumeLayout(false);
            this.groupTrainersList.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvTrainers)).EndInit();
            this.groupAssignedMembers.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvAssignedMembers)).EndInit();
            this.ResumeLayout(false);
        }
    }
}