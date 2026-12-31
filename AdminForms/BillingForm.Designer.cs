using System.Drawing;
using System.Windows.Forms;

namespace SmartGymManagementSystem
{
    partial class BillingForm
    {
        private System.ComponentModel.IContainer components = null;

        // Header
        private Panel panelHeader;
        private Label lblTitle;
        private Button btnClose;

        // Main Panel
        private Panel panelMain;

        // Left Panel - Payment Details
        private Panel panelLeft;
        private GroupBox groupPaymentDetails;
        private Label lblBillNumber;
        private TextBox txtBillNumber;
        private Label lblMember;
        private ComboBox cmbMember;
        private Label lblAmount;
        private TextBox txtAmount;
        private Label lblPaymentDate;
        private DateTimePicker dtpPaymentDate;
        private Label lblPlanDuration;
        private ComboBox cmbPlanDuration;
        private Label lblPaymentMethod;
        private ComboBox cmbPaymentMethod;
        private Label lblTransactionID;
        private TextBox txtTransactionID;

        // Buttons
        private Button btnProcessPayment;
        private Button btnRefresh;
        private Button btnCloseForm;

        // Right Panel - Transaction History
        private Panel panelRight;
        private GroupBox groupBillingHistory;
        private DataGridView dgvBillingRecords;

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
            this.groupPaymentDetails = new GroupBox();
            this.lblTransactionID = new Label();
            this.txtTransactionID = new TextBox();
            this.lblPaymentMethod = new Label();
            this.cmbPaymentMethod = new ComboBox();
            this.lblPlanDuration = new Label();
            this.cmbPlanDuration = new ComboBox();
            this.lblPaymentDate = new Label();
            this.dtpPaymentDate = new DateTimePicker();
            this.lblAmount = new Label();
            this.txtAmount = new TextBox();
            this.lblMember = new Label();
            this.cmbMember = new ComboBox();
            this.lblBillNumber = new Label();
            this.txtBillNumber = new TextBox();
            this.btnProcessPayment = new Button();
            this.btnRefresh = new Button();
            this.btnCloseForm = new Button();
            this.panelRight = new Panel();
            this.groupBillingHistory = new GroupBox();
            this.dgvBillingRecords = new DataGridView();

