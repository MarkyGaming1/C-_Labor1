using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Thredek
{
    public partial class Form2 : Form
    {
        public Form2()
        {
            InitializeComponent();
            this.Paint += Form1_Paint;
        }
        private bool drawSquare = false;

        private void Form1_Paint(object sender, PaintEventArgs e)
        {
            if (drawSquare)
            {
                using (Pen myPen = new Pen(Color.Firebrick,11))
                {
                    e.Graphics.DrawRectangle(myPen, 350, 150, 100, 100);
                }
            }
        }
        private void button1_Click(object sender, EventArgs e)
        {
            drawSquare = true;
            this.Invalidate();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            drawSquare = false;
            this.Invalidate();
        }
    }
}
