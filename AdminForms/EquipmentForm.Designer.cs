using System.Drawing;
using System.Windows.Forms;

namespace SmartGymManagementSystem.AdminForms
{
    partial class EquipmentForm
    {
        private System.ComponentModel.IContainer components = null;

        // Header Controls
        private Panel panelHeader;
        private Label lblTitle;
        private Button btnClose;

        // Main Panel
        private Panel panelMain;

        // Left Panel - Equipment Details
        private Panel panelLeft;
        private GroupBox groupEquipmentDetails;
        private Label lblEquipmentID;
        private TextBox txtEquipmentID;
        private Label lblMachineName;
        private TextBox txtMachineName;
        private Label lblCategory;
        private TextBox txtCategory;
        private Label lblPurchaseDate;
        private DateTimePicker dtpPurchaseDate;
        private Label lblLastServiceDate;
        private DateTimePicker dtpLastServiceDate;
        private Label lblNextServiceDate;
        private DateTimePicker dtpNextServiceDate;
        private Label lblStatus;
        private ComboBox cmbStatus;

        // Buttons
        private Button btnAdd;
        private Button btnSave;
        private Button btnUpdate;
        private Button btnDelete;
        private Button btnRefresh;
        private Button btnCloseForm;

        // Right Panel - Equipment List
        private Panel panelRight;
        private GroupBox groupEquipmentList;
        private DataGridView dgvEquipment;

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
            this.groupEquipmentDetails = new GroupBox();
            this.lblStatus = new Label();
            this.cmbStatus = new ComboBox();
            this.lblNextServiceDate = new Label();
            this.dtpNextServiceDate = new DateTimePicker();
            this.lblLastServiceDate = new Label();
            this.dtpLastServiceDate = new DateTimePicker();
            this.lblPurchaseDate = new Label();
            this.dtpPurchaseDate = new DateTimePicker();
            this.lblCategory = new Label();
            this.txtCategory = new TextBox();
            this.lblMachineName = new Label();
            this.txtMachineName = new TextBox();
            this.lblEquipmentID = new Label();
            this.txtEquipmentID = new TextBox();
            this.btnAdd = new Button();
            this.btnSave = new Button();
            this.btnUpdate = new Button();
            this.btnDelete = new Button();
            this.btnRefresh = new Button();
            this.btnCloseForm = new Button();
            this.panelRight = new Panel();
            this.groupEquipmentList = new GroupBox();
            this.dgvEquipment = new DataGridView();

