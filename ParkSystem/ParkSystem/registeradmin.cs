using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;
using System.Xml.Linq;

namespace ParkSystem
{
    public partial class registeradmin : Form
    {
        private Database db;

        public registeradmin()
        {
            InitializeComponent();
            db = new Database();
        }


        private void name_TextChanged(object sender, EventArgs e)
        {

        }

        private void button4_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrEmpty(nameadmin.Text))
                {
                    MessageBox.Show("الرجاء إدخال   اسم!");
                    return;
                }

                if (string.IsNullOrEmpty(usernameadmin.Text))
                {
                    MessageBox.Show("الرجاء إدخال اسم المساحدم صحيح!");
                    return;
                }

                if (string.IsNullOrEmpty(passowrd.Text))
                {
                    MessageBox.Show("الرجاء إدخال رمز صحيح!");
                    return;
                }

                string name = nameadmin.Text;
                string usernam = usernameadmin.Text;
                string pssword = passowrd.Text;

                db.Registeradmin(name, usernam, pssword);
            }
            catch (Exception ex)
            {
                MessageBox.Show("حدث خطأ أثناء تسجيل الطفل: " + ex.Message);
            }
        }

        private void registeradmin_Load(object sender, EventArgs e)
        {

        }

        private void button9_Click(object sender, EventArgs e)
        {
            Form1 form1 = new Form1();
            form1.Show();
            this.Hide();
        }
    }
}
