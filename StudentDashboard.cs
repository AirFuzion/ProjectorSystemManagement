using MySql.Data.MySqlClient;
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
    public partial class StudentDashboard : UserControl
    {
        private const int TOTAL_PROJECTORS = 6;
        public StudentDashboard()
        {
            InitializeComponent();
            UpdateDashboardStats();
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            label7.Text = DateTime.Now.ToString("hh:mm:ss tt");  // e.g., 08:15:27 PM
            label8.Text = DateTime.Now.ToString("dddd, MMMM dd yyyy");  // e.g., Thursday, May 29 2025
        }

        private void StudentDashboard_Load(object sender, EventArgs e)
        {
            timer1.Start();

        }

        private void UpdateDashboardStats()
        {
            string connectionString = "server=localhost;user id=root;password=Banana@1504;database=classroom_management";

            using (MySqlConnection conn = new MySqlConnection(connectionString))
            {
                try
                {
                    conn.Open();

                    // Count accepted reservations
                    string acceptedQuery = "SELECT COUNT(*) FROM projectorreservation WHERE Status = 'Accepted'";
                    MySqlCommand acceptedCmd = new MySqlCommand(acceptedQuery, conn);
                    int acceptedCount = Convert.ToInt32(acceptedCmd.ExecuteScalar());

                    // Count denied reservations
                    string deniedQuery = "SELECT COUNT(*) FROM projectorreservation WHERE Status = 'Denied'";
                    MySqlCommand deniedCmd = new MySqlCommand(deniedQuery, conn);
                    int deniedCount = Convert.ToInt32(deniedCmd.ExecuteScalar());

                    // Calculate available projectors
                    int availableProjectors = TOTAL_PROJECTORS - acceptedCount;

                    // Display values in the dashboard
                    labelAccepted.Text = acceptedCount.ToString();
                    labelDenied.Text = deniedCount.ToString();
                    labelAvailable.Text = availableProjectors.ToString();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error: " + ex.Message);
                }
            }
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void btnLOAD_Click(object sender, EventArgs e)
        {
            string connStr = "server=localhost; port=3306; username=root; password=Banana@1504; database=classroom_management;";
            string query = @"SELECT 
                ReservationID, StudentsCode, StudentsName, R_date,
                DATE_FORMAT(StartTime, '%h:%i %p') AS StartTime,
                DATE_FORMAT(EndTime, '%h:%i %p') AS EndTime,
                Section, Professor, AdminID, Status, Projector
                FROM classroom_management.projectorreservation";

            try
            {
                using (MySqlConnection con = new MySqlConnection(connStr))
                {
                    con.Open();
                    MySqlDataAdapter adapter = new MySqlDataAdapter(query, con);
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dataGridView1.DataSource = dt;

                    foreach (DataGridViewRow row in dataGridView1.Rows)
                    {
                        if (row.Cells["StartTime"].Value is TimeSpan start)
                            row.Cells["StartTime"].Value = DateTime.Today.Add(start).ToString("hh:mm tt");

                        if (row.Cells["EndTime"].Value is TimeSpan end)
                            row.Cells["EndTime"].Value = DateTime.Today.Add(end).ToString("hh:mm tt");
                    }

                    dataGridView1.Columns["ReservationID"].DisplayIndex = 0;
                    dataGridView1.Columns["StudentsCode"].DisplayIndex = 1;
                    dataGridView1.Columns["StudentsName"].DisplayIndex = 2;
                    dataGridView1.Columns["R_date"].DisplayIndex = 3;
                    dataGridView1.Columns["StartTime"].DisplayIndex = 4;
                    dataGridView1.Columns["EndTime"].DisplayIndex = 5;
                    dataGridView1.Columns["Section"].DisplayIndex = 6;
                    dataGridView1.Columns["Professor"].DisplayIndex = 7;
                    dataGridView1.Columns["AdminID"].DisplayIndex = 8;
                    dataGridView1.Columns["Status"].DisplayIndex = 9;
                    dataGridView1.Columns["Projector"].DisplayIndex = 10;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading data: " + ex.Message);
            }
        }
    }
}