            this.panelHeader.SuspendLayout();
            this.panelMain.SuspendLayout();
            this.panelLeft.SuspendLayout();
            this.groupEquipmentDetails.SuspendLayout();
            this.panelRight.SuspendLayout();
            this.groupEquipmentList.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvEquipment)).BeginInit();
            this.SuspendLayout();

            // ========== FORM ==========
            this.ClientSize = new Size(1300, 700);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.FromArgb(18, 18, 18);
            this.Text = "Equipment Management";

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
            this.lblTitle.Text = "Equipment Management";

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
            this.panelLeft.Controls.Add(this.groupEquipmentDetails);
            this.panelLeft.Controls.Add(this.btnAdd);
            this.panelLeft.Controls.Add(this.btnSave);
            this.panelLeft.Controls.Add(this.btnUpdate);
            this.panelLeft.Controls.Add(this.btnDelete);
            this.panelLeft.Controls.Add(this.btnRefresh);
            this.panelLeft.Controls.Add(this.btnCloseForm);
            this.panelLeft.Location = new Point(20, 20);
            this.panelLeft.Size = new Size(450, 620);

            // ========== groupEquipmentDetails ==========
            this.groupEquipmentDetails.BackColor = Color.FromArgb(30, 30, 35);
            this.groupEquipmentDetails.Controls.Add(this.lblStatus);
            this.groupEquipmentDetails.Controls.Add(this.cmbStatus);
            this.groupEquipmentDetails.Controls.Add(this.lblNextServiceDate);
            this.groupEquipmentDetails.Controls.Add(this.dtpNextServiceDate);
            this.groupEquipmentDetails.Controls.Add(this.lblLastServiceDate);
            this.groupEquipmentDetails.Controls.Add(this.dtpLastServiceDate);
            this.groupEquipmentDetails.Controls.Add(this.lblPurchaseDate);
            this.groupEquipmentDetails.Controls.Add(this.dtpPurchaseDate);
            this.groupEquipmentDetails.Controls.Add(this.lblCategory);
            this.groupEquipmentDetails.Controls.Add(this.txtCategory);
            this.groupEquipmentDetails.Controls.Add(this.lblMachineName);
            this.groupEquipmentDetails.Controls.Add(this.txtMachineName);
            this.groupEquipmentDetails.Controls.Add(this.lblEquipmentID);
            this.groupEquipmentDetails.Controls.Add(this.txtEquipmentID);
            this.groupEquipmentDetails.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            this.groupEquipmentDetails.ForeColor = Color.White;
            this.groupEquipmentDetails.Location = new Point(0, 0);
            this.groupEquipmentDetails.Size = new Size(450, 500);
            this.groupEquipmentDetails.Text = " Equipment Details ";

            int yPos = 35;
            int labelWidth = 120;
            int textWidth = 280;
            int xLabel = 20;
            int xText = 150;

            // Equipment ID
            this.lblEquipmentID.Location = new Point(xLabel, yPos);
            this.lblEquipmentID.Size = new Size(labelWidth, 25);
            this.lblEquipmentID.Text = "Equipment ID:";
            this.txtEquipmentID.Location = new Point(xText, yPos);
            this.txtEquipmentID.Size = new Size(textWidth, 25);
            this.txtEquipmentID.ReadOnly = true;
            this.txtEquipmentID.BackColor = Color.FromArgb(60, 60, 60);
            this.txtEquipmentID.ForeColor = Color.White;

            // Machine Name
            yPos += 45;
            this.lblMachineName.Location = new Point(xLabel, yPos);
            this.lblMachineName.Size = new Size(labelWidth, 25);
            this.lblMachineName.Text = "Machine Name:*";
            this.txtMachineName.Location = new Point(xText, yPos);
            this.txtMachineName.Size = new Size(textWidth, 25);
            this.txtMachineName.BackColor = Color.White;
            this.txtMachineName.ForeColor = Color.Black;

            // Category
            yPos += 45;
            this.lblCategory.Location = new Point(xLabel, yPos);
            this.lblCategory.Size = new Size(labelWidth, 25);
            this.lblCategory.Text = "Category:";
            this.txtCategory.Location = new Point(xText, yPos);
            this.txtCategory.Size = new Size(textWidth, 25);
            this.txtCategory.BackColor = Color.White;
            this.txtCategory.ForeColor = Color.Black;

            // Purchase Date
            yPos += 45;
            this.lblPurchaseDate.Location = new Point(xLabel, yPos);
            this.lblPurchaseDate.Size = new Size(labelWidth, 25);
            this.lblPurchaseDate.Text = "Purchase Date:";
            this.dtpPurchaseDate.Location = new Point(xText, yPos);
            this.dtpPurchaseDate.Size = new Size(textWidth, 25);
            this.dtpPurchaseDate.Format = DateTimePickerFormat.Short;

            // Last Service Date
            yPos += 45;
            this.lblLastServiceDate.Location = new Point(xLabel, yPos);
            this.lblLastServiceDate.Size = new Size(labelWidth, 25);
            this.lblLastServiceDate.Text = "Last Service Date:";
            this.dtpLastServiceDate.Location = new Point(xText, yPos);
            this.dtpLastServiceDate.Size = new Size(textWidth, 25);
            this.dtpLastServiceDate.Format = DateTimePickerFormat.Short;
            this.dtpLastServiceDate.ValueChanged += new System.EventHandler(this.dtpLastServiceDate_ValueChanged);

            // Next Service Date
            yPos += 45;
            this.lblNextServiceDate.Location = new Point(xLabel, yPos);
            this.lblNextServiceDate.Size = new Size(labelWidth, 25);
            this.lblNextServiceDate.Text = "Next Service Date:";
            this.dtpNextServiceDate.Location = new Point(xText, yPos);
            this.dtpNextServiceDate.Size = new Size(textWidth, 25);
            this.dtpNextServiceDate.Format = DateTimePickerFormat.Short;
            this.dtpNextServiceDate.Enabled = false;

            // Status
            yPos += 45;
            this.lblStatus.Location = new Point(xLabel, yPos);
            this.lblStatus.Size = new Size(labelWidth, 25);
            this.lblStatus.Text = "Status:*";
            this.cmbStatus.Location = new Point(xText, yPos);
            this.cmbStatus.Size = new Size(textWidth, 25);
            this.cmbStatus.DropDownStyle = ComboBoxStyle.DropDownList;
            this.cmbStatus.Items.AddRange(new object[] { "Working", "Maintenance", "Broken" });
            this.cmbStatus.BackColor = Color.White;

            // ========== BUTTONS ==========
            int btnY = 520;
            int btnWidth = 70;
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
            this.panelRight.Controls.Add(this.groupEquipmentList);
            this.panelRight.Location = new Point(490, 20);
            this.panelRight.Size = new Size(770, 620);

            // ========== groupEquipmentList ==========
            this.groupEquipmentList.BackColor = Color.FromArgb(30, 30, 35);
            this.groupEquipmentList.Controls.Add(this.dgvEquipment);
            this.groupEquipmentList.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            this.groupEquipmentList.ForeColor = Color.White;
            this.groupEquipmentList.Location = new Point(0, 0);
            this.groupEquipmentList.Size = new Size(770, 620);
            this.groupEquipmentList.Text = " Equipment List ";

            this.dgvEquipment.BackgroundColor = Color.FromArgb(40, 40, 40);
            this.dgvEquipment.BorderStyle = BorderStyle.None;
            this.dgvEquipment.GridColor = Color.FromArgb(60, 60, 60);
            this.dgvEquipment.Location = new Point(10, 30);
            this.dgvEquipment.Name = "dgvEquipment";
            this.dgvEquipment.Size = new Size(750, 570);
            this.dgvEquipment.RowHeadersVisible = false;
            this.dgvEquipment.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            this.dgvEquipment.TabIndex = 0;
            this.dgvEquipment.SelectionChanged += new System.EventHandler(this.dgvEquipment_SelectionChanged);

            // Add controls to form
            this.Controls.Add(this.panelMain);
            this.Controls.Add(this.panelHeader);

            // Cleanup
            this.panelHeader.ResumeLayout(false);
            this.panelHeader.PerformLayout();
            this.panelMain.ResumeLayout(false);
            this.panelLeft.ResumeLayout(false);
            this.groupEquipmentDetails.ResumeLayout(false);
            this.groupEquipmentDetails.PerformLayout();
            this.panelRight.ResumeLayout(false);
            this.groupEquipmentList.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvEquipment)).EndInit();
            this.ResumeLayout(false);
        }
    }
}