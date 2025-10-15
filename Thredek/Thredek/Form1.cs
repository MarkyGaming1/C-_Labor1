using System.Windows.Forms.VisualStyles;
using System.Drawing;
namespace Thredek
{
    public partial class Form1 : Form
    {
        private const int MOVEMENT_STEP = 40;
        public Form1()
        {
            InitializeComponent();
            //this.Paint += Form1_Paint;
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Location = new Point(this.Location.X, this.Location.Y - MOVEMENT_STEP);
            textBox1.Clear();
            textBox1.Text = "Up button pressed";
        }

        private void button3_Click(object sender, EventArgs e)
        {
            this.Location = new Point(this.Location.X - MOVEMENT_STEP, this.Location.Y);
            textBox1.Clear();
            textBox1.Text = "Left button pressed";
        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.Location = new Point(this.Location.X, this.Location.Y + MOVEMENT_STEP);
            textBox1.Clear();
            textBox1.Text = "Down button pressed";
        }

        private void button4_Click(object sender, EventArgs e)
        {
            this.Location = new Point(this.Location.X + MOVEMENT_STEP, this.Location.Y);
            textBox1.Clear();
            textBox1.Text = "Right button pressed";
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            if (textBox1.BackColor == Color.Red)
            {
                textBox1.BackColor = Color.Blue;
            }
            else
            {
                textBox1.BackColor = Color.Red;
            }
        }

        private void button5_Click(object sender, EventArgs e)
        {
            timer1.Interval = 300;
            timer1.Start();
            Button7.BackColor = Color.Green;
            textBox1.Clear();


        }

        private void button6_Click(object sender, EventArgs e)
        {
            timer1.Stop();
            Button7.BackColor = Color.Red;
            textBox1.BackColor = Color.White;

        }
        private void Form1_Load(object sender, EventArgs e)
        {
            // This method will be called when the form loads.
            // Add any initialization code here if needed.
        }

        private void Button7_Click(object sender, EventArgs e)
        {

        }
        int rtime = 10;
        private void button8_Click(object sender, EventArgs e)
        {
            textBox2.Text = rtime.ToString();
            timer2.Start();
        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }
        private void timer2_Tick(object sender, EventArgs e)
        {
            rtime--;
            textBox2.Text = rtime.ToString();
            if (rtime == 0)
            {
                timer2.Stop();
                System.Media.SystemSounds.Beep.Play();
                MessageBox.Show("Time is up!");
                rtime = 10; // Reset the timer for next use
            }
        }

        private void button9_Click(object sender, EventArgs e)
        {
            timer2.Stop();
        }

        private void button10_Click(object sender, EventArgs e)
        {
            Form2 newForm = new Form2();
            newForm.ShowDialog();
        }

        private void button11_Click(object sender, EventArgs e)
        {
            Form3 newForm = new Form3();
            newForm.ShowDialog();
        }
    }
}
