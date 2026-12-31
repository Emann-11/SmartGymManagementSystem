using System;
using System.Data;
using MySql.Data.MySqlClient;
using SmartGymManagementSystem.DL;

namespace SmartGymManagementSystem.BL
{
    public class Member
    {
        private DBConnection dbConnection;

        public Member()
        {
            dbConnection = new DBConnection();
        }

        // Get all members
        public DataTable GetAllMembers()
        {
            string query = @"SELECT m.MemberID, m.FullName, m.Age, m.Phone, m.PlanType, 
                            t.FullName AS TrainerName, m.RegistrationDate, m.ExpiryDate, 
                            m.Height, m.Weight, m.Status 
                            FROM Members m 
                            LEFT JOIN Trainers t ON m.AssignedTrainerID = t.TrainerID";
            return dbConnection.ExecuteQuery(query);
        }

        // Add new member
        public bool AddMember(string fullName, int age, string phone, string planType,
                             int? trainerID, DateTime regDate, DateTime expiryDate,
                             decimal height, decimal weight)
        {
            string query = @"INSERT INTO Members (FullName, Age, Phone, PlanType, 
                            AssignedTrainerID, RegistrationDate, ExpiryDate, Height, Weight, Status) 
                            VALUES (@name, @age, @phone, @plan, @trainer, @regDate, @expDate, @height, @weight, 'Active')";

            MySqlParameter[] parameters = new MySqlParameter[]
            {
                new MySqlParameter("@name", fullName),
                new MySqlParameter("@age", age),
                new MySqlParameter("@phone", phone),
                new MySqlParameter("@plan", planType),
                new MySqlParameter("@trainer", trainerID ?? (object)DBNull.Value),
                new MySqlParameter("@regDate", regDate),
                new MySqlParameter("@expDate", expiryDate),
                new MySqlParameter("@height", height),
                new MySqlParameter("@weight", weight)
            };

            return dbConnection.ExecuteNonQuery(query, parameters) > 0;
        }

        // Update member
        public bool UpdateMember(int memberID, string fullName, int age, string phone,
                                string planType, int? trainerID, DateTime expiryDate,
                                decimal height, decimal weight)
        {
            string query = @"UPDATE Members SET FullName = @name, Age = @age, Phone = @phone, 
                            PlanType = @plan, AssignedTrainerID = @trainer, ExpiryDate = @expDate, 
                            Height = @height, Weight = @weight WHERE MemberID = @memberID";

            MySqlParameter[] parameters = new MySqlParameter[]
            {
                new MySqlParameter("@name", fullName),
                new MySqlParameter("@age", age),
                new MySqlParameter("@phone", phone),
                new MySqlParameter("@plan", planType),
                new MySqlParameter("@trainer", trainerID ?? (object)DBNull.Value),
                new MySqlParameter("@expDate", expiryDate),
                new MySqlParameter("@height", height),
                new MySqlParameter("@weight", weight),
                new MySqlParameter("@memberID", memberID)
            };

            return dbConnection.ExecuteNonQuery(query, parameters) > 0;
        }

        // Delete member
        public bool DeleteMember(int memberID)
        {
            string query = "DELETE FROM Members WHERE MemberID = @memberID";
            MySqlParameter[] parameters = new MySqlParameter[] { new MySqlParameter("@memberID", memberID) };
            return dbConnection.ExecuteNonQuery(query, parameters) > 0;
        }

        // Search members
        public DataTable SearchMembers(string searchTerm)
        {
            string query = @"SELECT m.MemberID, m.FullName, m.Age, m.Phone, m.PlanType, 
                            t.FullName AS TrainerName, m.RegistrationDate, m.ExpiryDate, 
                            m.Height, m.Weight, m.Status 
                            FROM Members m 
                            LEFT JOIN Trainers t ON m.AssignedTrainerID = t.TrainerID 
                            WHERE m.FullName LIKE @search OR m.Phone LIKE @search";

            MySqlParameter[] parameters = new MySqlParameter[] { new MySqlParameter("@search", "%" + searchTerm + "%") };
            return dbConnection.ExecuteQuery(query, parameters);
        }

        // Calculate BMI
        public decimal CalculateBMI(decimal weight, decimal height)
        {
            if (height <= 0) return 0;
            decimal heightInMeters = height / 100;
            return weight / (heightInMeters * heightInMeters);
        }

        // Get BMI Status
        public string GetBMIStatus(decimal bmi)
        {
            if (bmi < 18.5m) return "Underweight";
            else if (bmi < 25m) return "Normal";
            else if (bmi < 30m) return "Overweight";
            else return "Obese";
        }

        // Get total active members
        public int GetTotalActiveMembers()
        {
            string query = "SELECT COUNT(*) FROM Members WHERE Status = 'Active'";
            object result = dbConnection.ExecuteScalar(query);
            return Convert.ToInt32(result);
        }

        // Get expiring members (Fixed DATEDIFF issue)
        public DataTable GetExpiringMembers()
        {
            string query = @"SELECT MemberID, FullName, ExpiryDate, Phone 
                            FROM Members 
                            WHERE Status = 'Active' AND ExpiryDate <= DATE_ADD(CURDATE(), INTERVAL 30 DAY)
                            ORDER BY ExpiryDate ASC";
            return dbConnection.ExecuteQuery(query);
        }

        // Get members for combo box
        public DataTable GetMembersForComboBox()
        {
            string query = "SELECT MemberID, FullName FROM Members WHERE Status = 'Active' ORDER BY FullName";
            return dbConnection.ExecuteQuery(query);
        }
    }
}