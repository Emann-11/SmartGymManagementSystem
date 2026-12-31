using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using SmartGymManagementSystem.BL;

namespace SmartGymManagementSystem.AdminForms
{
    public partial class MemberForm : Form
    {
        private Member memberLogic;
        private Trainer trainerLogic;
        private string userRole;
        private DataTable allMembers;
        private int currentMemberID = 0;

        public MemberForm(string role)
        {
            InitializeComponent();
            memberLogic = new Member();
            trainerLogic = new Trainer();
            userRole = role;
            SetupForm();
            LoadMembers();
            LoadTrainersToComboBox();
            ClearFields();
        }

        private void SetupForm()
        {
            this.Text = "Member Management - Smart Gym System";
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Size = new Size(1300, 750);
            this.BackColor = Color.FromArgb(18, 18, 18);

            if (userRole == "Member")
            {
                btnAdd.Enabled = false;
                btnUpdate.Enabled = false;
                btnDelete.Enabled = false;
                btnSave.Enabled = false;
                txtFullName.ReadOnly = true;
                txtAge.ReadOnly = true;
                txtPhone.ReadOnly = true;
                cmbPlanType.Enabled = false;
                cmbTrainer.Enabled = false;
                txtHeight.ReadOnly = true;
                txtWeight.ReadOnly = true;
            }
        }

