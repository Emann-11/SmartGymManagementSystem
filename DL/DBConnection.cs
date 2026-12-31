using System;
using System.Data;
using MySql.Data.MySqlClient;

namespace SmartGymManagementSystem.DL
{
    public class DBConnection
    {
        private string connectionString = "Server=localhost;Database=GymManagementDB;Uid=root;Pwd=;Port=3306;";
        private MySqlConnection connection;

        public DBConnection()
        {
            connection = new MySqlConnection(connectionString);
        }

        public DataTable ExecuteQuery(string query, MySqlParameter[] parameters = null)
        {
            DataTable dt = new DataTable();
            try
            {
                connection.Open();
                MySqlCommand cmd = new MySqlCommand(query, connection);
                if (parameters != null)
                    cmd.Parameters.AddRange(parameters);
                MySqlDataAdapter adapter = new MySqlDataAdapter(cmd);
                adapter.Fill(dt);
            }
            catch (Exception ex)
            {
                throw new Exception("Database Error: " + ex.Message);
            }
            finally
            {
                connection.Close();
            }
            return dt;
        }

        public int ExecuteNonQuery(string query, MySqlParameter[] parameters = null)
        {
            int rowsAffected = 0;
            try
            {
                connection.Open();
                MySqlCommand cmd = new MySqlCommand(query, connection);
                if (parameters != null)
                    cmd.Parameters.AddRange(parameters);
                rowsAffected = cmd.ExecuteNonQuery();
            }
            catch (Exception ex)
            {
                throw new Exception("Database Error: " + ex.Message);
            }
            finally
            {
                connection.Close();
            }
            return rowsAffected;
        }

        public object ExecuteScalar(string query, MySqlParameter[] parameters = null)
        {
            object result = null;
            try
            {
                connection.Open();
                MySqlCommand cmd = new MySqlCommand(query, connection);
                if (parameters != null)
                    cmd.Parameters.AddRange(parameters);
                result = cmd.ExecuteScalar();
            }
            catch (Exception ex)
            {
                throw new Exception("Database Error: " + ex.Message);
            }
            finally
            {
                connection.Close();
            }
            return result;
        }
    }
}