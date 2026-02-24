using MySql.Data.MySqlClient;
using System;
using System.Xml.Linq;
using System.Windows.Forms;
using System.Drawing;
using System.Drawing.Imaging;
using System.Threading.Tasks;
using System.Windows.Forms;
using AForge.Video;
using AForge.Video.DirectShow;
using Zen.Barcode;
using ZXing;
using ZXing.Windows.Compatibility;



namespace ParkSystem
{
    public partial class Form2 : Form
    {
        int newChild;
        int chaildcard;
        int Vistercardinew = -1;
        private bool isGenerated = false;
        private FilterInfoCollection? videoDevices;
        private VideoCaptureDevice? videoSource;

        private Database db; // تعريف الكائن db

        public Form2()
        {
            InitializeComponent();
            db = new Database(); // إنشاء كائن Database
            videoDevices = new FilterInfoCollection(FilterCategory.VideoInputDevice);

        }
        // توليد كود عشوائي طوله 6 أحرف/أرقام
        public static string GenerateRandomCodee()
        {
            const string chars = "ABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789";
            var random = new Random();
            return new string(Enumerable.Repeat(chars, 6)
                .Select(s => s[random.Next(s.Length)]).ToArray());
        }
        private void Form2_Load(object sender, EventArgs e)
        {
            // يمكنك تحميل البيانات الأولية هنا
            cmbGuardianRelationship.Items.AddRange(new string[] { "والد", "أم", "عم", "خال", "وصي" });
            panel1.Visible = false;
            pictureBox1.Visible = false;
            videoDevices = new FilterInfoCollection(FilterCategory.VideoInputDevice);
        }
        private void chkHasChildren_CheckedChanged(object sender, EventArgs e)
        {
            if (chkHasChildren.Checked == true)
            {
                panel1.Visible = true;
            }
            else
                panel1.Visible = false;
        }
        private void btnRegister_Click_1(object sender, EventArgs e)
        {
            string EncryptedData = GenerateRandomCodee();

            try
            {
                if (string.IsNullOrEmpty(txtName.Text) || string.IsNullOrEmpty(txtPhoneNumber.Text))
                {
                    MessageBox.Show("الرجاء إدخال الاسم ورقم الهاتف!");
                    return;
                }

                if (!decimal.TryParse(txtBalance.Text, out decimal balance))
                {
                    MessageBox.Show("الرجاء إدخال رصيد صحيح!");
                    return;
                }

                string name = txtName.Text;
                string phoneNumber = txtPhoneNumber.Text;

                Vistercardinew = db.RegisterVisitor(name, phoneNumber, balance, EncryptedData);
            }
            catch (Exception ex)
            {
                MessageBox.Show("حدث خطأ أثناء تسجيل الزائر: " + ex.Message);
            }
        }
        private void button2_Click_1(object sender, EventArgs e)
        {
            if (Vistercardinew != -1)
            {
                string c = db.printQRcode(Vistercardinew);

                isGenerated = true;
                var qrBarcode = BarcodeDrawFactory.CodeQr;
                resultPictureBox.Image = qrBarcode.Draw(c.ToString(), 100);
                MessageBox.Show("تم" + c);
                pictureBox1.Visible = true;



            }
            else
            {
                MessageBox.Show("قم باضافة زائر اولا");

            }
        }
        private void button1_Click(object sender, EventArgs e)
        {

            string EncryptedDatachaild = GenerateRandomCodee();
            try
            {
                if (string.IsNullOrEmpty(txtChildName.Text))
                {
                    MessageBox.Show("الرجاء إدخال جميع البيانات المطلوبة!");
                    return;
                }

                if (!int.TryParse(txtChildAge.Text, out int age) || age <= 0)
                {
                    MessageBox.Show("الرجاء إدخال عمر صحيح!");
                    return;
                }

                if (!decimal.TryParse(txtChildBalance.Text, out decimal balance))
                {
                    MessageBox.Show("الرجاء إدخال رصيد صحيح!");
                    return;
                }

                string childName = txtChildName.Text;
                decimal.TryParse(txtChildBalance.Text, out decimal chaildbalance);
                string guardianRelationship = cmbGuardianRelationship.SelectedItem.ToString();

                int visiterID = db.GetVisitorIDByCardID(Vistercardinew);
                MessageBox.Show(visiterID.ToString());

                if (visiterID != -1)
                {

                    newChild = db.RegisterChild(childName, age, guardianRelationship, chaildbalance, visiterID, EncryptedDatachaild);
                    textBox1.Text = newChild.ToString();

                    string c = db.printQRcode(newChild);
                    if (c != "")
                    {
                        isGenerated = true;
                        var qrBarcode = BarcodeDrawFactory.CodeQr;
                        pictureBox2.Image = qrBarcode.Draw(c.ToString(), 100);
                        MessageBox.Show("تم" + c);
                    }
                    else
                    {
                        MessageBox.Show("لم يتم العثور علئ البطاقه");
                    }
                }

                else
                {
                    MessageBox.Show("يجب تسجيل اهلوصي اولا : ");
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
    }
}