        private void LoadMembers()
        {
            try
            {
                allMembers = memberLogic.GetAllMembers();
                dgvMembers.DataSource = allMembers;

                // Configure DataGridView
                dgvMembers.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                dgvMembers.BackgroundColor = Color.FromArgb(40, 40, 40);
                dgvMembers.DefaultCellStyle.BackColor = Color.FromArgb(50, 50, 50);
                dgvMembers.DefaultCellStyle.ForeColor = Color.White;
                dgvMembers.ColumnHeadersDefaultCellStyle.BackColor = Color.Black;
                dgvMembers.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
                dgvMembers.GridColor = Color.FromArgb(60, 60, 60);
                dgvMembers.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
                dgvMembers.MultiSelect = false;

                // Highlight expired members in red
                foreach (DataGridViewRow row in dgvMembers.Rows)
                {
                    if (row.Cells["Status"] != null && row.Cells["Status"].Value != null)
                    {
                        string status = row.Cells["Status"].Value.ToString();
                        if (status == "Expired")
                        {
                            row.DefaultCellStyle.BackColor = Color.FromArgb(180, 40, 40);
                            row.DefaultCellStyle.ForeColor = Color.White;
                        }
                    }

                    if (row.Cells["ExpiryDate"] != null && row.Cells["ExpiryDate"].Value != null)
                    {
                        DateTime expiryDate = Convert.ToDateTime(row.Cells["ExpiryDate"].Value);
                        if (expiryDate <= DateTime.Now.AddDays(7) && expiryDate > DateTime.Now)
                        {
                            row.DefaultCellStyle.BackColor = Color.FromArgb(200, 100, 30);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading members: {ex.Message}", "Error",
                              MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadTrainersToComboBox()
        {
            try
            {
                DataTable trainers = trainerLogic.GetAllTrainers();
                cmbTrainer.DisplayMember = "FullName";
                cmbTrainer.ValueMember = "TrainerID";
                cmbTrainer.DataSource = trainers;
                cmbTrainer.SelectedIndex = -1;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading trainers: {ex.Message}", "Error",
                              MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ClearFields()
        {
            txtMemberID.Clear();
            txtFullName.Clear();
            txtAge.Clear();
            txtPhone.Clear();
            cmbPlanType.SelectedIndex = -1;
            cmbTrainer.SelectedIndex = -1;
            dtpRegistrationDate.Value = DateTime.Now;
            dtpExpiryDate.Value = DateTime.Now.AddMonths(12);
            txtHeight.Clear();
            txtWeight.Clear();
            lblBMI.Text = "BMI: --";
            lblBMIStatus.Text = "Status: --";
            currentMemberID = 0;
            btnAdd.Enabled = true;
            btnUpdate.Enabled = false;
            btnDelete.Enabled = false;
            btnSave.Enabled = true;
        }

        private void CalculateAndDisplayBMI()
        {
            if (decimal.TryParse(txtHeight.Text, out decimal height) &&
                decimal.TryParse(txtWeight.Text, out decimal weight) && height > 0)
            {
                decimal bmi = memberLogic.CalculateBMI(weight, height);
                string status = memberLogic.GetBMIStatus(bmi);
                lblBMI.Text = $"BMI: {bmi:F2}";
                lblBMIStatus.Text = $"Status: {status}";

                if (status == "Normal")
                    lblBMIStatus.ForeColor = Color.LightGreen;
                else if (status == "Overweight" || status == "Obese")
                    lblBMIStatus.ForeColor = Color.Orange;
                else
                    lblBMIStatus.ForeColor = Color.Yellow;
            }
            else
            {
                lblBMI.Text = "BMI: --";
                lblBMIStatus.Text = "Status: --";
            }
        }

        private void dgvMembers_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvMembers.SelectedRows.Count > 0)
            {
                DataGridViewRow row = dgvMembers.SelectedRows[0];
                currentMemberID = Convert.ToInt32(row.Cells["MemberID"].Value);
                txtMemberID.Text = currentMemberID.ToString();
                txtFullName.Text = row.Cells["FullName"].Value.ToString();
                txtAge.Text = row.Cells["Age"].Value.ToString();
                txtPhone.Text = row.Cells["Phone"].Value.ToString();
                cmbPlanType.Text = row.Cells["PlanType"].Value.ToString();

                if (row.Cells["TrainerName"].Value != DBNull.Value)
                    cmbTrainer.Text = row.Cells["TrainerName"].Value.ToString();

                dtpRegistrationDate.Value = Convert.ToDateTime(row.Cells["RegistrationDate"].Value);
                dtpExpiryDate.Value = Convert.ToDateTime(row.Cells["ExpiryDate"].Value);
                txtHeight.Text = row.Cells["Height"].Value.ToString();
                txtWeight.Text = row.Cells["Weight"].Value.ToString();

                CalculateAndDisplayBMI();

                btnAdd.Enabled = false;
                btnUpdate.Enabled = true;
                btnDelete.Enabled = true;
                btnSave.Enabled = false;
            }
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            ClearFields();
            txtFullName.Focus();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                // Validation
                if (string.IsNullOrWhiteSpace(txtFullName.Text))
                {
                    MessageBox.Show("Please enter full name!", "Validation",
                                  MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtFullName.Focus();
                    return;
                }

                if (string.IsNullOrWhiteSpace(txtAge.Text) || !int.TryParse(txtAge.Text, out int age) || age < 10 || age > 100)
                {
                    MessageBox.Show("Please enter valid age (10-100)!", "Validation",
                                  MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtAge.Focus();
                    return;
                }

                if (string.IsNullOrWhiteSpace(txtPhone.Text))
                {
                    MessageBox.Show("Please enter phone number!", "Validation",
                                  MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtPhone.Focus();
                    return;
                }

                if (cmbPlanType.SelectedIndex == -1)
                {
                    MessageBox.Show("Please select a plan type!", "Validation",
                                  MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (!decimal.TryParse(txtHeight.Text, out decimal height) || height <= 0)
                {
                    MessageBox.Show("Please enter valid height in cm!", "Validation",
                                  MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtHeight.Focus();
                    return;
                }

                if (!decimal.TryParse(txtWeight.Text, out decimal weight) || weight <= 0)
                {
                    MessageBox.Show("Please enter valid weight in kg!", "Validation",
                                  MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtWeight.Focus();
                    return;
                }

                int? trainerID = null;
                if (cmbTrainer.SelectedValue != null && cmbTrainer.SelectedValue is int)
                    trainerID = Convert.ToInt32(cmbTrainer.SelectedValue);

                bool success;
                if (currentMemberID == 0) // Add new member
                {
                    success = memberLogic.AddMember(
                        txtFullName.Text.Trim(), age, txtPhone.Text.Trim(), cmbPlanType.Text,
                        trainerID, dtpRegistrationDate.Value, dtpExpiryDate.Value, height, weight
                    );

                    if (success)
                    {
                        MessageBox.Show("Member added successfully!", "Success",
                                      MessageBoxButtons.OK, MessageBoxIcon.Information);
                        LoadMembers();
                        ClearFields();
                    }
                }
                else // Update existing member
                {
                    success = memberLogic.UpdateMember(
                        currentMemberID, txtFullName.Text.Trim(), age, txtPhone.Text.Trim(),
                        cmbPlanType.Text, trainerID, dtpExpiryDate.Value, height, weight
                    );

                    if (success)
                    {
                        MessageBox.Show("Member updated successfully!", "Success",
                                      MessageBoxButtons.OK, MessageBoxIcon.Information);
                        LoadMembers();
                        ClearFields();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error saving member: {ex.Message}", "Error",
                              MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ========== UPDATE BUTTON - Ye database mein update karega ==========
        private void btnUpdate_Click(object sender, EventArgs e)
        {// Find these lines in the button properties section
         // Agar nahi hain to ye lines add karo:

            this.btnUpdate.Click += new System.EventHandler(this.btnUpdate_Click);
            this.btnDelete.Click += new System.EventHandler(this.btnDelete_Click);
            if (currentMemberID == 0)
            {
                MessageBox.Show("Please select a member to update!", "Information",
                              MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            try
            {
                // Validation
                if (string.IsNullOrWhiteSpace(txtFullName.Text))
                {
                    MessageBox.Show("Please enter full name!", "Validation",
                                  MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtFullName.Focus();
                    return;
                }

                if (string.IsNullOrWhiteSpace(txtAge.Text) || !int.TryParse(txtAge.Text, out int age) || age < 10 || age > 100)
                {
                    MessageBox.Show("Please enter valid age (10-100)!", "Validation",
                                  MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtAge.Focus();
                    return;
                }

                if (string.IsNullOrWhiteSpace(txtPhone.Text))
                {
                    MessageBox.Show("Please enter phone number!", "Validation",
                                  MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtPhone.Focus();
                    return;
                }

                if (cmbPlanType.SelectedIndex == -1)
                {
                    MessageBox.Show("Please select a plan type!", "Validation",
                                  MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (!decimal.TryParse(txtHeight.Text, out decimal height) || height <= 0)
                {
                    MessageBox.Show("Please enter valid height in cm!", "Validation",
                                  MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtHeight.Focus();
                    return;
                }

                if (!decimal.TryParse(txtWeight.Text, out decimal weight) || weight <= 0)
                {
                    MessageBox.Show("Please enter valid weight in kg!", "Validation",
                                  MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtWeight.Focus();
                    return;
                }

                int? trainerID = null;
                if (cmbTrainer.SelectedValue != null && cmbTrainer.SelectedValue is int)
                    trainerID = Convert.ToInt32(cmbTrainer.SelectedValue);

                DialogResult confirm = MessageBox.Show($"Are you sure you want to update member '{txtFullName.Text}'?",
                                        "Confirm Update", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (confirm == DialogResult.Yes)
                {
                    bool success = memberLogic.UpdateMember(
                        currentMemberID, txtFullName.Text.Trim(), age, txtPhone.Text.Trim(),
                        cmbPlanType.Text, trainerID, dtpExpiryDate.Value, height, weight
                    );

                    if (success)
                    {
                        MessageBox.Show("Member updated successfully in database!", "Success",
                                      MessageBoxButtons.OK, MessageBoxIcon.Information);
                        LoadMembers(); // Refresh the grid
                        ClearFields();
                    }
                    else
                    {
                        MessageBox.Show("Failed to update member!", "Error",
                                      MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error updating member: {ex.Message}", "Error",
                              MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ========== DELETE BUTTON - Ye database se delete karega ==========
        private void btnDelete_Click(object sender, EventArgs e)
        {
            this.btnDelete.Click += new System.EventHandler(this.btnDelete_Click);
            if (currentMemberID == 0)
            {
                MessageBox.Show("Please select a member to delete!", "Information",
                              MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            DialogResult result = MessageBox.Show($"Are you sure you want to delete '{txtFullName.Text}'?\n\nThis action cannot be undone!",
                                  "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

            if (result == DialogResult.Yes)
            {
                try
                {
                    bool success = memberLogic.DeleteMember(currentMemberID);

                    if (success)
                    {
                        MessageBox.Show("Member deleted successfully from database!", "Success",
                                      MessageBoxButtons.OK, MessageBoxIcon.Information);
                        LoadMembers(); // Refresh the grid
                        ClearFields();
                    }
                    else
                    {
                        MessageBox.Show("Failed to delete member!", "Error",
                                      MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error deleting member: {ex.Message}", "Error",
                                  MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            string searchTerm = txtSearch.Text.Trim();
            if (string.IsNullOrEmpty(searchTerm))
            {
                LoadMembers();
            }
            else
            {
                try
                {
                    DataTable searchResults = memberLogic.SearchMembers(searchTerm);
                    dgvMembers.DataSource = searchResults;
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error searching: {ex.Message}", "Error",
                                  MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadMembers();
            ClearFields();
            txtSearch.Clear();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void txtHeight_TextChanged(object sender, EventArgs e)
        {
            CalculateAndDisplayBMI();
        }

        private void txtWeight_TextChanged(object sender, EventArgs e)
        {
            CalculateAndDisplayBMI();
        }

        private void btnViewFitnessCard_Click(object sender, EventArgs e)
        {
            if (currentMemberID == 0)
            {
                MessageBox.Show("Please select a member to view fitness card!", "Information",
                              MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            string fitnessCard = $@"
╔══════════════════════════════════════════════════════════════════════╗
║                         FITNESS CARD                                 ║
╠══════════════════════════════════════════════════════════════════════╣
║ Member ID: {currentMemberID,-60}║
║ Name: {txtFullName.Text,-60}║
║ Age: {txtAge.Text,-61}║
║ Phone: {txtPhone.Text,-59}║
║ Plan: {cmbPlanType.Text,-60}║
║ Height: {txtHeight.Text} cm {(60 - txtHeight.Text.Length),-57}║
║ Weight: {txtWeight.Text} kg {(60 - txtWeight.Text.Length),-57}║
║ {lblBMI,-63}║
║ {lblBMIStatus,-63}║
║ Expiry Date: {dtpExpiryDate.Value.ToShortDateString(),-51}║
╚══════════════════════════════════════════════════════════════════════╝
";
            MessageBox.Show(fitnessCard, "Fitness Card", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}