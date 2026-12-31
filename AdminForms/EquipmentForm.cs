using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using SmartGymManagementSystem.BL;

namespace SmartGymManagementSystem.AdminForms
{
    public partial class EquipmentForm : Form
    {
        private EquipmentManager equipmentLogic;
        private DataTable allEquipment;
        private int currentEquipmentID = 0;
        private bool isLoading = false;

        public EquipmentForm()
        {
            InitializeComponent();
            equipmentLogic = new EquipmentManager();
            SetupForm();
            LoadEquipment();
            ClearFields();
        }

        private void SetupForm()
        {
            this.Text = "Equipment Management - Smart Gym System";
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Size = new Size(1200, 700);
            this.BackColor = Color.FromArgb(18, 18, 18);
        }

        private void LoadEquipment()
        {
            try
            {
                isLoading = true;
                allEquipment = equipmentLogic.GetAllEquipment();
                dgvEquipment.DataSource = allEquipment;

                dgvEquipment.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                dgvEquipment.BackgroundColor = Color.FromArgb(40, 40, 40);
                dgvEquipment.DefaultCellStyle.BackColor = Color.FromArgb(50, 50, 50);
                dgvEquipment.DefaultCellStyle.ForeColor = Color.White;
                dgvEquipment.ColumnHeadersDefaultCellStyle.BackColor = Color.Black;
                dgvEquipment.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
                dgvEquipment.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
                dgvEquipment.MultiSelect = false;

                dgvEquipment.ClearSelection();
                isLoading = false;

                // Highlight equipment that needs service (6+ months)
                foreach (DataGridViewRow row in dgvEquipment.Rows)
                {
                    if (row.Cells["LastServiceDate"].Value != DBNull.Value)
                    {
                        DateTime lastService = Convert.ToDateTime(row.Cells["LastServiceDate"].Value);
                        if (equipmentLogic.NeedsService(lastService))
                        {
                            row.DefaultCellStyle.BackColor = Color.Red;
                            row.DefaultCellStyle.ForeColor = Color.White;
                        }
                        else if (equipmentLogic.GetMonthsSinceLastService(lastService) >= 5)
                        {
                            row.DefaultCellStyle.BackColor = Color.Orange;
                        }
                    }

                    if (row.Cells["OperationalStatus"].Value != null)
                    {
                        string status = row.Cells["OperationalStatus"].Value.ToString();
                        if (status == "Broken")
                        {
                            row.DefaultCellStyle.BackColor = Color.DarkRed;
                        }
                        else if (status == "Maintenance")
                        {
                            row.DefaultCellStyle.BackColor = Color.FromArgb(180, 100, 0);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                isLoading = false;
                MessageBox.Show($"Error loading equipment: {ex.Message}", "Error",
                              MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ClearFields()
        {
            txtEquipmentID.Clear();
            txtMachineName.Clear();
            txtCategory.Clear();
            dtpPurchaseDate.Value = DateTime.Now;
            dtpLastServiceDate.Value = DateTime.Now;
            dtpNextServiceDate.Value = DateTime.Now.AddMonths(6);
            cmbStatus.SelectedIndex = -1;
            currentEquipmentID = 0;

            // Button states for ADD mode
            btnAdd.Enabled = true;
            btnUpdate.Enabled = false;
            btnDelete.Enabled = false;
            btnSave.Enabled = true;

            txtMachineName.Focus();
        }

        private void UpdateNextServiceDate()
        {
            dtpNextServiceDate.Value = dtpLastServiceDate.Value.AddMonths(6);
        }

        private void dgvEquipment_SelectionChanged(object sender, EventArgs e)
        {
            if (isLoading) return;

            if (dgvEquipment.SelectedRows.Count > 0 && dgvEquipment.SelectedRows[0].Index >= 0)
            {
                DataGridViewRow row = dgvEquipment.SelectedRows[0];

                if (row.Cells["EquipmentID"].Value != null)
                {
                    currentEquipmentID = Convert.ToInt32(row.Cells["EquipmentID"].Value);
                    txtEquipmentID.Text = currentEquipmentID.ToString();
                    txtMachineName.Text = row.Cells["MachineName"]?.Value?.ToString() ?? "";
                    txtCategory.Text = row.Cells["Category"]?.Value?.ToString() ?? "";
                    dtpPurchaseDate.Value = Convert.ToDateTime(row.Cells["PurchaseDate"].Value);
                    dtpLastServiceDate.Value = Convert.ToDateTime(row.Cells["LastServiceDate"].Value);
                    dtpNextServiceDate.Value = Convert.ToDateTime(row.Cells["NextServiceDate"].Value);

                    if (row.Cells["OperationalStatus"].Value != null)
                        cmbStatus.Text = row.Cells["OperationalStatus"].Value.ToString();

                    // Button states for UPDATE/DELETE mode
                    btnAdd.Enabled = false;
                    btnUpdate.Enabled = true;
                    btnDelete.Enabled = true;
                    btnSave.Enabled = false;
                }
            }
        }

        private void dtpLastServiceDate_ValueChanged(object sender, EventArgs e)
        {
            UpdateNextServiceDate();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            ClearFields();
            dgvEquipment.ClearSelection();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtMachineName.Text))
                {
                    MessageBox.Show("Please enter machine name!", "Validation",
                                  MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtMachineName.Focus();
                    return;
                }

                if (cmbStatus.SelectedIndex == -1)
                {
                    MessageBox.Show("Please select operational status!", "Validation",
                                  MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                bool success;
                if (currentEquipmentID == 0) // Add new equipment
                {
                    success = equipmentLogic.AddEquipment(
                        txtMachineName.Text.Trim(), txtCategory.Text.Trim(),
                        dtpPurchaseDate.Value, dtpLastServiceDate.Value,
                        dtpNextServiceDate.Value, cmbStatus.Text
                    );

                    if (success)
                    {
                        MessageBox.Show("Equipment added successfully!", "Success",
                                      MessageBoxButtons.OK, MessageBoxIcon.Information);
                        LoadEquipment();
                        ClearFields();
                    }
                }
                else // Update existing equipment
                {
                    success = equipmentLogic.UpdateEquipment(
                        currentEquipmentID, txtMachineName.Text.Trim(), txtCategory.Text.Trim(),
                        dtpLastServiceDate.Value, dtpNextServiceDate.Value, cmbStatus.Text
                    );

                    if (success)
                    {
                        MessageBox.Show("Equipment updated successfully!", "Success",
                                      MessageBoxButtons.OK, MessageBoxIcon.Information);
                        LoadEquipment();
                        ClearFields();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error saving equipment: {ex.Message}", "Error",
                              MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ========== UPDATE BUTTON ==========
        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (currentEquipmentID == 0)
            {
                MessageBox.Show("Please select equipment to update!", "Information",
                              MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            try
            {
                if (string.IsNullOrWhiteSpace(txtMachineName.Text))
                {
                    MessageBox.Show("Please enter machine name!", "Validation",
                                  MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtMachineName.Focus();
                    return;
                }

                if (cmbStatus.SelectedIndex == -1)
                {
                    MessageBox.Show("Please select operational status!", "Validation",
                                  MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                DialogResult confirm = MessageBox.Show($"Are you sure you want to update equipment '{txtMachineName.Text}'?",
                                        "Confirm Update", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (confirm == DialogResult.Yes)
                {
                    bool success = equipmentLogic.UpdateEquipment(
                        currentEquipmentID, txtMachineName.Text.Trim(), txtCategory.Text.Trim(),
                        dtpLastServiceDate.Value, dtpNextServiceDate.Value, cmbStatus.Text
                    );

                    if (success)
                    {
                        MessageBox.Show("Equipment updated successfully in database!", "Success",
                                      MessageBoxButtons.OK, MessageBoxIcon.Information);
                        LoadEquipment();
                        ClearFields();
                    }
                    else
                    {
                        MessageBox.Show("Failed to update equipment!", "Error",
                                      MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error updating equipment: {ex.Message}", "Error",
                              MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ========== DELETE BUTTON ==========
        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (currentEquipmentID == 0)
            {
                MessageBox.Show("Please select equipment to delete!", "Information",
                              MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            DialogResult result = MessageBox.Show($"Are you sure you want to delete '{txtMachineName.Text}'?\n\nThis action cannot be undone!",
                                  "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

            if (result == DialogResult.Yes)
            {
                try
                {
                    bool success = equipmentLogic.DeleteEquipment(currentEquipmentID);

                    if (success)
                    {
                        MessageBox.Show("Equipment deleted successfully from database!", "Success",
                                      MessageBoxButtons.OK, MessageBoxIcon.Information);
                        LoadEquipment();
                        ClearFields();
                    }
                    else
                    {
                        MessageBox.Show("Failed to delete equipment!", "Error",
                                      MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error deleting equipment: {ex.Message}", "Error",
                                  MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadEquipment();
            ClearFields();
            dgvEquipment.ClearSelection();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}