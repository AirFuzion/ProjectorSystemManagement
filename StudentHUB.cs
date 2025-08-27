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
    public partial class StudentHUB : Form
    {
        private StudentDashboard studentDashboard; 
        private ProjectorReservationForm projectorReservationForm;
        public StudentHUB()
        {
            InitializeComponent();
        }

        private void StudentHUB_Load(object sender, EventArgs e)
        {
            studentDashboard = new StudentDashboard();
            projectorReservationForm = new ProjectorReservationForm();

            // Add them to the panel
            panelMain.Controls.Add(studentDashboard);
            panelMain.Controls.Add(projectorReservationForm);

            // Dock them to fill the panel
            studentDashboard.Dock = DockStyle.Fill;
            projectorReservationForm.Dock = DockStyle.Fill;

            // Show dashboard by default
            studentDashboard.BringToFront();
        }


        private void btnDashboard_Click(object sender, EventArgs e)
        {
            studentDashboard.BringToFront();
        }

        private void btnProjectorReserve_Click(object sender, EventArgs e)
        {
            projectorReservationForm.BringToFront();
        }

        private void logout_Click(object sender, EventArgs e)
        {
            DialogResult check = MessageBox.Show("Are you sure you want to quit?", "Confrimation Message", MessageBoxButtons.YesNo, MessageBoxIcon.Question);


            if (check == DialogResult.Yes)
            {
                StudentLogin login = new StudentLogin();
                login.Show();
                this.Hide();
            }
        }

        private void StudentHUB_FormClosing(object sender, FormClosingEventArgs e)
        {
            Application.Exit();
        }

        private void button2_Click(object sender, EventArgs e)
        {

        }
    }
}