            this.panelHeader.SuspendLayout();
            this.panelMain.SuspendLayout();
            this.panelLeft.SuspendLayout();
            this.groupPaymentDetails.SuspendLayout();
            this.panelRight.SuspendLayout();
            this.groupBillingHistory.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvBillingRecords)).BeginInit();
            this.SuspendLayout();

            // ========== FORM ==========
            this.ClientSize = new Size(1300, 700);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.FromArgb(18, 18, 18);
            this.Text = "Billing & Invoicing";
            this.MinimumSize = new Size(1000, 600);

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
            this.lblTitle.Text = "Billing & Invoicing";

            this.btnClose.BackColor = Color.FromArgb(220, 50, 50);
            this.btnClose.FlatStyle = FlatStyle.Flat;
            this.btnClose.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            this.btnClose.ForeColor = Color.White;
            this.btnClose.Location = new Point(1220, 12);
            this.btnClose.Size = new Size(60, 35);
            this.btnClose.Text = "✕";
            this.btnClose.UseVisualStyleBackColor = false;
            this.btnClose.Cursor = Cursors.Hand;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);

            // ========== panelMain ==========
            this.panelMain.BackColor = Color.FromArgb(18, 18, 18);
            this.panelMain.Controls.Add(this.panelLeft);
            this.panelMain.Controls.Add(this.panelRight);
            this.panelMain.Dock = DockStyle.Fill;
            this.panelMain.Padding = new Padding(20);

            // ========== panelLeft (Payment Details) ==========
            this.panelLeft.BackColor = Color.FromArgb(18, 18, 18);
            this.panelLeft.Controls.Add(this.groupPaymentDetails);
            this.panelLeft.Controls.Add(this.btnProcessPayment);
            this.panelLeft.Controls.Add(this.btnRefresh);
            this.panelLeft.Controls.Add(this.btnCloseForm);
            this.panelLeft.Location = new Point(20, 20);
            this.panelLeft.Size = new Size(480, 620);

            // ========== groupPaymentDetails ==========
            this.groupPaymentDetails.BackColor = Color.FromArgb(30, 30, 35);
            this.groupPaymentDetails.Controls.Add(this.lblTransactionID);
            this.groupPaymentDetails.Controls.Add(this.txtTransactionID);
            this.groupPaymentDetails.Controls.Add(this.lblPaymentMethod);
            this.groupPaymentDetails.Controls.Add(this.cmbPaymentMethod);
            this.groupPaymentDetails.Controls.Add(this.lblPlanDuration);
            this.groupPaymentDetails.Controls.Add(this.cmbPlanDuration);
            this.groupPaymentDetails.Controls.Add(this.lblPaymentDate);
            this.groupPaymentDetails.Controls.Add(this.dtpPaymentDate);
            this.groupPaymentDetails.Controls.Add(this.lblAmount);
            this.groupPaymentDetails.Controls.Add(this.txtAmount);
            this.groupPaymentDetails.Controls.Add(this.lblMember);
            this.groupPaymentDetails.Controls.Add(this.cmbMember);
            this.groupPaymentDetails.Controls.Add(this.lblBillNumber);
            this.groupPaymentDetails.Controls.Add(this.txtBillNumber);
            this.groupPaymentDetails.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            this.groupPaymentDetails.ForeColor = Color.White;
            this.groupPaymentDetails.Location = new Point(0, 0);
            this.groupPaymentDetails.Size = new Size(480, 480);
            this.groupPaymentDetails.Text = "  PAYMENT DETAILS  ";

            int yPos = 45;
            int labelWidth = 130;
            int textWidth = 280;
            int xLabel = 25;
            int xText = 170;

            // Bill Number
            this.lblBillNumber.Location = new Point(xLabel, yPos);
            this.lblBillNumber.Size = new Size(labelWidth, 30);
            this.lblBillNumber.Text = "Bill Number:";
            this.txtBillNumber.Location = new Point(xText, yPos);
            this.txtBillNumber.Size = new Size(textWidth, 30);
            this.txtBillNumber.ReadOnly = true;
            this.txtBillNumber.BackColor = Color.FromArgb(50, 50, 55);
            this.txtBillNumber.ForeColor = Color.White;

            // Member
            yPos += 50;
            this.lblMember.Location = new Point(xLabel, yPos);
            this.lblMember.Size = new Size(labelWidth, 30);
            this.lblMember.Text = "Member:*";
            this.cmbMember.Location = new Point(xText, yPos);
            this.cmbMember.Size = new Size(textWidth, 30);
            this.cmbMember.DropDownStyle = ComboBoxStyle.DropDownList;
            this.cmbMember.BackColor = Color.FromArgb(50, 50, 55);
            this.cmbMember.ForeColor = Color.White;
            this.cmbMember.FlatStyle = FlatStyle.Flat;
            this.cmbMember.SelectedIndexChanged += new System.EventHandler(this.cmbMember_SelectedIndexChanged);

            // Amount
            yPos += 50;
            this.lblAmount.Location = new Point(xLabel, yPos);
            this.lblAmount.Size = new Size(labelWidth, 30);
            this.lblAmount.Text = "Amount (Rs.):";
            this.txtAmount.Location = new Point(xText, yPos);
            this.txtAmount.Size = new Size(textWidth, 30);
            this.txtAmount.ReadOnly = true;
            this.txtAmount.BackColor = Color.FromArgb(50, 50, 55);
            this.txtAmount.ForeColor = Color.FromArgb(220, 50, 50);
            this.txtAmount.Font = new Font("Segoe UI", 14F, FontStyle.Bold);

            // Payment Date
            yPos += 50;
            this.lblPaymentDate.Location = new Point(xLabel, yPos);
            this.lblPaymentDate.Size = new Size(labelWidth, 30);
            this.lblPaymentDate.Text = "Payment Date:";
            this.dtpPaymentDate.Location = new Point(xText, yPos);
            this.dtpPaymentDate.Size = new Size(textWidth, 30);
            this.dtpPaymentDate.Format = DateTimePickerFormat.Short;

            // Plan Duration
            yPos += 50;
            this.lblPlanDuration.Location = new Point(xLabel, yPos);
            this.lblPlanDuration.Size = new Size(labelWidth, 30);
            this.lblPlanDuration.Text = "Plan Duration (Months):*";
            this.cmbPlanDuration.Location = new Point(xText, yPos);
            this.cmbPlanDuration.Size = new Size(textWidth, 30);
            this.cmbPlanDuration.DropDownStyle = ComboBoxStyle.DropDownList;
            this.cmbPlanDuration.Items.AddRange(new object[] { "1", "3", "6", "12" });
            this.cmbPlanDuration.BackColor = Color.FromArgb(50, 50, 55);
            this.cmbPlanDuration.ForeColor = Color.White;
            this.cmbPlanDuration.SelectedIndexChanged += new System.EventHandler(this.cmbPlanDuration_SelectedIndexChanged);

            // Payment Method
            yPos += 50;
            this.lblPaymentMethod.Location = new Point(xLabel, yPos);
            this.lblPaymentMethod.Size = new Size(labelWidth, 30);
            this.lblPaymentMethod.Text = "Payment Method:*";
            this.cmbPaymentMethod.Location = new Point(xText, yPos);
            this.cmbPaymentMethod.Size = new Size(textWidth, 30);
            this.cmbPaymentMethod.DropDownStyle = ComboBoxStyle.DropDownList;
            this.cmbPaymentMethod.Items.AddRange(new object[] { "Cash", "Card", "Online" });
            this.cmbPaymentMethod.BackColor = Color.FromArgb(50, 50, 55);
            this.cmbPaymentMethod.ForeColor = Color.White;

            // Transaction ID
            yPos += 50;
            this.lblTransactionID.Location = new Point(xLabel, yPos);
            this.lblTransactionID.Size = new Size(labelWidth, 30);
            this.lblTransactionID.Text = "Transaction ID:";
            this.txtTransactionID.Location = new Point(xText, yPos);
            this.txtTransactionID.Size = new Size(textWidth, 30);
            this.txtTransactionID.BackColor = Color.FromArgb(50, 50, 55);
            this.txtTransactionID.ForeColor = Color.White;

            // ========== BUTTONS ==========
            int btnY = 500;
            int btnWidth = 150;
            int btnSpacing = 15;

            this.btnProcessPayment.BackColor = Color.FromArgb(50, 150, 50);
            this.btnProcessPayment.FlatStyle = FlatStyle.Flat;
            this.btnProcessPayment.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            this.btnProcessPayment.ForeColor = Color.White;
            this.btnProcessPayment.Location = new Point(15, btnY);
            this.btnProcessPayment.Size = new Size(btnWidth, 45);
            this.btnProcessPayment.Text = "Process Payment";
            this.btnProcessPayment.UseVisualStyleBackColor = false;
            this.btnProcessPayment.Cursor = Cursors.Hand;
            this.btnProcessPayment.Click += new System.EventHandler(this.btnProcessPayment_Click);

            this.btnRefresh.BackColor = Color.FromArgb(64, 64, 64);
            this.btnRefresh.FlatStyle = FlatStyle.Flat;
            this.btnRefresh.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            this.btnRefresh.ForeColor = Color.White;
            this.btnRefresh.Location = new Point(15 + btnWidth + btnSpacing, btnY);
            this.btnRefresh.Size = new Size(btnWidth - 30, 45);
            this.btnRefresh.Text = "Refresh";
            this.btnRefresh.UseVisualStyleBackColor = false;
            this.btnRefresh.Cursor = Cursors.Hand;
            this.btnRefresh.Click += new System.EventHandler(this.btnRefresh_Click);

            this.btnCloseForm.BackColor = Color.FromArgb(220, 50, 50);
            this.btnCloseForm.FlatStyle = FlatStyle.Flat;
            this.btnCloseForm.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            this.btnCloseForm.ForeColor = Color.White;
            this.btnCloseForm.Location = new Point(15 + (btnWidth + btnSpacing) * 2 - 30, btnY);
            this.btnCloseForm.Size = new Size(btnWidth - 30, 45);
            this.btnCloseForm.Text = "Close";
            this.btnCloseForm.UseVisualStyleBackColor = false;
            this.btnCloseForm.Cursor = Cursors.Hand;
            this.btnCloseForm.Click += new System.EventHandler(this.btnClose_Click);

            // ========== panelRight (Transaction History) - FIXED ==========
            this.panelRight.BackColor = Color.FromArgb(18, 18, 18);
            this.panelRight.Controls.Add(this.groupBillingHistory);
            this.panelRight.Location = new Point(520, 20);
            this.panelRight.Size = new Size(740, 620);
            this.panelRight.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;

            // ========== groupBillingHistory ==========
            this.groupBillingHistory.BackColor = Color.FromArgb(30, 30, 35);
            this.groupBillingHistory.Controls.Add(this.dgvBillingRecords);
            this.groupBillingHistory.Dock = DockStyle.Fill;
            this.groupBillingHistory.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            this.groupBillingHistory.ForeColor = Color.White;
            this.groupBillingHistory.Text = "  TRANSACTION HISTORY  ";

            // ========== dgvBillingRecords - TABLE PROPERLY VISIBLE ==========
            this.dgvBillingRecords.Dock = DockStyle.Fill;
            this.dgvBillingRecords.BackgroundColor = Color.FromArgb(35, 35, 40);
            this.dgvBillingRecords.BorderStyle = BorderStyle.None;
            this.dgvBillingRecords.RowHeadersVisible = false;
            this.dgvBillingRecords.AllowUserToAddRows = false;
            this.dgvBillingRecords.AllowUserToDeleteRows = false;
            this.dgvBillingRecords.ReadOnly = true;
            this.dgvBillingRecords.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            this.dgvBillingRecords.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            // Column Header Style
            this.dgvBillingRecords.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(45, 45, 50);
            this.dgvBillingRecords.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            this.dgvBillingRecords.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            this.dgvBillingRecords.ColumnHeadersHeight = 40;
            this.dgvBillingRecords.EnableHeadersVisualStyles = false;

            // Row Style
            this.dgvBillingRecords.DefaultCellStyle.BackColor = Color.FromArgb(35, 35, 40);
            this.dgvBillingRecords.DefaultCellStyle.ForeColor = Color.White;
            this.dgvBillingRecords.DefaultCellStyle.Font = new Font("Segoe UI", 9F);
            this.dgvBillingRecords.DefaultCellStyle.SelectionBackColor = Color.FromArgb(220, 50, 50);
            this.dgvBillingRecords.DefaultCellStyle.SelectionForeColor = Color.White;
            this.dgvBillingRecords.RowTemplate.Height = 35;

            // Grid Lines
            this.dgvBillingRecords.GridColor = Color.FromArgb(55, 55, 60);
            this.dgvBillingRecords.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;

            // Alternating Row Colors
            this.dgvBillingRecords.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(40, 40, 45);

            // Add controls
            this.groupBillingHistory.Controls.Add(this.dgvBillingRecords);
            this.panelRight.Controls.Add(this.groupBillingHistory);
            this.panelMain.Controls.Add(this.panelLeft);
            this.panelMain.Controls.Add(this.panelRight);
            this.Controls.Add(this.panelMain);
            this.Controls.Add(this.panelHeader);

            // Cleanup
            this.panelHeader.ResumeLayout(false);
            this.panelHeader.PerformLayout();
            this.panelMain.ResumeLayout(false);
            this.panelLeft.ResumeLayout(false);
            this.groupPaymentDetails.ResumeLayout(false);
            this.groupPaymentDetails.PerformLayout();
            this.panelRight.ResumeLayout(false);
            this.groupBillingHistory.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvBillingRecords)).EndInit();
            this.ResumeLayout(false);
        }
    }
}