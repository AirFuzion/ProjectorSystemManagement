using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace ProjectorSystemManagement
{
    public partial class ReservationList : UserControl
    {
        private int _adminID;
        public ReservationList(int adminID)
        {
            InitializeComponent();
            _adminID = adminID;
        }

     
        private void LoadData()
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

        private void btnL_DATA_Click(object sender, EventArgs e)
        {
            LoadData();
        }

        private void btnACCEPT_Click(object sender, EventArgs e)
        {
            string connStr = "server=localhost; port=3306; username=root; password=Banana@1504; database=classroom_management;";
            string reservationId = txtReservation.Text.Trim();
            string projector = comboProjector.SelectedItem?.ToString();


            if (!string.IsNullOrEmpty(reservationId) && !string.IsNullOrEmpty(projector))
            {
                try
                {
                    using (MySqlConnection con = new MySqlConnection(connStr))
                    {
                        con.Open();
                        string query = "UPDATE projectorreservation SET Status = 'Accepted', Projector = @projector, AdminID = @adminID WHERE ReservationID = @id";
                        MySqlCommand cmd = new MySqlCommand(query, con);
                        cmd.Parameters.AddWithValue("@id", reservationId);
                        cmd.Parameters.AddWithValue("@projector", projector);
                        cmd.Parameters.AddWithValue("@adminID", _adminID);
                        int rowsAffected = cmd.ExecuteNonQuery();

                        if (rowsAffected > 0)
                        {
                            MessageBox.Show("Reservation Accepted and Projector Assigned.");
                            LoadData();
                        }
                        else
                        {
                            MessageBox.Show("Reservation ID not found.");
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error accepting request: " + ex.Message);
                }
            }
            else
            {
                MessageBox.Show("Please enter a reservation ID and select a projector.");
            }
        }

        private void btnDENY_Click(object sender, EventArgs e)
        {
            string connStr = "server=localhost; port=3306; username=root; password=Banana@1504; database=classroom_management;";
            string reservationId = txtReservation.Text.Trim();
            string projector = comboProjector.SelectedItem?.ToString();

            if (!string.IsNullOrEmpty(reservationId) && !string.IsNullOrEmpty(projector))
            {
                try
                {
                    using (MySqlConnection conn = new MySqlConnection(connStr))
                    {
                        conn.Open();
                        string query = "UPDATE projectorreservation SET Status = 'Denied', Projector = @projector, AdminID = @adminID WHERE ReservationID = @id";
                        MySqlCommand cmd = new MySqlCommand(query, conn);
                        cmd.Parameters.AddWithValue("@id", reservationId);
                        cmd.Parameters.AddWithValue("@projector", projector);
                        cmd.Parameters.AddWithValue("@adminID", _adminID);
                        int rowsAffected = cmd.ExecuteNonQuery();

                        if (rowsAffected > 0)
                        {
                            MessageBox.Show("Reservation Denied.");
                            LoadData();
                        }
                        else
                        {
                            MessageBox.Show("Reservation ID not found.");
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error denying request: " + ex.Message);
                }
            }
            else
            {
                MessageBox.Show("Please enter a reservation ID.");
            }

        }

        private void btnDELETE_Click(object sender, EventArgs e)
        {
            string connStr = "server=localhost; port=3306; username=root; password=Banana@1504; database=classroom_management;";
            string reservationId = txtReservation.Text.Trim();

            if (!string.IsNullOrEmpty(reservationId))
            {
                DialogResult result = MessageBox.Show("Are you sure you want to delete this reservation?", "Confirm Delete", MessageBoxButtons.YesNo);
                if (result == DialogResult.Yes)
                {
                    try
                    {
                        using (MySqlConnection conn = new MySqlConnection(connStr))
                        {
                            conn.Open();
                            string query = "DELETE FROM projectorreservation WHERE ReservationID = @id";
                            MySqlCommand cmd = new MySqlCommand(query, conn);
                            cmd.Parameters.AddWithValue("@id", reservationId);
                            int rowsAffected = cmd.ExecuteNonQuery();

                            if (rowsAffected > 0)
                            {
                                MessageBox.Show("Reservation deleted.");
                                LoadData();
                            }
                            else
                            {
                                MessageBox.Show("Reservation ID not found.");
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Error deleting request: " + ex.Message);
                    }
                }
            }
            else
            {
                MessageBox.Show("Please enter a reservation ID.");
            }
        }

        private void ReservationList_Load(object sender, EventArgs e)
        {

        }

        private void txtReservation_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
