namespace ParkSystem
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void flowLayoutPanel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void button5_Click(object sender, EventArgs e)
        {
            morr morr = new morr(); 
            morr.Show();
            this.Hide();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Form2 form2 = new Form2();
            form2.Show();
            this.Hide();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            PLay PLay = new PLay();
            PLay.Show();
            this.Hide();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            Allgames all = new Allgames();
            all.Show();
            this.Hide();
        }

        private void button7_Click(object sender, EventArgs e)
        {
            Addgame add = new Addgame();
            add.Show();
            this.Hide();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            ChargeBalance chargeBalance = new ChargeBalance();
            chargeBalance.Show();
            this.Hide();
        }

        private void button8_Click(object sender, EventArgs e)
        {
            Allgames all = new Allgames();
            all.Show();
            this.Hide();
        }

        private void button6_Click(object sender, EventArgs e)
        {
            adminstarator adminstarator = new adminstarator();
            adminstarator.Show();
            this.Hide();
        }
    }
}
