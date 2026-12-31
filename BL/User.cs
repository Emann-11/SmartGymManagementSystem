using System;
using System.Data;
using MySql.Data.MySqlClient;
using SmartGymManagementSystem.DL;

namespace SmartGymManagementSystem.BL
{
    public class User
    {
        private DBConnection dbConnection;

        public User()
        {
            dbConnection = new DBConnection();
        }

        // Authenticate user (Admin or Member)
        public DataTable AuthenticateUser(string username, string password)
        {
            string query = @"SELECT u.UserID, u.Username, u.UserRole, m.MemberID, m.FullName 
                            FROM Users u 
                            LEFT JOIN Members m ON u.MemberID = m.MemberID 
                            WHERE u.Username = @username AND u.Password = @password";

            MySqlParameter[] parameters = new MySqlParameter[]
            {
                new MySqlParameter("@username", username),
                new MySqlParameter("@password", password)
            };

            return dbConnection.ExecuteQuery(query, parameters);
        }

        // Check if username exists
        public bool UsernameExists(string username)
        {
            string query = "SELECT COUNT(*) FROM Users WHERE Username = @username";
            MySqlParameter[] parameters = new MySqlParameter[] { new MySqlParameter("@username", username) };
            object result = dbConnection.ExecuteScalar(query, parameters);
            return Convert.ToInt32(result) > 0;
        }
    }
}