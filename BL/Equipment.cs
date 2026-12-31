using System;
using System.Data;
using MySql.Data.MySqlClient;
using SmartGymManagementSystem.DL;

namespace SmartGymManagementSystem.BL
{
    public class EquipmentManager
    {
        private DBConnection dbConnection;

        public EquipmentManager()
        {
            dbConnection = new DBConnection();
        }

        public DataTable GetAllEquipment()
        {
            string query = "SELECT * FROM Equipment ORDER BY EquipmentID";
            return dbConnection.ExecuteQuery(query);
        }

        public bool AddEquipment(string machineName, string category, DateTime purchaseDate,
                                DateTime lastServiceDate, DateTime nextServiceDate, string status)
        {
            string query = @"INSERT INTO Equipment (MachineName, Category, PurchaseDate, 
                            LastServiceDate, NextServiceDate, OperationalStatus) 
                            VALUES (@name, @cat, @purchaseDate, @lastService, @nextService, @status)";

            MySqlParameter[] parameters = new MySqlParameter[]
            {
                new MySqlParameter("@name", machineName),
                new MySqlParameter("@cat", category),
                new MySqlParameter("@purchaseDate", purchaseDate),
                new MySqlParameter("@lastService", lastServiceDate),
                new MySqlParameter("@nextService", nextServiceDate),
                new MySqlParameter("@status", status)
            };

            return dbConnection.ExecuteNonQuery(query, parameters) > 0;
        }

        public bool UpdateEquipment(int equipmentID, string machineName, string category,
                                   DateTime lastServiceDate, DateTime nextServiceDate, string status)
        {
            string query = @"UPDATE Equipment SET MachineName = @name, Category = @cat, 
                            LastServiceDate = @lastService, NextServiceDate = @nextService, 
                            OperationalStatus = @status WHERE EquipmentID = @equipmentID";

            MySqlParameter[] parameters = new MySqlParameter[]
            {
                new MySqlParameter("@name", machineName),
                new MySqlParameter("@cat", category),
                new MySqlParameter("@lastService", lastServiceDate),
                new MySqlParameter("@nextService", nextServiceDate),
                new MySqlParameter("@status", status),
                new MySqlParameter("@equipmentID", equipmentID)
            };

            return dbConnection.ExecuteNonQuery(query, parameters) > 0;
        }

        public bool DeleteEquipment(int equipmentID)
        {
            string query = "DELETE FROM Equipment WHERE EquipmentID = @equipmentID";
            MySqlParameter[] parameters = new MySqlParameter[] { new MySqlParameter("@equipmentID", equipmentID) };
            return dbConnection.ExecuteNonQuery(query, parameters) > 0;
        }

        public int GetMonthsSinceLastService(DateTime lastServiceDate)
        {
            DateTime today = DateTime.Today;
            int months = ((today.Year - lastServiceDate.Year) * 12) + today.Month - lastServiceDate.Month;
            return months;
        }

        public bool NeedsService(DateTime lastServiceDate)
        {
            return GetMonthsSinceLastService(lastServiceDate) >= 6;
        }
    }
}