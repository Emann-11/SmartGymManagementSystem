using System;
using System.Data;
using System.Windows.Forms;
using SmartGymManagementSystem.BL;
using SmartGymManagementSystem.AdminForms;   // ADD THIS
using SmartGymManagementSystem.MemberForms;  // ADD THIS

namespace SmartGymManagementSystem
{
    public partial class LoginForm : Form
    {
        private User userLogic;

        public LoginForm()
        {
            InitializeComponent();
            userLogic = new User();
            SetupForm();
        }

        private void SetupForm()
        {
            this.Text = "Smart Gym Management System - Login";
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            try
            {
                string username = txtUsername.Text.Trim();
                string password = txtPassword.Text;

                if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
                {
                    MessageBox.Show("Please enter username and password!", "Validation Error",
                                  MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                DataTable result = userLogic.AuthenticateUser(username, password);

                if (result.Rows.Count > 0)
                {
                    string userRole = result.Rows[0]["UserRole"].ToString();
                    string userName = result.Rows[0]["Username"].ToString();

                    MessageBox.Show($"Welcome {userName}!", "Login Successful",
                                  MessageBoxButtons.OK, MessageBoxIcon.Information);

                    if (userRole == "Admin")
                    {
                        DashboardForm dashboard = new DashboardForm(userRole, userName);
                        dashboard.Show();
                    }
                    else
                    {
                        int memberID = result.Rows[0]["MemberID"] != DBNull.Value ? Convert.ToInt32(result.Rows[0]["MemberID"]) : 0;
                        MemberDashboardForm memberDashboard = new MemberDashboardForm(memberID, userName);
                        memberDashboard.Show();
                    }
                    this.Hide();
                }
                else
                {
                    MessageBox.Show("Invalid username or password!", "Login Failed",
                                  MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}", "Database Error",
                              MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void txtPassword_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == (char)Keys.Enter)
            {
                btnLogin_Click(sender, null);
            }
        }
    }
}