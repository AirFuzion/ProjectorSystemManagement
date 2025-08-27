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
    public partial class AdminLogin : Form
    {
        MySqlConnection con = new MySqlConnection(@"datasource=localhost; port=3306; username=root; password=Banana@1504");
        public AdminLogin()
        {
            InitializeComponent();
        }

        private void AdminLogin_Load(object sender, EventArgs e)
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

        private void Loginbtn_Click(object sender, EventArgs e)
        {
            try
            {
                con.Open();

                string loginQuery = "SELECT AdminID FROM classroom_management.admin WHERE Username = @username AND Password = @password";
                MySqlCommand cmd = new MySqlCommand(loginQuery, con);
                cmd.Parameters.AddWithValue("@username", txtusername.Text);
                cmd.Parameters.AddWithValue("@password", txtpassword.Text);

                object result = cmd.ExecuteScalar(); 

                if (result != null)
                {
                    int adminID = Convert.ToInt32(result);

                    AdminHUB admin = new AdminHUB(adminID); 
                    admin.Show();
                    this.Hide();
                }
                else
                {
                    MessageBox.Show("Invalid username or password. Please try again.");
                }

                con.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void AdminLogin_FormClosing(object sender, FormClosingEventArgs e)
        {
            Application.Exit();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            AdminOrStudent backToHUB = new AdminOrStudent();
            backToHUB.Show();
            this.Hide();
        }
    }
}
