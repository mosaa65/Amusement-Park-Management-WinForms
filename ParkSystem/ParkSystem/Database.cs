using Microsoft.Data.SqlClient;
using MySql.Data.MySqlClient;
using System;
using System.Data;
using System.Data.Common;
using System.Transactions;
using System.Windows.Forms;
using static System.ComponentModel.Design.ObjectSelectorEditor;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.ListView;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.StartPanel;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.TrackBar;

public class Database
{
    private MySqlConnection connection;
    private string server = "localhost";
    private string database = "amusementpark"; // تم تعديل الاسم ليتوافق مع الصورة
    private string username = "root";
    private string password = "";

    public Database()
    {
        string connectionString = $"Server={server};Database={database};User ID={username};Password={password};";
        connection = new MySqlConnection(connectionString);

        //try
        //{
        //    OpenConnection();
        //    MessageBox.Show("تم الاتصال بقاعدة البيانات بنجاح!");
        //    CloseConnection();
        //}
        //catch (Exception ex)
        //{
        //    MessageBox.Show("فشل الاتصال بقاعدة البيانات: " + ex.Message);
        //}
    }

    public void OpenConnection()
    {
        if (connection.State == System.Data.ConnectionState.Closed)
        {
            try
            {
                connection.Open();
            }
            catch (Exception ex)
            {
                MessageBox.Show("فشل في فتح الاتصال بقاعدة البيانات: " + ex.Message);
            }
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

    public DataTable GetAllRides()
    {
        DataTable dt = new DataTable();
        try
        {
            OpenConnection();

            string query = "SELECT RideID, RideName, RideType, Cost,Status, MaxCapacity, Image FROM rides"; // تم تعديل الاسم ليتوافق مع الصورة
            using (MySqlCommand cmd = new MySqlCommand(query, connection))
            {
                using (MySqlDataAdapter da = new MySqlDataAdapter(cmd))
                {
                    da.Fill(dt);
                }
            }
        }
        catch (Exception ex)
        {
            MessageBox.Show("حدث خطأ أثناء تحميل الألعاب: " + ex.Message);
        }
        finally
        {
            CloseConnection();
        }
        return dt;
    }
        public int GetBalance(int cardID)
    {
        int balance = 0;
        try
        {
            OpenConnection();

            string balanceQuery = "SELECT Balance FROM visitors WHERE CardID = @cardID";
            using (MySqlCommand balanceCmd = new MySqlCommand(balanceQuery, connection))
            {
                balanceCmd.Parameters.AddWithValue("@cardID", cardID);
                balance = Convert.ToInt32(balanceCmd.ExecuteScalar());
            }
        }
        catch (Exception ex)
        {
            MessageBox.Show("حدث خطأ أثناء استرجاع الرصيد: " + ex.Message);
        }
        finally
        {
            CloseConnection();
        }
        return balance;
    }

public int GetVisitorIDByCardID(int cardID)
{
    int visitorID = -1;
    try
    {
        OpenConnection();

        string visitorQuery = "SELECT VisitorID FROM visitors WHERE CardID = @cardID";
        using (MySqlCommand visitorCmd = new MySqlCommand(visitorQuery, connection))
        {
            visitorCmd.Parameters.AddWithValue("@cardID", cardID);
            object result = visitorCmd.ExecuteScalar();
            if (result != null)
            {
                visitorID = Convert.ToInt32(result);
            }
        }
        return visitorID;
    }
    catch (Exception ex)
    {
        MessageBox.Show("حدث خطأ أثناء استرجاع معرّف الزائر: " + ex.Message);
        return -1;
    }
    finally
    {
        CloseConnection();
    }
}


    public bool PurchaseTicket(int cardID, int rideID, int cost)
    {
        MySqlTransaction transaction = null;
        try
        {
            OpenConnection();

            if (connection.State != System.Data.ConnectionState.Open)
            {
                MessageBox.Show("الاتصال بقاعدة البيانات غير مفتوح!");
                return false;
            }

            transaction = connection.BeginTransaction();

            // Check balance
            int balance = GetBalance(cardID, transaction);
            if (balance < cost)
            {
                MessageBox.Show("الرصيد غير كافي!");
                transaction.Rollback();
                return false;
            }

            // Deduct cost from balance
            string updateQuery = "UPDATE visitors SET Balance = Balance - @cost WHERE CardID = @cardID";
            using (MySqlCommand updateCmd = new MySqlCommand(updateQuery, connection, transaction))
            {
                updateCmd.Parameters.AddWithValue("@cost", cost);
                updateCmd.Parameters.AddWithValue("@cardID", cardID);
                updateCmd.ExecuteNonQuery();
            }

            // Get VisitorID
            int visitorID = GetVisitorIDByCardID(cardID, transaction);
            if (visitorID == -1)
            {
                MessageBox.Show("لم يتم العثور على الزائر المرتبط بالبطاقة!");
                transaction.Rollback();
                return false;
            }

            // Insert ticket with parameters
            string ticketQuery = "INSERT INTO tickets (VisitorID, RideID, PurchaseDate, Status, Cost) " +
                                 "VALUES (@visitorID, @rideID, NOW(), 'صالحة', @cost)";
            using (MySqlCommand ticketCmd = new MySqlCommand(ticketQuery, connection, transaction))
            {
                ticketCmd.Parameters.AddWithValue("@visitorID", visitorID);
                ticketCmd.Parameters.AddWithValue("@rideID", rideID);
                ticketCmd.Parameters.AddWithValue("@cost", cost);
                ticketCmd.ExecuteNonQuery();
            }

            // Insert transaction
            string transactionQuery = "INSERT INTO transactions (VisitorID, TransactionType, Amount, TransactionDate) " +
                                      "VALUES (@visitorID, 'شراء تذكرة', @cost, NOW())";
            using (MySqlCommand transactionCmd = new MySqlCommand(transactionQuery, connection, transaction))
            {
                transactionCmd.Parameters.AddWithValue("@visitorID", visitorID);
                transactionCmd.Parameters.AddWithValue("@cost", cost);
                transactionCmd.ExecuteNonQuery();
            }

            transaction.Commit();
            return true;
        }
        catch (Exception ex)
        {
            transaction?.Rollback();
            MessageBox.Show("حدث خطأ أثناء شراء التذكرة: " + ex.Message);
            return false;
        }
        finally
        {
            CloseConnection();
        }
    }

    private int GetBalance(int cardID, MySqlTransaction transaction)
    {
        string query = "SELECT Balance FROM visitors WHERE CardID = @cardID";
        using (MySqlCommand cmd = new MySqlCommand(query, connection, transaction))
        {
            cmd.Parameters.AddWithValue("@cardID", cardID);
            object result = cmd.ExecuteScalar();
            return result != null ? Convert.ToInt32(result) : -1;
        }
    }

    private int GetVisitorIDByCardID(int cardID, MySqlTransaction transaction)
    {
        string query = "SELECT VisitorID FROM visitors WHERE CardID = @cardID";
        using (MySqlCommand cmd = new MySqlCommand(query, connection, transaction))
        {
            cmd.Parameters.AddWithValue("@cardID", cardID);
            object result = cmd.ExecuteScalar();
            return result != null ? Convert.ToInt32(result) : -1;
        }
    }

    public DataTable GetRideCategories()
    {
        DataTable dt = new DataTable();
        try
        {
            OpenConnection();

            string query = "SELECT DISTINCT RideType FROM rides"; // تم تعديل الاسم ليتوافق مع الصورة
            using (MySqlCommand cmd = new MySqlCommand(query, connection))
            {
                using (MySqlDataAdapter da = new MySqlDataAdapter(cmd))
                {
                    da.Fill(dt);
                }
            }
        }
        catch (Exception ex)
        {
            MessageBox.Show("حدث خطأ أثناء تحميل أنواع الألعاب: " + ex.Message);
        }
        finally
        {
            CloseConnection();
        }
        return dt;
    }

    public DataTable GetRidesByCategory(string category)
    {
        DataTable dt = new DataTable();
        try
        {
            OpenConnection();

            string query = "SELECT RideID, RideName, RideType, Cost, MaxCapacity, Image FROM rides WHERE RideType = @category"; // تم تعديل الاسم ليتوافق مع الصورة
            using (MySqlCommand cmd = new MySqlCommand(query, connection))
            {
                cmd.Parameters.AddWithValue("@category", category);
                using (MySqlDataAdapter da = new MySqlDataAdapter(cmd))
                {
                    da.Fill(dt);
                }
            }
        }
        catch (Exception ex)
        {
            MessageBox.Show("حدث خطأ أثناء تحميل الألعاب: " + ex.Message);
        }
        finally
        {
            CloseConnection();
        }
        return dt;
    }

    public string printQRcode(int id)
    {
        try
        {

            OpenConnection();
            string query = "SELECT EncryptedData FROM cards WHERE CardID =@id";
            using (MySqlCommand cmd = new MySqlCommand(query, connection))
            {
                cmd.Parameters.AddWithValue("@id", id);
                object result = cmd.ExecuteScalar();
                return result.ToString() ;
            }
            MessageBox.Show("تم انشاء البطاقه !");
        }
        catch (Exception ex)
        {
            MessageBox.Show("حدث خطأ أثناءانشاء البطاقه: " + ex.Message);
            return "";
        }
        finally
        {
            CloseConnection();
        }

    }
    public int GetVisierIDbyName(string Name)
    {
        try
        {
            OpenConnection();
            string query = "SELECT CardID FROM visitors WHERE Name =@Name";
            using (MySqlCommand cmd = new MySqlCommand(query, connection))
            {
                cmd.Parameters.AddWithValue("@Name", Name);
                object result = cmd.ExecuteScalar();
                return result != null ? Convert.ToInt32(result) : -1;
            }        }
        catch (Exception ex)
        {
            MessageBox.Show("لا يوجد وصي بهذاالاسم :  " + ex.Message);

            return 0;
        }
        finally
        {
            CloseConnection();
        }

    }




    public int RegisterVisitor(string name, string phoneNumber, decimal balance ,string EncryptedData)
    {
        MySqlTransaction transaction = null;
        try
        {
            OpenConnection();
            transaction = connection.BeginTransaction(); // بدء معاملة

            

            // 1. إضافة البطاقه أولاً والحصول على CardID
            int newCardId;


            string cardQuery = "INSERT INTO cards (CardType, IssueDate,ExpiryDate,IsActive,EncryptedData) VALUES ('بطاقة', NOW(), DATE_ADD(NOW(), INTERVAL 1 WEEK),1,@EncryptedData); SELECT LAST_INSERT_ID();";

            using (MySqlCommand cardCmd = new MySqlCommand(cardQuery, connection, transaction))
            {
                cardCmd.Parameters.AddWithValue("@EncryptedData", EncryptedData);

                newCardId = Convert.ToInt32(cardCmd.ExecuteScalar()); // الحصول على CardID الجديد
            }

            // 2. إضافة الزائر مع ربطه بالبطاقة
            string query = "INSERT INTO visitors (Name, PhoneNumber,CardID, Balance ) VALUES (@name, @phoneNumber,@cardID, @balance)"; 
            using (MySqlCommand cmd = new MySqlCommand(query, connection))
            {
                cmd.Parameters.AddWithValue("@name", name);
                cmd.Parameters.AddWithValue("@phoneNumber", phoneNumber);
                cmd.Parameters.AddWithValue("@cardID", newCardId);
                cmd.Parameters.AddWithValue("@balance", balance);


                cmd.ExecuteNonQuery();
            }

            transaction.Commit(); // تأكيد المعاملة
            MessageBox.Show("     تم تسجيل الزائر بنجاح!   " + newCardId);
            return newCardId;
        }
        catch (Exception ex)
        {
            MessageBox.Show("حدث خطأ أثناء تسجيل الزائر: " + ex.Message);
            return -1;
        }
        finally
        {
            CloseConnection();
        }
    }

   
    public  int RegisterChild(string childName, int age, string guardianRelationship, decimal balance,int VisitorID,string EncryptedData)
    {
        MySqlTransaction transaction = null;
        try
        {
            OpenConnection();
            transaction = connection.BeginTransaction(); // بدء معاملة

            // 1. إضافة البطاقة أولاً والحصول على CardID
            int newCardIdd;


            string cardQuery = "INSERT INTO cards (CardType, IssueDate,IsActive,ExpiryDate,EncryptedData) VALUES ('بطاقة', NOW(), DATE_ADD(NOW(), INTERVAL 1 WEEK),1,@EncryptedData); SELECT LAST_INSERT_ID();";

            using (MySqlCommand cardCmd = new MySqlCommand(cardQuery, connection, transaction))
            {
                cardCmd.Parameters.AddWithValue("@EncryptedData", EncryptedData);

                  
                newCardIdd = Convert.ToInt32(cardCmd.ExecuteScalar()); // الحصول على CardID الجديد
            }

            // 2. إضافة الطفل مع ربطه بالبطاقة
            string query = "INSERT INTO children (ChildName, Age, GuardianRelationship, Balance, CardID ,VisitorID ) VALUES (@childName, @age, @guardianRelationship, @balance, @cardID,@VisitorID);"; // تم تعديل الاسم ليتوافق مع الصورة
            using (MySqlCommand cmd = new MySqlCommand(query, connection))
            {
                cmd.Parameters.AddWithValue("@childName", childName);
                cmd.Parameters.AddWithValue("@age", age);
                cmd.Parameters.AddWithValue("@guardianRelationship", guardianRelationship);
                cmd.Parameters.AddWithValue("@balance", balance);
                cmd.Parameters.AddWithValue("@cardID", newCardIdd);
                cmd.Parameters.AddWithValue("@VisitorID", VisitorID);


                 cmd.ExecuteNonQuery();
                transaction.Commit(); // ② تأكيد المعاملة بعد نجاح الإدخال
                MessageBox.Show("تم تسجيل الطفل مع بطاقته بنجاح!");

                return Convert.ToInt32(newCardIdd);

            }
        }
        catch (Exception ex)
        {
            transaction?.Rollback(); // تراجع عن العملية في حالة الخطأ
            MessageBox.Show("حدث خطأ أثناء التسجيل: " + ex.Message);
            return -1;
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

            string query = "UPDATE visitors SET Balance = Balance + @amount WHERE VisitorID = @visitorID"; 
            using (MySqlCommand cmd = new MySqlCommand(query, connection))
            {
                cmd.Parameters.AddWithValue("@amount", amount);
                cmd.Parameters.AddWithValue("@visitorID", visitorID);

                cmd.ExecuteNonQuery();
            }

            // تسجيل المعاملة
            string transactionQuery = "INSERT INTO transactions (VisitorID, TransactionType, Amount, TransactionDate) VALUES (@visitorID, 'شحن رصيد', @amount, NOW())"; // تم تعديل الاسم ليتوافق مع الصورة
            using (MySqlCommand transactionCmd = new MySqlCommand(transactionQuery, connection))
            {
                transactionCmd.Parameters.AddWithValue("@visitorID", visitorID);
                transactionCmd.Parameters.AddWithValue("@amount", amount);
                transactionCmd.ExecuteNonQuery();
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


    public bool AddRide(string rideName, string rideType, decimal cost, int maxCapacity, string status, byte[] image)
    {
        try
        {
            OpenConnection(); // فتح الاتصال بقاعدة البيانات

            string query = @"
            INSERT INTO rides (RideName, RideType, Cost, MaxCapacity, Status, Image) 
            VALUES (@RideName, @RideType, @Cost, @MaxCapacity, @Status, @Image)";

            using (MySqlCommand cmd = new MySqlCommand(query, connection))
            {
                cmd.Parameters.AddWithValue("@RideName", rideName);
                cmd.Parameters.AddWithValue("@RideType", rideType);
                cmd.Parameters.AddWithValue("@Cost", cost);
                cmd.Parameters.AddWithValue("@MaxCapacity", maxCapacity);
                cmd.Parameters.AddWithValue("@Status", status);
                cmd.Parameters.AddWithValue("@Image", image ?? (object)DBNull.Value); // إذا كانت الصورة null، يتم إدخال NULL في قاعدة البيانات

                int rowsAffected = cmd.ExecuteNonQuery();
                return rowsAffected > 0; // إذا تمت إضافة صف واحد على الأقل، العملية ناجحة
            }
        }
        catch (MySqlException sqlEx)
        {
            // تسجيل خطأ SQL
            Console.WriteLine("خطأ في قاعدة البيانات: " + sqlEx.Message);
            throw new Exception("حدث خطأ أثناء الاتصال بقاعدة البيانات. يرجى التحقق من السيرفر والإعدادات.");
        }
        catch (Exception ex)
        {
            // تسجيل أي خطأ آخر
            Console.WriteLine("خطأ غير متوقع: " + ex.Message);
            throw new Exception("حدث خطأ غير متوقع. يرجى المحاولة مرة أخرى.");
        }
        finally
        {
            CloseConnection(); // إغلاق الاتصال بقاعدة البيانات
        }
    }
    public void Registeradmin(string name, string username, string password)
    {
        MySqlTransaction transaction = null;
        try
        {
            OpenConnection();
            transaction = connection.BeginTransaction(); // بدء معاملة

                  

            // 2. إضافة الزائر مع ربطه بالبطاقة
            string query = "INSERT INTO adminusers (Username,Password) VALUES (@Username,@Password)";
            using (MySqlCommand cmd = new MySqlCommand(query, connection))
            {
                cmd.Parameters.AddWithValue("@Username", username);
                cmd.Parameters.AddWithValue("@Password", password);

                cmd.ExecuteNonQuery();
            }

            transaction.Commit(); // تأكيد المعاملة
            MessageBox.Show("     تم تسجيل المستحدم بنجاح!   " );
        }
        catch (Exception ex)
        {
            MessageBox.Show("حدث خطأ أثناء تسجيل المستحدم: " + ex.Message);
        }
        finally
        {
            CloseConnection();
        }
    }
    public int SignIn(string username, string password)
    {
        int adminId = -1; // قيمة افتراضية عند الفشل

        try
        {
            OpenConnection();

            string query = "SELECT AdminID FROM adminusers WHERE Username = @username AND Password = @password";

            using (MySqlCommand cmd = new MySqlCommand(query, connection))
            {
                // التأكد من تطابق أسماء البارامترات مع الاستعلام
                cmd.Parameters.AddWithValue("@username", username);
                cmd.Parameters.AddWithValue("@password", password);

                // استخدام ExecuteScalar() بدلًا من ExecuteNonQuery()
                object result = cmd.ExecuteScalar();

                if (result != null)
                {
                    adminId = Convert.ToInt32(result);
                    MessageBox.Show("تم تسجيل الدخول بنجاح!");
                }
                else
                {
                    MessageBox.Show("اسم المستخدم أو كلمة المرور غير صحيحة!");
                }
            }
        }
        catch (Exception ex)
        {
            MessageBox.Show("حدث خطأ أثناء تسجيل المستخدم: " + ex.Message);
        }
        finally
        {
            CloseConnection();
        }

        return adminId;
    }
    public string GetnameadminusersByID(int id)
    {
        string username = null;

        try
        {
            OpenConnection(); // فتح الاتصال الموجود مسبقًا

            string query = "SELECT Username FROM adminusers WHERE AdminID = @id";

            using (MySqlCommand cmd = new MySqlCommand(query, connection)) // استخدام الاتصال المفتوح مسبقًا
            {
                cmd.Parameters.AddWithValue("@id", id);

                // استرجاع النتيجة باستخدام ExecuteScalar()
                object result = cmd.ExecuteScalar();

                if (result != null)
                {
                    username = result.ToString();
                }
            }
        }
        catch (Exception ex)
        {
            MessageBox.Show("حدث خطأ أثناء جلب المستخدم: " + ex.Message); // تصحيح الخطأ الإملائي
        }
        finally
        {
            CloseConnection(); // إغلاق الاتصال الموجود مسبقًا
        }

        return username; // إرجاع اسم المستخدم أو null
    }
    public string gotoplay(int visitorID, int rideID)
    {
        MySqlTransaction transaction = null;
        try
        {
            OpenConnection();
            transaction = connection.BeginTransaction(); // بدء المعاملة

            // 🔹 جلب بيانات التذكرة
            int ticketID = -1;
            string status = "";
            string query = "SELECT TicketID, Status FROM tickets WHERE VisitorID = @VisitorID AND RideID = @RideID AND Status = @Status  ";
            using (MySqlCommand cmd = new MySqlCommand(query, connection, transaction))
            {
                cmd.Parameters.AddWithValue("@VisitorID", visitorID);
                cmd.Parameters.AddWithValue("@RideID", rideID);
                cmd.Parameters.AddWithValue("@Status", "صالحة");


                using (MySqlDataReader reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        ticketID = reader.GetInt32("TicketID");
                        status = reader.GetString("Status");
                    }
                }
            }

            if (ticketID == -1)
            {
                MessageBox.Show("❌ لا يوجد تذكرة لهذه اللعبة!");
                transaction.Rollback();
                return "⚠ لا يوجد تذكرة لهذه اللعبة!";
            }

            if (status != "صالحة")
            {
                MessageBox.Show("❌ التذكرة غير صالحة!");
                transaction.Rollback();
                return "⚠ التذكرة غير صالحة!";
            }

            // 🔹 تحديث حالة التذكرة
            string updateQuery = "UPDATE tickets SET Status = 'مستخدمة' WHERE TicketID = @TicketID";
            using (MySqlCommand updateCmd = new MySqlCommand(updateQuery, connection, transaction))
            {
                updateCmd.Parameters.AddWithValue("@TicketID", ticketID);
                updateCmd.ExecuteNonQuery();
            }

            transaction.Commit(); // تأكيد المعاملة إذا نجحت جميع العمليات
            MessageBox.Show("✅ مرحبا، يمكنك الدخول إلى اللعبة!");
            return "✅ التذكرة صالحة، استمتع باللعبة!";
        }
        catch (Exception ex)
        {
            // محاولة التراجع عن المعاملة في حالة الخطأ
            try
            {
                if (transaction != null)
                    transaction.Rollback();
            }
            catch (Exception rollbackEx)
            {
                MessageBox.Show("❌ فشل التراجع عن العملية: " + rollbackEx.Message);
            }

            MessageBox.Show("❌ حدث خطأ: " + ex.Message);
            return "⚠ لا يمكنك الدخول، حدث خطأ غير متوقع!";
        }
        finally
        {
            // إغلاق الاتصال بشكل آمن
            if (connection != null && connection.State == ConnectionState.Open)
                connection.Close();
        }
    }
    public int GetCardIDByCardQRcode(string cardID)
    {
        int crarddid = -1;
        try
        {
            OpenConnection();

            string visitorQuery = "SELECT CardID FROM cards WHERE EncryptedData = @EncryptedData";
            using (MySqlCommand visitorCmd = new MySqlCommand(visitorQuery, connection))
            {
                // استخدم نفس اسم المعلمة المستخدم في الاستعلام
                visitorCmd.Parameters.AddWithValue("@EncryptedData", cardID);

                object result = visitorCmd.ExecuteScalar();
                if (result != null)
                {
                    crarddid = Convert.ToInt32(result);
                }
            }
            return crarddid;
        }
        catch (Exception ex)
        {
            MessageBox.Show("حدث خطأ أثناء استرجاع معرّف البطاقة: " + ex.Message);
        }
        finally
        {
            CloseConnection();
        }
        return crarddid;
    }
    // دالة التحديث المعدلة
    public bool UpdateRideDetails(int rideID, string rideName, string rideType, decimal cost, int maxCapacity, string status, byte[]? imageData)
    {
        try
        {
            OpenConnection();

            string query = @"UPDATE rides SET 
                        RideName = @RideName, 
                        RideType = @RideType, 
                        Cost = @Cost, 
                        MaxCapacity = @MaxCapacity, 
                        Status = @Status, 
                        Image = IF(@Image IS NULL, Image, @Image) 
                        WHERE RideID = @RideID";

            using (MySqlCommand cmd = new MySqlCommand(query, connection))
            {
                cmd.Parameters.AddWithValue("@RideID", rideID);
                cmd.Parameters.AddWithValue("@RideName", rideName);
                cmd.Parameters.AddWithValue("@RideType", rideType);
                cmd.Parameters.AddWithValue("@Cost", cost);
                cmd.Parameters.AddWithValue("@MaxCapacity", maxCapacity);
                cmd.Parameters.AddWithValue("@Status", status);

                // إذا كانت الصورة غير null، نستخدمها. وإلا نستخدم القيمة الحالية في قاعدة البيانات
                if (imageData != null)
                {
                    cmd.Parameters.AddWithValue("@Image", imageData);
                }
                else
                {
                    cmd.Parameters.AddWithValue("@Image", DBNull.Value);
                }

                int result = cmd.ExecuteNonQuery();
                return result > 0;
            }
        }
        catch (Exception ex)
        {
            MessageBox.Show("خطأ في قاعدة البيانات: " + ex.Message);
            return false;
        }
        finally
        {
            CloseConnection();
        }
    }
    // دالة الحذف المعدلة
    public bool DeleteRideById(int rideID)
    {
        try
        {
            OpenConnection();

            string query = "DELETE FROM rides WHERE RideID = @RideID";

            using (MySqlCommand cmd = new MySqlCommand(query, connection)) // استخدام MySqlCommand بدل SqlCommand
            {
                cmd.Parameters.AddWithValue("@RideID", rideID);
                int result = cmd.ExecuteNonQuery();
                return result > 0;
            }
        }
        catch (Exception ex)
        {
            MessageBox.Show("خطأ في قاعدة البيانات: " + ex.Message);
            return false;
        }
        finally
        {
            CloseConnection();
        }
    }
    public decimal GetBalanceToVistor(int visitorID)
    {
        decimal balance = 0;
        try
        {
            OpenConnection();

            // استرجاع الرصيد الحالي من جدول الزوار
            string query = "SELECT Balance FROM visitors WHERE VisitorID = @visitorID";
            using (MySqlCommand cmd = new MySqlCommand(query, connection))
            {
                cmd.Parameters.AddWithValue("@visitorID", visitorID);
                object result = cmd.ExecuteScalar();
                if (result != null && result != DBNull.Value)
                {
                    balance = Convert.ToDecimal(result);
                }
            }

            // تسجيل عملية استرجاع الرصيد في جدول العمليات
            string transactionQuery = "INSERT INTO transactions (VisitorID, TransactionType, Amount, TransactionDate) VALUES (@visitorID, 'استرجاع رصيد', 0, NOW())";
            using (MySqlCommand transactionCmd = new MySqlCommand(transactionQuery, connection))
            {
                transactionCmd.Parameters.AddWithValue("@visitorID", visitorID);
                transactionCmd.ExecuteNonQuery();
            }
        }
        catch (Exception ex)
        {
            MessageBox.Show("حدث خطأ أثناء استرجاع الرصيد: " + ex.Message);
        }
        finally
        {
            CloseConnection();
        }
        return balance;
    }
    public void WithdrawAllBalance(int visitorID)
    {
        try
        {
            OpenConnection();

            // استرجاع الرصيد الحالي للزائر
            string selectQuery = "SELECT Balance FROM visitors WHERE VisitorID = @visitorID";
            decimal currentBalance = 0;
            using (MySqlCommand selectCmd = new MySqlCommand(selectQuery, connection))
            {
                selectCmd.Parameters.AddWithValue("@visitorID", visitorID);
                object result = selectCmd.ExecuteScalar();
                if (result != null && result != DBNull.Value)
                {
                    currentBalance = Convert.ToDecimal(result);
                }
            }

            // التأكد من وجود رصيد للسحب
            if (currentBalance <= 0)
            {
                MessageBox.Show("لا يوجد رصيد للسحب!");
                return;
            }

            // تأكيد عملية السحب من المستخدم
            DialogResult confirm = MessageBox.Show("هل أنت متأكد من سحب الرصيد؟", "تأكيد عملية السحب", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (confirm != DialogResult.Yes)
            {
                MessageBox.Show("تم إلغاء عملية السحب.");
                return;
            }

            // تصفير حساب الزائر
            string updateQuery = "UPDATE visitors SET Balance = 0 WHERE VisitorID = @visitorID";
            using (MySqlCommand updateCmd = new MySqlCommand(updateQuery, connection))
            {
                updateCmd.Parameters.AddWithValue("@visitorID", visitorID);
                updateCmd.ExecuteNonQuery();
            }

            // تسجيل عملية السحب في جدول العمليات مع تسجيل المبلغ الذي كان موجودًا
            string transactionQuery = "INSERT INTO transactions (VisitorID, TransactionType, Amount, TransactionDate) VALUES (@visitorID, 'سحب رصيد', @amount, NOW())";
            using (MySqlCommand transactionCmd = new MySqlCommand(transactionQuery, connection))
            {
                transactionCmd.Parameters.AddWithValue("@visitorID", visitorID);
                transactionCmd.Parameters.AddWithValue("@amount", currentBalance);
                transactionCmd.ExecuteNonQuery();
            }

            MessageBox.Show("تم سحب الرصيد بنجاح. تم سحب " + currentBalance.ToString() + " ريال.");
        }
        catch (Exception ex)
        {
            MessageBox.Show("حدث خطأ أثناء سحب الرصيد: " + ex.Message);
        }
        finally
        {
            CloseConnection();
        }
    }




}
