using System;
using System.Data;
using MySql.Data.MySqlClient;
using SmartGymManagementSystem.DL;

namespace SmartGymManagementSystem.BL
{
    public class Trainer
    {
        private DBConnection dbConnection;

        public Trainer()
        {
            dbConnection = new DBConnection();
        }

        // Get all active trainers
        public DataTable GetAllTrainers()
        {
            string query = "SELECT TrainerID, FullName, Specialization, Phone, Email, Experience, JoiningDate FROM Trainers WHERE Status = 'Active'";
            return dbConnection.ExecuteQuery(query);
        }

        // Get trainers with assigned members count
        public DataTable GetAllTrainersWithMembers()
        {
            string query = @"SELECT t.TrainerID, t.FullName, t.Specialization, t.Phone, t.Email, t.Experience, t.JoiningDate,
                            COUNT(m.MemberID) AS AssignedMembers 
                            FROM Trainers t 
                            LEFT JOIN Members m ON t.TrainerID = m.AssignedTrainerID 
                            WHERE t.Status = 'Active' 
                            GROUP BY t.TrainerID, t.FullName, t.Specialization, t.Phone, t.Email, t.Experience, t.JoiningDate";
            return dbConnection.ExecuteQuery(query);
        }

        // Get members assigned to a specific trainer
        public DataTable GetMembersByTrainer(int trainerID)
        {
            string query = "SELECT MemberID, FullName, Age, PlanType FROM Members " +
                          "WHERE AssignedTrainerID = @trainerID AND Status = 'Active'";

            MySqlParameter[] parameters = new MySqlParameter[] { new MySqlParameter("@trainerID", trainerID) };
            return dbConnection.ExecuteQuery(query, parameters);
        }

        // Add new trainer
        public bool AddTrainer(string fullName, string specialization, string phone,
                              string email, int experience, DateTime joiningDate)
        {
            string query = @"INSERT INTO Trainers (FullName, Specialization, Phone, Email, Experience, JoiningDate, Status) 
                            VALUES (@name, @spec, @phone, @email, @exp, @joinDate, 'Active')";

            MySqlParameter[] parameters = new MySqlParameter[]
            {
                new MySqlParameter("@name", fullName),
                new MySqlParameter("@spec", specialization),
                new MySqlParameter("@phone", phone),
                new MySqlParameter("@email", email),
                new MySqlParameter("@exp", experience),
                new MySqlParameter("@joinDate", joiningDate)
            };

            return dbConnection.ExecuteNonQuery(query, parameters) > 0;
        }

        // Update trainer
        public bool UpdateTrainer(int trainerID, string fullName, string specialization,
                                 string phone, string email, int experience)
        {
            string query = @"UPDATE Trainers SET FullName = @name, Specialization = @spec, 
                            Phone = @phone, Email = @email, Experience = @exp 
                            WHERE TrainerID = @trainerID";

            MySqlParameter[] parameters = new MySqlParameter[]
            {
                new MySqlParameter("@name", fullName),
                new MySqlParameter("@spec", specialization),
                new MySqlParameter("@phone", phone),
                new MySqlParameter("@email", email),
                new MySqlParameter("@exp", experience),
                new MySqlParameter("@trainerID", trainerID)
            };

            return dbConnection.ExecuteNonQuery(query, parameters) > 0;
        }

        // Delete trainer (soft delete - set inactive)
        public bool DeleteTrainer(int trainerID)
        {
            string query = "UPDATE Trainers SET Status = 'Inactive' WHERE TrainerID = @trainerID";
            MySqlParameter[] parameters = new MySqlParameter[] { new MySqlParameter("@trainerID", trainerID) };
            return dbConnection.ExecuteNonQuery(query, parameters) > 0;
        }

        // Get total active trainers
        public int GetTotalTrainers()
        {
            string query = "SELECT COUNT(*) FROM Trainers WHERE Status = 'Active'";
            object result = dbConnection.ExecuteScalar(query);
            return Convert.ToInt32(result);
        }

        // Get trainer by ID
        public DataTable GetTrainerByID(int trainerID)
        {
            string query = "SELECT * FROM Trainers WHERE TrainerID = @trainerID";
            MySqlParameter[] parameters = new MySqlParameter[] { new MySqlParameter("@trainerID", trainerID) };
            return dbConnection.ExecuteQuery(query, parameters);
        }
    }
}