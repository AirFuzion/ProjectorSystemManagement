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
    public partial class AdminHUB : Form
    {
        private AdminDashboard Dashboard;
        private ReservationList reservationlist;
        private int _adminID;
        public AdminHUB(int adminID)
        {
            InitializeComponent();
            _adminID = adminID;
        }

        private void AdminHUB_FormClosing(object sender, FormClosingEventArgs e)
        {
            Application.Exit();
        }

        private void adminDashboard_Click(object sender, EventArgs e)
        {
            Dashboard.BringToFront();
        }

        private void reservationList_Click(object sender, EventArgs e)
        {
            reservationlist.BringToFront();
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            DialogResult check = MessageBox.Show("Are you sure you want to quit?", "Confrimation Message", MessageBoxButtons.YesNo, MessageBoxIcon.Question);


            if (check == DialogResult.Yes)
            {
                AdminLogin login = new AdminLogin();
                login.Show();
                this.Hide();
            }
        }

        private void AdminHUB_Load(object sender, EventArgs e)
        {
            Dashboard = new AdminDashboard();
            reservationlist = new ReservationList(_adminID);
            // Add them to the panel
            panelMain.Controls.Add(Dashboard);
            panelMain.Controls.Add(reservationlist);

            // Dock them to fill the panel
            Dashboard.Dock = DockStyle.Fill;
            reservationlist.Dock = DockStyle.Fill;

            // Show dashboard by default
            Dashboard.BringToFront();
        }
    }
}
