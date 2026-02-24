using AForge.Video.DirectShow;
using AForge.Video;
using System;
using System.Data;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using ZXing.Windows.Compatibility;
using ZXing;
using System.Data.SqlClient;
using Org.BouncyCastle.Math;

namespace ParkSystem
{
    public partial class altergame : Form
    {
        private Database db;
        private DataTable rides = new DataTable();
        private int currentRideIndex = 0;
        private FilterInfoCollection? videoDevices;
        private VideoCaptureDevice? videoSource;
        private byte[] imageData;


        public altergame()
        {
            InitializeComponent();
            db = new Database();
            LoadRides();
            DisplayRide();
            videoDevices = new FilterInfoCollection(FilterCategory.VideoInputDevice);
        }
        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtRideID.Text))
            {
                MessageBox.Show("الرجاء تحديد لعبة للحذف");
                return;
            }

            var confirmResult = MessageBox.Show(
                "هل أنت متأكد من حذف هذه اللعبة؟",
                "تأكيد الحذف",
                MessageBoxButtons.YesNo
            );

            if (confirmResult == DialogResult.Yes)
            {
                try
                {
                    bool success = db.DeleteRideById(Convert.ToInt32(txtRideID.Text));

                    if (success)
                    {
                        MessageBox.Show("تم الحذف بنجاح!");
                        LoadRides();
                        currentRideIndex = Math.Clamp(currentRideIndex, 0, rides.Rows.Count - 1);
                        DisplayRide();
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"خطأ في الحذف: {ex.Message}");
                }
            }
        }

        private byte[]? GetImageBytes()
        {
            // إذا لم يتم اختيار صورة جديدة، نرجع null
            if (pictureBoxRide.Image == null)
            {
                return null;
            }

            try
            {
                using (MemoryStream ms = new MemoryStream())
                {
                    // حفظ الصورة في MemoryStream بتنسيق JPEG
                    pictureBoxRide.Image.Save(ms, System.Drawing.Imaging.ImageFormat.Jpeg);
                    return ms.ToArray(); // إرجاع بيانات الصورة كمصفوفة بايت
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("خطأ في تحويل الصورة إلى بايت: " + ex.Message);
                return null;
            }
        }
        private bool IsImageValid(Image image)
        {
            try
            {
                // محاولة إنشاء نسخة من الصورة للتحقق من صحتها
                using (Bitmap bmp = new Bitmap(image))
                {
                    return true; // الصورة صالحة
                }
            }
            catch
            {
                return false; // الصورة غير صالحة
            }
        }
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
                    txtRideID.Text = ride["RideID"].ToString(); // تمت إضافته
                    txtRideName.Text = ride["RideName"].ToString();
                    txtRideType.Text = ride["RideType"].ToString();
                    txtCost.Text = ride["Cost"].ToString();
                    txtMaxCapacity.Text = ride["MaxCapacity"].ToString();
                    txtStatus.Text = ride["Status"].ToString();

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
                        pictureBoxRide.Image = null;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("حدث خطأ أثناء عرض البيانات: " + ex.Message);
            }
        }

        private void btnPrevious_Click(object sender, EventArgs e)
        {
            if (rides.Rows.Count > 0)
            {
                currentRideIndex = (currentRideIndex - 1 + rides.Rows.Count) % rides.Rows.Count;
                DisplayRide();
            }
        }

        private void btnNext_Click_1(object sender, EventArgs e)
        {
            if (rides.Rows.Count > 0)
            {
                currentRideIndex = (currentRideIndex + 1) % rides.Rows.Count;
                DisplayRide();
            }
        }


        private void btnEdit_Click(object sender, EventArgs e)
        {

            if (string.IsNullOrEmpty(txtRideID.Text))
            {
                MessageBox.Show("الرجاء تحديد لعبة لتعديلها");
                return;
            }

            try
            {
                int rideID = Convert.ToInt32(txtRideID.Text);
                string rideName = txtRideName.Text;
                string rideType = txtRideType.Text;
                decimal cost = Convert.ToDecimal(txtCost.Text);
                int maxCapacity = Convert.ToInt32(txtMaxCapacity.Text);
                string status = txtStatus.Text;

                // الحصول على بيانات الصورة (إذا تم اختيار صورة جديدة)
                byte[] imageData = GetImageBytes();

                bool success = db.UpdateRideDetails(rideID, rideName, rideType, cost, maxCapacity, status, imageData);

                if (success)
                {
                    MessageBox.Show("تم التحديث بنجاح!");
                    LoadRides();
                    DisplayRide();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"خطأ في التعديل: {ex.Message}");
            }

        }
        private void pictureBoxRide_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog openFileDialog = new OpenFileDialog())
            {
                openFileDialog.Filter = "Image Files|*.jpg;*.jpeg;*.png;*.bmp";
                if (openFileDialog.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        // تحميل الصورة المختارة
                        pictureBoxRide.Image = Image.FromFile(openFileDialog.FileName);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("خطأ في تحميل الصورة: " + ex.Message);
                    }
                }
            }
        }

        private void altergame_Load(object sender, EventArgs e)
        {
            txtRideID.Visible = false;
        }

        private void button9_Click(object sender, EventArgs e)
        {
            morr morr = new morr();
            morr.Show();
            this.Hide();

        }
    }
}

