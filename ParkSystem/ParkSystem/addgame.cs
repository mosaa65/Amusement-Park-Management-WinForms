using System;
using System.IO;
using System.Windows.Forms;

namespace ParkSystem
{
    public partial class Addgame : Form
    {
        private Database Database;
        private byte[] imageData;

        public Addgame()
        {
            InitializeComponent();
            Database = new Database();
        }

        private void btnLoadImage_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {

        }

        private void ClearForm()
        {
            txtRideName.Clear();
            txtRideType.Clear();
            txtCost.Clear();
            txtMaxCapacity.Clear();
            txtStatus.Clear();
            imageData = null;
        }

        private void btnShowBalance_Click(object sender, EventArgs e)
        {


        }

        private void tnPurchaseTicket_Click(object sender, EventArgs e)
        {
            try
            {
                // التحقق من أن الحقول النصية ليست فارغة
                if (string.IsNullOrWhiteSpace(txtRideName.Text) || string.IsNullOrWhiteSpace(txtRideType.Text) || string.IsNullOrWhiteSpace(txtStatus.Text))
                {
                    MessageBox.Show("الرجاء ملء جميع الحقول النصية المطلوبة.", "خطأ في الإدخال", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // التحقق من أن الحقول الرقمية تحتوي على قيم صحيحة
                if (!decimal.TryParse(txtCost.Text, out decimal cost) || !int.TryParse(txtMaxCapacity.Text, out int maxCapacity))
                {
                    MessageBox.Show("الرجاء إدخال قيم رقمية صحيحة في الحقول الرقمية.", "خطأ في الإدخال", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // التحقق من أن الصورة تم تحميلها (إذا كانت مطلوبة)
                if (imageData == null)
                {
                    MessageBox.Show("الرجاء تحميل صورة للعبة.", "خطأ في الإدخال", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                string rideName = txtRideName.Text;
                string rideType = txtRideType.Text;
                string status = txtStatus.Text;

                bool isSuccess = Database.AddRide(rideName, rideType, cost, maxCapacity, status, imageData);

                if (isSuccess)
                {
                    MessageBox.Show("تمت إضافة اللعبة بنجاح!", "نجاح", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    ClearForm(); // تنظيف النموذج بعد الإضافة الناجحة
                }
                else
                {
                    MessageBox.Show("فشل إضافة اللعبة. يرجى المحاولة مرة أخرى.", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (FormatException)
            {
                MessageBox.Show("الرجاء إدخال بيانات صحيحة في الحقول الرقمية.", "خطأ في الإدخال", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"حدث خطأ غير متوقع: {ex.Message}", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void button9_Click(object sender, EventArgs e)
        {
            Form1 form1 = new Form1();
            form1.Show();
            this.Hide();
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog openFileDialog = new OpenFileDialog())
            {
                openFileDialog.Filter = "Image Files|*.jpg;*.jpeg;*.png;*.bmp";
                if (openFileDialog.ShowDialog() == DialogResult.OK)
                {
                    string filePath = openFileDialog.FileName;
                    imageData = File.ReadAllBytes(filePath);
                    MessageBox.Show("تم تحميل الصورة بنجاح!", "نجاح", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
        }
    }
}