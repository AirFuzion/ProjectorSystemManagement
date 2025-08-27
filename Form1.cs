using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ProjectorSystemManagement
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            progressBar1.Minimum = 0;
            progressBar1.Maximum = 100;
            progressBar1.Value = 0;

            timer1.Interval = 10; // faster ticks
            timer1.Start();
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            if (progressBar1.Value < progressBar1.Maximum)
            {
                progressBar1.Value += 1;  // increase by more for faster speed
                label1.Text = progressBar1.Value + "%";
            }
            else
            {
                timer1.Stop();
                AdminOrStudent adminOrStudent = new AdminOrStudent();
                this.Hide(); // optional, gives smoother transition
                adminOrStudent.FormClosed += (s, args) => this.Close(); // ensures app exits when AdminOrStudent closes
                adminOrStudent.Show();
            }
        }


        private void Form1_FormClosing(object sender, FormClosingEventArgs e)
        {
            Application.Exit(); // cleanly closes the whole app
        }



        private void progressBar1_Click(object sender, EventArgs e)
        {

        }

        private void Form1_FormClosing_1(object sender, FormClosingEventArgs e)
        {
            Application.Exit();
        }
    }
}

