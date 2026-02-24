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
    public partial class QRcode : Form
    {

        public QRcode()
        {
            InitializeComponent();
        }

        private void QRcode_Load(object sender, EventArgs e)
        {
            timer1.Interval = 4000;
            timer1.Tick += Timer_Tick;
            timer1.Start();
        }

        private void Timer_Tick(object sender, EventArgs e)
        {
            timer1.Stop(); 
            this.Hide(); 

            Form1 form1 = new Form1();
            form1.Show();
        }
    }
}
