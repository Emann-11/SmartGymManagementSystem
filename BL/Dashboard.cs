using System;
using System.Data;
using SmartGymManagementSystem.DL;

namespace SmartGymManagementSystem.BL
{
    public class Dashboard
    {
        private DBConnection dbConnection;
        private Member memberLogic;
        private Trainer trainerLogic;
        private BillingManager billingLogic;

        public Dashboard()
        {
            dbConnection = new DBConnection();
            memberLogic = new Member();
            trainerLogic = new Trainer();
            billingLogic = new BillingManager();
        }

        // Get all dashboard statistics
        public DataTable GetDashboardStats()
        {
            DataTable stats = new DataTable();
            stats.Columns.Add("Metric");
            stats.Columns.Add("Value");

            stats.Rows.Add("Active Members", memberLogic.GetTotalActiveMembers());
            stats.Rows.Add("Total Trainers", trainerLogic.GetTotalTrainers());

            DateTime now = DateTime.Now;
            stats.Rows.Add("Monthly Revenue", billingLogic.GetTotalMonthlyRevenue(now.Month, now.Year).ToString("C"));

            stats.Rows.Add("Expiring Soon", memberLogic.GetExpiringMembers().Rows.Count);

            return stats;
        }

        // Get expiring members
        public DataTable GetExpiringMembers()
        {
            return memberLogic.GetExpiringMembers();
        }

        // Get total active members
        public int GetTotalActiveMembers()
        {
            return memberLogic.GetTotalActiveMembers();
        }

        // Get total trainers
        public int GetTotalTrainers()
        {
            return trainerLogic.GetTotalTrainers();
        }

        // Get monthly revenue
        public decimal GetMonthlyRevenue(int month, int year)
        {
            return billingLogic.GetTotalMonthlyRevenue(month, year);
        }
    }
}