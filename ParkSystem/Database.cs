using MySql.Data.MySqlClient;
using System;
using System.Windows.Forms;

public class Database
{
    private MySqlConnection connection;
    private string server = "localhost";
    private string database = "AmusementPark";
    private string username = "root";
    private string password = "";

    public Database()
    {
        string connectionString = $"Server={server};Database={database};User ID={username};Password={password};";
        connection = new MySqlConnection(connectionString);
    }

    public void OpenConnection()
    {
        if (connection.State == System.Data.ConnectionState.Closed)
        {
            connection.Open();
        }
    }

    public void CloseConnection()
    {
        if (connection.State == System.Data.ConnectionState.Open)
        {
            connection.Close();
        }
    }

    public MySqlConnection GetConnection()
    {
        return connection;
    }

    public void RegisterVisitor(string name, string email, string phoneNumber, decimal balance)
    {
        try
        {
            OpenConnection();

            string query = "INSERT INTO Visitors (Name, Email, PhoneNumber, Balance) VALUES (@name, @email, @phoneNumber, @balance)";
            using (MySqlCommand cmd = new MySqlCommand(query, connection))
            {
                cmd.Parameters.AddWithValue("@name", name);
                cmd.Parameters.AddWithValue("@email", email);
                cmd.Parameters.AddWithValue("@phoneNumber", phoneNumber);
                cmd.Parameters.AddWithValue("@balance", balance);

                cmd.ExecuteNonQuery();
            }

            MessageBox.Show("تم تسجيل الزائر بنجاح!");
        }
        catch (Exception ex)
        {
            MessageBox.Show("حدث خطأ أثناء تسجيل الزائر: " + ex.Message);
        }
        finally
        {
            CloseConnection();
        }
    }

    public void RegisterChild(string childName, int age, string guardianName, string guardianPhone, string guardianRelationship, decimal balance)
    {
        try
        {
            OpenConnection();

            string query = "INSERT INTO Children (ChildName, Age, GuardianName, GuardianPhone, GuardianRelationship, Balance) VALUES (@childName, @age, @guardianName, @guardianPhone, @guardianRelationship, @balance)";
            using (MySqlCommand cmd = new MySqlCommand(query, connection))
            {
                cmd.Parameters.AddWithValue("@childName", childName);
                cmd.Parameters.AddWithValue("@age", age);
                cmd.Parameters.AddWithValue("@guardianName", guardianName);
                cmd.Parameters.AddWithValue("@guardianPhone", guardianPhone);
                cmd.Parameters.AddWithValue("@guardianRelationship", guardianRelationship);
                cmd.Parameters.AddWithValue("@balance", balance);

                cmd.ExecuteNonQuery();
            }

            MessageBox.Show("تم تسجيل الطفل بنجاح!");
        }
        catch (Exception ex)
        {
            MessageBox.Show("حدث خطأ أثناء تسجيل الطفل: " + ex.Message);
        }
        finally
        {
            CloseConnection();
        }
    }

    public void ChargeBalance(int visitorID, decimal amount)
    {
        try
        {
            OpenConnection();

            string query = "UPDATE Visitors SET Balance = Balance + @amount WHERE VisitorID = @visitorID";
            using (MySqlCommand cmd = new MySqlCommand(query, connection))
            {
                cmd.Parameters.AddWithValue("@amount", amount);
                cmd.Parameters.AddWithValue("@visitorID", visitorID);

                cmd.ExecuteNonQuery();
            }

            MessageBox.Show("تم شحن الرصيد بنجاح!");
        }
        catch (Exception ex)
        {
            MessageBox.Show("حدث خطأ أثناء شحن الرصيد: " + ex.Message);
        }
        finally
        {
            CloseConnection();
        }
    }

    public void PurchaseTicket(int visitorID, int rideID, decimal cost)
    {
        try
        {
            OpenConnection();

            // التحقق من الرصيد
            string balanceQuery = "SELECT Balance FROM Visitors WHERE VisitorID = @visitorID";
            using (MySqlCommand balanceCmd = new MySqlCommand(balanceQuery, connection))
            {
                balanceCmd.Parameters.AddWithValue("@visitorID", visitorID);
                decimal balance = Convert.ToDecimal(balanceCmd.ExecuteScalar());

                if (balance < cost)
                {
                    MessageBox.Show("الرصيد غير كافي!");
                    return;
                }
            }

            // خصم التكلفة من الرصيد
            string updateQuery = "UPDATE Visitors SET Balance = Balance - @cost WHERE VisitorID = @visitorID";
            using (MySqlCommand updateCmd = new MySqlCommand(updateQuery, connection))
            {
                updateCmd.Parameters.AddWithValue("@cost", cost);
                updateCmd.Parameters.AddWithValue("@visitorID", visitorID);
                updateCmd.ExecuteNonQuery();
            }

            // تسجيل التذكرة
            string ticketQuery = "INSERT INTO Tickets (VisitorID, RideID, PurchaseDate, Status, Cost) VALUES (@visitorID, @rideID, NOW(), 'صالحة', @cost)";
            using (MySqlCommand ticketCmd = new MySqlCommand(ticketQuery, connection))
            {
                ticketCmd.Parameters.AddWithValue("@visitorID", visitorID);
                ticketCmd.Parameters.AddWithValue("@rideID", rideID);
                ticketCmd.Parameters.AddWithValue("@cost", cost);
                ticketCmd.ExecuteNonQuery();
            }

            MessageBox.Show("تم شراء التذكرة بنجاح!");
        }
        catch (Exception ex)
        {
            MessageBox.Show("حدث خطأ أثناء شراء التذكرة: " + ex.Message);
        }
        finally
        {
            CloseConnection();
        }
    }
}