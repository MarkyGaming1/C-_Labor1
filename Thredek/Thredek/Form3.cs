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
    
    public partial class Form3 : Form
    {
        
        public Form3()
        {
            InitializeComponent();
        }
    
        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void button4_Click(object sender, EventArgs e)
        {
           // Point currentPos = labelToMove.Location;
           // int newX = currentPos.X + STEP_SIZE;
           // labelToMove.Location = new Point(newX, currentPos.Y);
        }

        private void button3_Click(object sender, EventArgs e)
        {
            //Point currentPos = labelToMove.Location;
           // int newX = currentPos.X - STEP_SIZE;
           // labelToMove.Location = new Point(newX, currentPos.Y);
        }

        private void button2_Click(object sender, EventArgs e)
        {
           // Point currentPos = labelToMove.Location;
           // int newY = currentPos.Y + STEP_SIZE;
           // labelToMove.Location = new Point(currentPos.X, newY);
        }

        private void button1_Click(object sender, EventArgs e)
        {
           // Point currentPos.Y - STEP_SIZE;
           // Point newPos = new Point(currentPos.X, newY);
           // labelToMove.Location = newPos;
        }
 
    }
    
}
   
