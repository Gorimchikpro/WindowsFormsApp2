using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsApp2
{
    public partial class Form1 : Form
    {
        private Random random = new Random();

        public Form1()
        {
            InitializeComponent();
        }

        private void EscapeButton_MouseMove(object sender, MouseEventArgs e)
        {
            int newX = random.Next(10, this.ClientSize.Width - escapeButton.Width - 10);
            int newY = random.Next(10, this.ClientSize.Height - escapeButton.Height - 10);
            escapeButton.Location = new Point(newX, newY);
        }
    }
}
