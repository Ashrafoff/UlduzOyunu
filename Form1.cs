using System;
using System.Drawing;
using System.Windows.Forms;

namespace UlduzOyunu
{
    public partial class Form1 : Form
    {
        int xal = 0;
        int vaxt = 30;
        Random rnd = new Random();

        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            xal = 0;
            vaxt = 30;
            label1.Text = "Xal: 0";
            label2.Text = "Vaxt: 30";

            button1.Enabled = false;
            button2.Visible = true;

            YeriniDeyis();
            timer1.Start();
            timer2.Start();
        }

        private void YeriniDeyis()
        {
            int maxX = this.ClientSize.Width - button2.Width;
            int minY = 60;
            int maxY = this.ClientSize.Height - button2.Height;

            int x = rnd.Next(0, maxX);
            int y = rnd.Next(minY, maxY);

            button2.Location = new Point(x, y);
        }

        private void timer2_Tick(object sender, EventArgs e)
        {
            YeriniDeyis();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            xal++;
            label1.Text = "Xal: " + xal;

            timer2.Stop();
            YeriniDeyis();
            timer2.Start();
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            vaxt--;
            label2.Text = "Vaxt: " + vaxt;

            if (vaxt == 0)
            {
                timer1.Stop();
                timer2.Stop();
                button2.Visible = false;
                button1.Enabled = true;

                MessageBox.Show("Oyun bitdi! Topladığınız xal: " + xal, "Nəticə", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }
    }
}