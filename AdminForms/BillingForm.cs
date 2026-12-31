using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using System.IO;
using SmartGymManagementSystem.BL;

namespace SmartGymManagementSystem  // CHANGE THIS - Remove .AdminForms
{
    public partial class BillingForm : Form
    {
        private BillingManager billingLogic;
        private Member memberLogic;
        private DataTable allBills;

        public BillingForm()
        {
            InitializeComponent();
            billingLogic = new BillingManager();
            memberLogic = new Member();
            SetupForm();
            LoadBillingRecords();
            LoadMembersToComboBox();
            GenerateBillNumber();
        }

        // Rest of your code remains exactly the same...
        private void SetupForm()
        {
            this.Text = "Billing & Invoicing - Smart Gym System";
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Size = new Size(1200, 700);
            this.BackColor = Color.FromArgb(18, 18, 18);
        }

        private void LoadBillingRecords()
        {
            try
            {
                allBills = billingLogic.GetAllBillingRecords();
                dgvBillingRecords.DataSource = allBills;

                dgvBillingRecords.BackgroundColor = Color.FromArgb(30, 30, 35);
                dgvBillingRecords.BorderStyle = BorderStyle.None;
                dgvBillingRecords.RowHeadersVisible = false;
                dgvBillingRecords.AllowUserToAddRows = false;
                dgvBillingRecords.AllowUserToDeleteRows = false;
                dgvBillingRecords.ReadOnly = true;
                dgvBillingRecords.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
                dgvBillingRecords.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

                dgvBillingRecords.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(45, 45, 45);
                dgvBillingRecords.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
                dgvBillingRecords.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10, FontStyle.Bold);
                dgvBillingRecords.EnableHeadersVisualStyles = false;

                dgvBillingRecords.DefaultCellStyle.BackColor = Color.FromArgb(35, 35, 40);
                dgvBillingRecords.DefaultCellStyle.ForeColor = Color.White;
                dgvBillingRecords.DefaultCellStyle.Font = new Font("Segoe UI", 9);
                dgvBillingRecords.DefaultCellStyle.SelectionBackColor = Color.FromArgb(220, 50, 50);
                dgvBillingRecords.DefaultCellStyle.SelectionForeColor = Color.White;
                dgvBillingRecords.GridColor = Color.FromArgb(50, 50, 55);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading billing records: {ex.Message}", "Error",
                              MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadMembersToComboBox()
        {
            try
            {
                DataTable members = memberLogic.GetMembersForComboBox();
                cmbMember.DisplayMember = "FullName";
                cmbMember.ValueMember = "MemberID";
                cmbMember.DataSource = members;
                cmbMember.SelectedIndex = -1;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading members: {ex.Message}", "Error",
                              MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void GenerateBillNumber()
        {
            try
            {
                txtBillNumber.Text = billingLogic.GenerateBillNumber();
            }
            catch
            {
                txtBillNumber.Text = "BILL-0001";
            }
        }

        private void CalculateAmount()
        {
            if (cmbPlanDuration.SelectedItem != null && cmbMember.SelectedValue != null)
            {
                int duration = Convert.ToInt32(cmbPlanDuration.SelectedItem);
                int monthlyFee = 0;

                DataTable members = memberLogic.GetAllMembers();
                DataRow[] rows = members.Select($"MemberID = {cmbMember.SelectedValue}");
                if (rows.Length > 0)
                {
                    string planType = rows[0]["PlanType"].ToString();
                    switch (planType)
                    {
                        case "Basic": monthlyFee = 2000; break;
                        case "Standard": monthlyFee = 3500; break;
                        case "Premium": monthlyFee = 5000; break;
                    }
                }

                decimal total = monthlyFee * duration;
                txtAmount.Text = total.ToString("F2");
            }
        }

        private void cmbMember_SelectedIndexChanged(object sender, EventArgs e)
        {
            CalculateAmount();
        }

        private void cmbPlanDuration_SelectedIndexChanged(object sender, EventArgs e)
        {
            CalculateAmount();
        }

        private void btnProcessPayment_Click(object sender, EventArgs e)
        {
            try
            {
                if (cmbMember.SelectedValue == null)
                {
                    MessageBox.Show("Please select a member!", "Validation",
                                  MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (cmbPlanDuration.SelectedIndex == -1)
                {
                    MessageBox.Show("Please select plan duration!", "Validation",
                                  MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (cmbPaymentMethod.SelectedIndex == -1)
                {
                    MessageBox.Show("Please select payment method!", "Validation",
                                  MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (!decimal.TryParse(txtAmount.Text, out decimal amount) || amount <= 0)
                {
                    MessageBox.Show("Invalid amount!", "Validation",
                                  MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                int memberID = Convert.ToInt32(cmbMember.SelectedValue);
                string billNumber = txtBillNumber.Text;
                int duration = Convert.ToInt32(cmbPlanDuration.SelectedItem);
                string paymentMethod = cmbPaymentMethod.Text;
                string transactionID = string.IsNullOrWhiteSpace(txtTransactionID.Text) ? "N/A" : txtTransactionID.Text;

                bool success = billingLogic.GenerateBill(
                    billNumber, memberID, amount, dtpPaymentDate.Value,
                    duration, paymentMethod, transactionID
                );

                if (success)
                {
                    string memberName = cmbMember.Text;

                    SaveFileDialog saveDialog = new SaveFileDialog();
                    saveDialog.Filter = "Text Files|*.txt";
                    saveDialog.Title = "Save Receipt";
                    saveDialog.FileName = $"Receipt_{billNumber}_{DateTime.Now:yyyyMMdd}";

                    if (saveDialog.ShowDialog() == DialogResult.OK)
                    {
                        if (billingLogic.ExportReceiptToText(billNumber, memberName, amount,
                            dtpPaymentDate.Value, duration, paymentMethod, saveDialog.FileName))
                        {
                            MessageBox.Show($"Payment processed successfully!\nReceipt saved to:\n{saveDialog.FileName}",
                                          "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }
                    }
                    else
                    {
                        MessageBox.Show("Payment processed successfully!", "Success",
                                      MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }

                    LoadBillingRecords();
                    ResetForm();
                }
                else
                {
                    MessageBox.Show("Failed to process payment!", "Error",
                                  MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error processing payment: {ex.Message}", "Error",
                              MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ResetForm()
        {
            cmbMember.SelectedIndex = -1;
            cmbPlanDuration.SelectedIndex = -1;
            cmbPaymentMethod.SelectedIndex = -1;
            txtTransactionID.Clear();
            txtAmount.Clear();
            dtpPaymentDate.Value = DateTime.Now;
            GenerateBillNumber();
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadBillingRecords();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}