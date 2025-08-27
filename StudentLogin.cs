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
    public partial class StudentLogin : Form
    {
        MySqlConnection con = new MySqlConnection(@"datasource=localhost; port=3306; username=root; password=Banana@1504");

        public StudentLogin()
        {
            InitializeComponent();
        }

        private void StudentLogin_Load(object sender, EventArgs e)
        {

        }

        private void showpassword_CheckedChanged(object sender, EventArgs e)
        {
            if (showpassword.Checked)
            {
                txtpassword.UseSystemPasswordChar = false;
            }
            else
            {
                txtpassword.UseSystemPasswordChar = true;
            }
        }

        private void btnSignIn_Click(object sender, EventArgs e)
        {
            StudentRegister studentRegister = new StudentRegister();
            this.Hide();
            studentRegister.Show();
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            if (txtstudentcode.Text != "" && txtstudentname.Text != "" && txtpassword.Text != "")
            {
                string query = "SELECT COUNT(*) FROM classroom_management.students WHERE StudentsCode = @code AND StudentsName = @name AND Password = @password";

                con.Open();
                MySqlCommand command = new MySqlCommand(query, con);
                command.Parameters.AddWithValue("@code", txtstudentcode.Text);
                command.Parameters.AddWithValue("@name", txtstudentname.Text);
                command.Parameters.AddWithValue("@password", txtpassword.Text);

                int v = Convert.ToInt32(command.ExecuteScalar());
                con.Close();

                if (v == 1)
                {
                    StudentHUB studentHUB = new StudentHUB();
                    this.Hide();
                    studentHUB.Show();
                }
                else
                {
                    MessageBox.Show("Error: Invalid username or password!", "Error");
                }
            }
            else
            {
                MessageBox.Show("Please fill in all fields.");
            }
        }

        private void StudentLogin_FormClosing(object sender, FormClosingEventArgs e)
        {
            Application.Exit();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void txtstudentcode_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtstudentname_TextChanged(object sender, EventArgs e)
        {

        }


        private void backButton_Click(object sender, EventArgs e)
        {
            AdminOrStudent backToHUB = new AdminOrStudent();
            backToHUB.Show();
            this.Hide();
        }

    }
}

