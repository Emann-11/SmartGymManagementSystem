using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using SmartGymManagementSystem.BL;

namespace SmartGymManagementSystem.AdminForms
{
    public partial class TrainerForm : Form
    {
        private Trainer trainerLogic;
        private Member memberLogic;
        private DataTable allTrainers;
        private int currentTrainerID = 0;
        private bool isLoading = false;

        public TrainerForm()
        {
            InitializeComponent();
            trainerLogic = new Trainer();
            memberLogic = new Member();
            SetupForm();
            LoadTrainers();
            ClearFields();
        }

        private void SetupForm()
        {
            this.Text = "Trainer Management - Smart Gym System";
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Size = new Size(1200, 700);
            this.BackColor = Color.FromArgb(18, 18, 18);
        }

        private void LoadTrainers()
        {
            try
            {
                isLoading = true;
                allTrainers = trainerLogic.GetAllTrainersWithMembers();
                dgvTrainers.DataSource = allTrainers;

                dgvTrainers.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                dgvTrainers.BackgroundColor = Color.FromArgb(40, 40, 40);
                dgvTrainers.DefaultCellStyle.BackColor = Color.FromArgb(50, 50, 50);
                dgvTrainers.DefaultCellStyle.ForeColor = Color.White;
                dgvTrainers.ColumnHeadersDefaultCellStyle.BackColor = Color.Black;
                dgvTrainers.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
                dgvTrainers.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
                dgvTrainers.MultiSelect = false;

                dgvTrainers.ClearSelection();
                isLoading = false;
            }
            catch (Exception ex)
            {
                isLoading = false;
                MessageBox.Show($"Error loading trainers: {ex.Message}", "Error",
                              MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadAssignedMembers()
        {
            if (currentTrainerID > 0)
            {
                try
                {
                    DataTable members = trainerLogic.GetMembersByTrainer(currentTrainerID);
                    dgvAssignedMembers.DataSource = members;

                    if (dgvAssignedMembers.Columns.Count > 0)
                    {
                        dgvAssignedMembers.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                        dgvAssignedMembers.BackgroundColor = Color.FromArgb(40, 40, 40);
                        dgvAssignedMembers.DefaultCellStyle.BackColor = Color.FromArgb(50, 50, 50);
                        dgvAssignedMembers.DefaultCellStyle.ForeColor = Color.White;
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error loading assigned members: {ex.Message}", "Error",
                                  MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void ClearFields()
        {
            txtTrainerID.Clear();
            txtFullName.Clear();
            txtSpecialization.Clear();
            txtPhone.Clear();
            txtEmail.Clear();
            txtExperience.Clear();
            dtpJoiningDate.Value = DateTime.Now;
            currentTrainerID = 0;

            // Button states for ADD mode
            btnAdd.Enabled = true;
            btnUpdate.Enabled = false;
            btnDelete.Enabled = false;
            btnSave.Enabled = true;

            dgvAssignedMembers.DataSource = null;
            txtFullName.Focus();
        }

        private void dgvTrainers_SelectionChanged(object sender, EventArgs e)
        {
            if (isLoading) return;

            try
            {
                if (dgvTrainers.SelectedRows.Count > 0 && dgvTrainers.SelectedRows[0].Index >= 0)
                {
                    DataGridViewRow row = dgvTrainers.SelectedRows[0];

                    if (row.Cells["TrainerID"] != null && row.Cells["TrainerID"].Value != DBNull.Value)
                        currentTrainerID = Convert.ToInt32(row.Cells["TrainerID"].Value);

                    txtTrainerID.Text = currentTrainerID.ToString();
                    txtFullName.Text = row.Cells["FullName"]?.Value?.ToString() ?? "";
                    txtSpecialization.Text = row.Cells["Specialization"]?.Value?.ToString() ?? "";
                    txtPhone.Text = row.Cells["Phone"]?.Value?.ToString() ?? "";
                    txtEmail.Text = row.Cells["Email"]?.Value?.ToString() ?? "";
                    txtExperience.Text = row.Cells["Experience"]?.Value?.ToString() ?? "";

                    LoadAssignedMembers();

                    // Button states for UPDATE/DELETE mode
                    btnAdd.Enabled = false;
                    btnUpdate.Enabled = true;
                    btnDelete.Enabled = true;
                    btnSave.Enabled = false;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error selecting trainer: {ex.Message}", "Error",
                              MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            ClearFields();
            dgvTrainers.ClearSelection();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtFullName.Text))
                {
                    MessageBox.Show("Please enter full name!", "Validation",
                                  MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtFullName.Focus();
                    return;
                }

                if (string.IsNullOrWhiteSpace(txtPhone.Text))
                {
                    MessageBox.Show("Please enter phone number!", "Validation",
                                  MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtPhone.Focus();
                    return;
                }

                int experience = 0;
                if (!string.IsNullOrWhiteSpace(txtExperience.Text))
                {
                    int.TryParse(txtExperience.Text, out experience);
                }

                bool success;
                if (currentTrainerID == 0) // Add new trainer
                {
                    success = trainerLogic.AddTrainer(
                        txtFullName.Text.Trim(),
                        txtSpecialization.Text.Trim(),
                        txtPhone.Text.Trim(),
                        txtEmail.Text.Trim(),
                        experience,
                        dtpJoiningDate.Value
                    );

                    if (success)
                    {
                        MessageBox.Show("Trainer added successfully!", "Success",
                                      MessageBoxButtons.OK, MessageBoxIcon.Information);
                        LoadTrainers();
                        ClearFields();
                    }
                }
                else // Update existing trainer
                {
                    success = trainerLogic.UpdateTrainer(
                        currentTrainerID,
                        txtFullName.Text.Trim(),
                        txtSpecialization.Text.Trim(),
                        txtPhone.Text.Trim(),
                        txtEmail.Text.Trim(),
                        experience
                    );

                    if (success)
                    {
                        MessageBox.Show("Trainer updated successfully!", "Success",
                                      MessageBoxButtons.OK, MessageBoxIcon.Information);
                        LoadTrainers();
                        ClearFields();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error saving trainer: {ex.Message}", "Error",
                              MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ========== UPDATE BUTTON ==========
        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (currentTrainerID == 0)
            {
                MessageBox.Show("Please select a trainer to update!", "Information",
                              MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            try
            {
                if (string.IsNullOrWhiteSpace(txtFullName.Text))
                {
                    MessageBox.Show("Please enter full name!", "Validation",
                                  MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtFullName.Focus();
                    return;
                }

                if (string.IsNullOrWhiteSpace(txtPhone.Text))
                {
                    MessageBox.Show("Please enter phone number!", "Validation",
                                  MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtPhone.Focus();
                    return;
                }

                int experience = 0;
                if (!string.IsNullOrWhiteSpace(txtExperience.Text))
                {
                    int.TryParse(txtExperience.Text, out experience);
                }

                DialogResult confirm = MessageBox.Show($"Are you sure you want to update trainer '{txtFullName.Text}'?",
                                        "Confirm Update", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (confirm == DialogResult.Yes)
                {
                    bool success = trainerLogic.UpdateTrainer(
                        currentTrainerID,
                        txtFullName.Text.Trim(),
                        txtSpecialization.Text.Trim(),
                        txtPhone.Text.Trim(),
                        txtEmail.Text.Trim(),
                        experience
                    );

                    if (success)
                    {
                        MessageBox.Show("Trainer updated successfully in database!", "Success",
                                      MessageBoxButtons.OK, MessageBoxIcon.Information);
                        LoadTrainers();
                        ClearFields();
                    }
                    else
                    {
                        MessageBox.Show("Failed to update trainer!", "Error",
                                      MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error updating trainer: {ex.Message}", "Error",
                              MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ========== DELETE BUTTON ==========
        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (currentTrainerID == 0)
            {
                MessageBox.Show("Please select a trainer to delete!", "Information",
                              MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            DialogResult result = MessageBox.Show($"Are you sure you want to delete '{txtFullName.Text}'?\n\nThis action cannot be undone!",
                                  "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

            if (result == DialogResult.Yes)
            {
                try
                {
                    bool success = trainerLogic.DeleteTrainer(currentTrainerID);

                    if (success)
                    {
                        MessageBox.Show("Trainer deleted successfully from database!", "Success",
                                      MessageBoxButtons.OK, MessageBoxIcon.Information);
                        LoadTrainers();
                        ClearFields();
                    }
                    else
                    {
                        MessageBox.Show("Failed to delete trainer!", "Error",
                                      MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error deleting trainer: {ex.Message}", "Error",
                                  MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadTrainers();
            ClearFields();
            dgvTrainers.ClearSelection();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}