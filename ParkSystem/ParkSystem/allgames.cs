using AForge.Video.DirectShow;
using AForge.Video;
using System;
using System.Data;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using ZXing.Windows.Compatibility;
using ZXing;
using System.Resources;
using Microsoft.IdentityModel.Tokens;
using System.Transactions;
using System.Data.Common;

namespace ParkSystem
{
    public partial class Allgames : Form
    {
        private Database db;
        private DataTable rides = new DataTable();
        private int currentRideIndex = 0;
        private FilterInfoCollection? videoDevices;
        private VideoCaptureDevice? videoSource;
        public Allgames()
        {
            InitializeComponent();
            db = new Database();
            LoadRides();
            DisplayRide();
            videoDevices = new FilterInfoCollection(FilterCategory.VideoInputDevice);
        }
        String CardQRcode;
        int idCardQRcode = 0;
        private void LoadRides()
        {
            try
            {
                rides = db.GetAllRides();
            }
            catch (Exception ex)
            {
                MessageBox.Show("حدث خطأ أثناء تحميل الألعاب: " + ex.Message);
            }
        }

        private void DisplayRide()
        {
            try
            {
                if (currentRideIndex >= 0 && currentRideIndex < rides.Rows.Count)
                {
                    var ride = rides.Rows[currentRideIndex];
                    txtRideName.Text = ride["RideName"].ToString();
                    txtRideType.Text = ride["RideType"].ToString();
                    txtCost.Text = ride["Cost"].ToString();
                    txtMaxCapacity.Text = ride["MaxCapacity"].ToString();
                    txtStatus.Text = "متاحة"; // يمكن تغييرها بناءً على حالة اللعبة

                    // عرض صورة اللعبة (الطريقة الأصلية)
                    if (ride["Image"] != DBNull.Value)
                    {
                        byte[] imageBytes = (byte[])ride["Image"];
                        using (MemoryStream ms = new MemoryStream(imageBytes))
                        {
                            pictureBoxRide.Image = Image.FromStream(ms);
                        }
                    }
                    else
                    {
                        pictureBoxRide.Image = null; // إذا لم تكن هناك صورة
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("حدث خطأ أثناء عرض بيانات اللعبة: " + ex.Message);
            }
        }

        // معالجة إطارات الكاميرا
        private void videoSource_NewFrame(object sender, NewFrameEventArgs eventArgs)
        {
            using (Bitmap originalBitmap = (Bitmap)eventArgs.Frame.Clone())
            {

                // نسخة للعرض
                Bitmap displayBitmap = (Bitmap)originalBitmap.Clone();
                UpdatePictureBox(displayBitmap);

                // نسخة للقراءة
                Bitmap decodeBitmap = (Bitmap)originalBitmap.Clone();
                Task.Run(() => DecodeQR(decodeBitmap));
            }
        }

        // فك تشفير QR Code في خيط منفصل
        private void DecodeQR(Bitmap bitmap)
        {
            try
            {
                var reader = new BarcodeReader();
                var result = reader.Decode(bitmap);

                if (result != null)
                {
                    videoSource?.SignalToStop();
                    ShowDecodedText(result.Text);
                }
            }
            finally
            {
                bitmap.Dispose(); // تحرير الموارد
            }
        }

        // تحديث واجهة المستخدم
        private void UpdatePictureBox(Bitmap bitmap)
        {
            if (resultPictureBox.InvokeRequired)
            {
                resultPictureBox.Invoke(new Action(() =>
                {
                    resultPictureBox.Image?.Dispose();
                    resultPictureBox.Image = bitmap;
                }));
            }
            else
            {
                resultPictureBox.Image?.Dispose();
                resultPictureBox.Image = bitmap;
            }
        }
        // عرض النتائج
        private void ShowDecodedText(string text)
        {
            if (this.InvokeRequired)
            {
                this.Invoke(new Action(() =>
                {
                    MessageBox.Show("Decoded: " + text);
                    txtCardID.Text = text;
                    CardQRcode = text;
                }));
            }
            else
            {
                MessageBox.Show("Decoded: " + text);
                txtCardID.Text = text;
            }
        }

        // إغلاق الكاميرا
        private void Form1_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (videoSource != null && videoSource.IsRunning)
            {
                videoSource.SignalToStop();
                videoSource.NewFrame -= videoSource_NewFrame;
            }
        }
        private void btnNext_Click(object sender, EventArgs e)
        {
            if (rides != null && rides.Rows.Count > 0)
            {
                currentRideIndex++;
                if (currentRideIndex >= rides.Rows.Count)
                {
                    currentRideIndex = 0;
                }
                DisplayRide();
            }
        }
        private void btnPrevious_Click(object sender, EventArgs e)
        {
            if (rides != null && rides.Rows.Count > 0)
            {
                currentRideIndex--;
                if (currentRideIndex < 0)
                {
                    currentRideIndex = rides.Rows.Count - 1;
                }
                DisplayRide();
            }
        }

        private void btnPurchaseTicket_Click(object sender, EventArgs e)
        {
            if (rides == null || rides.Rows.Count == 0)
            {
                MessageBox.Show("لا توجد ألعاب متاحة.");
                return;
            }

            if (string.IsNullOrEmpty(CardQRcode))
            {
                MessageBox.Show("الرجاء إدخال معرف البطاقة.");
                return;
            }

            var ride = rides.Rows[currentRideIndex];
            int rideID = Convert.ToInt32(ride["RideID"]);
            int cost = Convert.ToInt32(ride["Cost"]);

            // 🔹 جلب معرف البطاقة ()
            int cardID = db.GetCardIDByCardQRcode(CardQRcode);
            if (cardID != -1)
            {
                // 🔹 جلب معرف الزائر ()
                int visitorID = db.GetVisitorIDByCardID(cardID);
                if (visitorID != -1)
                {
                    DialogResult result = MessageBox.Show(
                            $"هل أنت متأكد من شراء تذكرة لهذه اللعبة؟\nالتكلفة: {cost}$",
                            "تأكيد الشراء",
                            MessageBoxButtons.YesNo,
                            MessageBoxIcon.Question
                        );

                    if (result == DialogResult.Yes)
                    {
                        bool purchaseResult = db.PurchaseTicket(cardID, rideID, cost);

                        if (purchaseResult)
                        {
                            MessageBox.Show("تم شراء التذكرة بنجاح!");
                        }
                        else
                        {
                            MessageBox.Show("فشل في شراء التذكرة. الرصيد غير كافي أو حدث خطأ.");
                        }

                        DisplayRide();
                    }
                }
                else
                {
                    MessageBox.Show("❌ لم يتم العثور على الزائر!");
                }

            }
            else
            {
                MessageBox.Show("❌ لم يتم العثور على البطاقة!");
            }

        }

        private void btnShowBalance_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(CardQRcode))
            {
                MessageBox.Show("الرجاء إدخال معرف البطاقة.");
                return;
            }
            // 🔹 جلب معرف البطاقة ()
            int cardID = db.GetCardIDByCardQRcode(CardQRcode);
            if (cardID != -1)
            {
                // 🔹 جلب معرف الزائر ()
                int visitorID = db.GetVisitorIDByCardID(cardID);
                if (visitorID != -1)
                {
                    decimal balance = db.GetBalance(cardID);
                    MessageBox.Show($"الرصيد الحالي: {balance}$", "رصيد البطاقة", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    txtCost.Text = balance.ToString();
                }
                else
                {
                    MessageBox.Show("❌ لم يتم العثور على الزائر!");
                }
            }
        }
        private void Allgames_Load(object sender, EventArgs e)
        {
            videoDevices = new FilterInfoCollection(FilterCategory.VideoInputDevice);

        }

        private void button4_Click(object sender, EventArgs e)
        {
            Form1 form1 = new Form1();
            form1.ShowDialog();
            this.Hide();
        }

        private void button9_Click(object sender, EventArgs e)
        {
            Form1 form1 = new Form1();
            form1.Show();
            this.Hide();
        }

        private void button7_Click(object sender, EventArgs e)
        {
            if (videoDevices != null && videoDevices.Count > 0)
            {
                videoSource = new VideoCaptureDevice(videoDevices[0].MonikerString);
                videoSource.NewFrame += videoSource_NewFrame;
                videoSource.Start();
            }
            else
            {
                MessageBox.Show("No camera found.");
            }
        }
    }
}