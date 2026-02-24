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
    public partial class morr : Form
    {
        public morr()
        {
            InitializeComponent();
        }

        private void button9_Click(object sender, EventArgs e)
        {
            Form1 form1 = new Form1();
            form1.Show();
            this.Hide();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            Addgame addgame = new Addgame();
            addgame.Show();
            this.Hide();
        }

        private void button8_Click(object sender, EventArgs e)
        {
            delgame delgame = new delgame();
            delgame.Show();
            this.Hide();
        }

        private void button7_Click(object sender, EventArgs e)
        {
            altergame altergame = new altergame();
            altergame.Show();
            this.Hide();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            Allgames allgames = new Allgames();
            allgames.Show();
            this.Hide();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            GetBalanceToVistor getBalanceToVistor = new GetBalanceToVistor();
            getBalanceToVistor.Show();
            this.Hide();
        }
    }
}
