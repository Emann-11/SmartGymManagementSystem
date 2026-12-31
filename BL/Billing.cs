using System;
using System.Data;
using System.IO;
using MySql.Data.MySqlClient;
using SmartGymManagementSystem.DL;

namespace SmartGymManagementSystem.BL
{
    public class BillingManager
    {
        private DBConnection dbConnection;

        public BillingManager()
        {
            dbConnection = new DBConnection();
        }

        // Get all billing records
        public DataTable GetAllBillingRecords()
        {
            string query = @"SELECT b.BillID, b.BillNumber, m.FullName AS MemberName, 
                            b.Amount, b.PaymentDate, b.PlanDuration, b.PaymentMethod, b.TransactionID 
                            FROM Billing b 
                            INNER JOIN Members m ON b.MemberID = m.MemberID 
                            ORDER BY b.PaymentDate DESC";
            return dbConnection.ExecuteQuery(query);
        }

        // Generate new bill
        public bool GenerateBill(string billNumber, int memberID, decimal amount,
                                DateTime paymentDate, int planDuration, string paymentMethod,
                                string transactionID)
        {
            string query = @"INSERT INTO Billing (BillNumber, MemberID, Amount, PaymentDate, 
                            PlanDuration, PaymentMethod, TransactionID) 
                            VALUES (@billNo, @memberID, @amount, @payDate, @duration, @method, @transID)";

            MySqlParameter[] parameters = new MySqlParameter[]
            {
                new MySqlParameter("@billNo", billNumber),
                new MySqlParameter("@memberID", memberID),
                new MySqlParameter("@amount", amount),
                new MySqlParameter("@payDate", paymentDate),
                new MySqlParameter("@duration", planDuration),
                new MySqlParameter("@method", paymentMethod),
                new MySqlParameter("@transID", transactionID)
            };

            return dbConnection.ExecuteNonQuery(query, parameters) > 0;
        }

        // Get total monthly revenue
        public decimal GetTotalMonthlyRevenue(int month, int year)
        {
            string query = "SELECT SUM(Amount) FROM Billing " +
                          "WHERE MONTH(PaymentDate) = @month AND YEAR(PaymentDate) = @year";

            MySqlParameter[] parameters = new MySqlParameter[]
            {
                new MySqlParameter("@month", month),
                new MySqlParameter("@year", year)
            };

            object result = dbConnection.ExecuteScalar(query, parameters);
            return result != DBNull.Value ? Convert.ToDecimal(result) : 0;
        }

        // Generate unique bill number
        public string GenerateBillNumber()
        {
            string query = "SELECT MAX(BillNumber) FROM Billing";
            object result = dbConnection.ExecuteScalar(query);
            string lastBill = result != DBNull.Value ? result.ToString() : "BILL-0";
            int lastNumber = int.Parse(lastBill.Split('-')[1]);
            int newNumber = lastNumber + 1;
            return "BILL-" + newNumber.ToString("D4");
        }

        // Export receipt to text file
        public bool ExportReceiptToText(string billNumber, string memberName, decimal amount,
                                        DateTime paymentDate, int planDuration, string paymentMethod,
                                        string savePath)
        {
            try
            {
                string receiptContent = @"
╔══════════════════════════════════════════════════════════╗
║              SMART GYM MANAGEMENT SYSTEM                ║
║                   PAYMENT RECEIPT                       ║
╠══════════════════════════════════════════════════════════╣
║ Bill Number: " + billNumber.PadRight(40) + @"║
║ Member Name: " + memberName.PadRight(40) + @"║
║ Amount: Rs. " + amount.ToString().PadRight(37) + @"║
║ Payment Date: " + paymentDate.ToShortDateString().PadRight(36) + @"║
║ Plan Duration: " + planDuration + " months".PadRight(34) + @"║
║ Payment Method: " + paymentMethod.PadRight(33) + @"║
╠══════════════════════════════════════════════════════════╣
║                   THANK YOU FOR CHOOSING US!             ║
║              Stay Healthy, Stay Strong!                 ║
╚══════════════════════════════════════════════════════════╝
";
                File.WriteAllText(savePath, receiptContent);
                return true;
            }
            catch
            {
                return false;
            }
        }
    }
}