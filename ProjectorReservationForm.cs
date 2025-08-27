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
    public partial class ProjectorReservationForm : UserControl
    {
        MySqlConnection con = new MySqlConnection(@"datasource=localhost; port=3306; username=root; password=Banana@1504");
        public ProjectorReservationForm()
        {
            InitializeComponent();

            txtStart.Format = DateTimePickerFormat.Time;
            txtEnd.Format = DateTimePickerFormat.Time;

            txtStart.ShowUpDown = true;
            txtEnd.ShowUpDown = true;
        }

        private void btnADD_Click(object sender, EventArgs e)
        {

            string query = "INSERT INTO classroom_management.projectorreservation(ReservationID, StudentsCode, StudentsName, R_date, Section, Professor, StartTime, EndTime) VALUES(@Reservation, @Code, @Name, @DateOfRegister, @Sec, @Prof, @Start, @End)";

            using (MySqlCommand cmd = new MySqlCommand(query, con))
            {
                cmd.Parameters.AddWithValue("@Reservation", txtReservation.Text);
                cmd.Parameters.AddWithValue("@Code", txtStudentID.Text);
                cmd.Parameters.AddWithValue("@Name", txtStudentName.Text);
                cmd.Parameters.AddWithValue("@DateOfRegister", Convert.ToDateTime(txtD_Register.Text));
                cmd.Parameters.AddWithValue("@Sec", txtSection.Text);
                cmd.Parameters.AddWithValue("@Prof", txtProfessor.Text);
                cmd.Parameters.AddWithValue("@Start", Convert.ToDateTime(txtStart.Text));
                cmd.Parameters.AddWithValue("@End", Convert.ToDateTime(txtEnd.Text));

                try
                {
                    if (con.State != ConnectionState.Open)
                        con.Open();

                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Successfully Saved!");
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error: " + ex.Message);
                }
                finally
                {
                    if (con.State == ConnectionState.Open)
                        con.Close();
                }



            }
        }

        private void btnUPDATE_Click(object sender, EventArgs e)
        {
            string query = "UPDATE classroom_management.projectorreservation SET StudentsName=@Name, R_Date=@DateOfRegister, Section=@Sec, Professor=@Prof, StartTime=@Start, EndTime=@End WHERE ReservationID=@Reservation";

            using (MySqlCommand cmd = new MySqlCommand(query, con))
            {
                cmd.Parameters.AddWithValue("@Name", txtStudentName.Text);
                cmd.Parameters.AddWithValue("@DateOfRegister", Convert.ToDateTime(txtD_Register.Text));
                cmd.Parameters.AddWithValue("@Sec", txtSection.Text);
                cmd.Parameters.AddWithValue("@Prof", txtProfessor.Text);
                cmd.Parameters.AddWithValue("@Reservation", txtReservation.Text);
                cmd.Parameters.AddWithValue("@Start", Convert.ToDateTime(txtStart.Text));
                cmd.Parameters.AddWithValue("@End", Convert.ToDateTime(txtEnd.Text));

                try
                {
                    if (con.State != ConnectionState.Open)
                        con.Open();

                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Record has been updated successfully!");
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error: " + ex.Message);
                }
                finally
                {
                    if (con.State == ConnectionState.Open)
                        con.Close();
                }
            }
        }

        private void btnDELETE_Click(object sender, EventArgs e)
        {
            string query = "DELETE FROM classroom_management.projectorreservation WHERE ReservationID=@Reservation";
            using (MySqlCommand cmd = new MySqlCommand(query, con))
            {
                cmd.Parameters.AddWithValue("@Reservation", txtReservation.Text);
                try
                {
                    if (con.State != ConnectionState.Open)
                        con.Open();

                    int rowsAffected = cmd.ExecuteNonQuery();
                    if (rowsAffected > 0)
                        MessageBox.Show("Data has been successfully deleted!");
                    else
                        MessageBox.Show("No record found to delete.");
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error: " + ex.Message);
                }
                finally
                {
                    if (con.State == ConnectionState.Open)
                        con.Close();
                }
            }
        }

        private void btnL_DATA_Click(object sender, EventArgs e)
        {
            string query = @"SELECT 
                ReservationID, StudentsCode, StudentsName, R_date,
                DATE_FORMAT(StartTime, '%h:%i %p') AS StartTime,
                DATE_FORMAT(EndTime, '%h:%i %p') AS EndTime,
                Section, Professor, AdminID, Status, Projector
                FROM classroom_management.projectorreservation";

            MySqlCommand cmd = new MySqlCommand(query, con);
            MySqlDataAdapter da = new MySqlDataAdapter();
            da.SelectCommand = cmd;
            DataTable dt = new DataTable();
            da.Fill(dt);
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

        private void label1_Click(object sender, EventArgs e)
        {

        }
    }
}
