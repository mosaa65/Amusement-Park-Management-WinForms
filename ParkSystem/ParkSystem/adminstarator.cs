using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ParkSystem
{
    public partial class adminstarator : Form
    {
        private Database db;

        public adminstarator()
        {
            db = new Database();

            InitializeComponent();
        }

        private void adminstarator_Load(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {

            try
            {
                int AdminID;
                string AdminName;
                if (string.IsNullOrEmpty(usernamead.Text))
                {
                    MessageBox.Show("الرجاء إدخال   اسم!");
                    return;
                }

                if (string.IsNullOrEmpty(password.Text))
                {
                    MessageBox.Show("الرجاء إدخال اسم المساحدم صحيح!");
                    return;
                }


                string username = usernamead.Text;
                string pssword = password.Text;
                AdminID = db.SignIn(username, pssword);
                AdminName = db.GetnameadminusersByID(AdminID);

                if (AdminID != -1)
                {
                    MessageBox.Show("   مرحبا   " + AdminName);

                }
                else
                {
                    MessageBox.Show("   لم يتم العثور علئ مستخدم    " + AdminName);

                }


            }
            catch (Exception ex)
            {
                MessageBox.Show("حدث خطأ أثناء تسجيل الطفل: " + ex.Message);
            }
        }

        private void button9_Click(object sender, EventArgs e)
        {
            Form1 form1 = new Form1();
            form1.Show();
            this.Hide();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            registeradmin registeradmin = new registeradmin();
            registeradmin.Show();
            this.Hide();
        }
    }

}

