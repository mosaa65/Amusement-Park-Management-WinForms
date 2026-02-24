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
    public partial class ChargeBalance : Form
    {
        private Database db;
        private DataTable rides = new DataTable();
        private int currentRideIndex = 0;
        private FilterInfoCollection? videoDevices;
        private VideoCaptureDevice? videoSource;

        public ChargeBalance()
        {
            InitializeComponent();
            db = new Database();
            videoDevices = new FilterInfoCollection(FilterCategory.VideoInputDevice);

        }
        String CardQRcode;
        int idCardQRcode = 0;


        private void play_Load(object sender, EventArgs e)
        {
            videoDevices = new FilterInfoCollection(FilterCategory.VideoInputDevice);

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

        private void button1_Click_1(object sender, EventArgs e)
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

        private void tnPurchaseTicket_Click_1(object sender, EventArgs e)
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
                    if (textBox1.Text.Trim() != "")
                    {
                        int balans = int.Parse(textBox1.Text);
                        db.ChargeBalance(visitorID, balans);

                    }
                    else
                    {
                        MessageBox.Show("❌ قم بادخال الرصيد !");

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
            else
            {
                MessageBox.Show("❌ لم يتم العثور على البطاقة!");
            }





        }

        private void ChargeBalance_Load(object sender, EventArgs e)
        {

        }

        private void btnNext_Click(object sender, EventArgs e)
        {

        }

        private void button9_Click_1(object sender, EventArgs e)
        {
            Form1 form1 = new Form1();
            form1.Show();
            this.Hide();
        }
    }
}