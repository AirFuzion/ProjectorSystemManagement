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
using System.Text.RegularExpressions;

namespace ProjectorSystemManagement
{
    public partial class StudentRegister : Form
    {
        MySqlConnection con = new MySqlConnection(@"datasource=localhost; port=3306; username=root; password=Banana@1504");
        public StudentRegister()
        {
            InitializeComponent();
        }

        private void StudentRegister_Load(object sender, EventArgs e)
        {

        }
        private bool IsValidEmail(string email)
        {
            string pattern = @"^[^@\s]+@[^@\s]+\.[^@\s]+$";
            return Regex.IsMatch(email, pattern);
        }

        private void btnSaveInfo_Click(object sender, EventArgs e)
        {
            try
            {
                if (txtstudentcode.Text != "" && txtstudentname.Text != "" && txtemail.Text != "" && txtaddress.Text != "" && gender_info.Text != "" && b_date.Text != "" && txtpassword.Text != "" && txt_c_pass.Text != "")
                {

                    if (txtpassword.Text == txt_c_pass.Text)
                    {

                        if (!IsValidEmail(txtemail.Text))
                        {
                            MessageBox.Show("Invalid email format. Please enter a valid email address.", "Invalid Email", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            return;
                        }

                        int v = check(txtemail.Text);
                        if (v != 1)
                        {
                            con.Open();
                            string query = "INSERT INTO classroom_management.students " +
                                   "(StudentsCode, StudentsName, StudentsAddress, Gender, Birthday, Email, Password) " +
                                   "VALUES (@code, @name, @address, @gender, @birthday, @email, @password)";
                            MySqlCommand cmd = new MySqlCommand(query, con);
                            cmd.Parameters.AddWithValue("@code", txtstudentcode.Text);
                            cmd.Parameters.AddWithValue("@name", txtstudentname.Text);
                            cmd.Parameters.AddWithValue("@address", txtaddress.Text);
                            cmd.Parameters.AddWithValue("@gender", gender_info.Text);
                            cmd.Parameters.AddWithValue("@birthday", Convert.ToDateTime(b_date.Text));
                            cmd.Parameters.AddWithValue("@email", txtemail.Text);
                            cmd.Parameters.AddWithValue("@password", txtpassword.Text);
                            cmd.ExecuteNonQuery();
                            con.Close();
                            MessageBox.Show("Register Successfully!");
                            txtstudentcode.Text = "";
                            txtstudentname.Text = "";
                            txtaddress.Text = "";
                            gender_info.Text = "";
                            txtemail.Text = "";
                            txtpassword.Text = "";
                            txt_c_pass.Text = "";

                        }
                        else
                        {
                            MessageBox.Show("You are already registered!", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                        }

                    }
                    else
                    {
                        MessageBox.Show("Password does not match!");
                    }


                }
                else
                {
                    MessageBox.Show("Please fill in all fields. ");
                }

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);

            }

            int check(string email)
            {
                con.Open();
                string query = "SELECT COUNT(*) FROM classroom_management.students WHERE Email = @Email";
                MySqlCommand cmd = new MySqlCommand(query, con);
                cmd.Parameters.AddWithValue("@Email", email);
                int v = Convert.ToInt32(cmd.ExecuteScalar());
                con.Close();
                return v;

            }
        }

        private void show_c_password_CheckedChanged(object sender, EventArgs e)
        {
            if (show_c_password.Checked)
            {
                txtpassword.UseSystemPasswordChar = false;
                txt_c_pass.UseSystemPasswordChar = false;

            }
            else
            {
                txtpassword.UseSystemPasswordChar = true;
                txt_c_pass.UseSystemPasswordChar = true;

            }
        }

        private void BackToLogin_Click(object sender, EventArgs e)
        {
            StudentLogin studentLogin = new StudentLogin();
            this.Hide();
            studentLogin.Show();
        }

        private void StudentRegister_FormClosing(object sender, FormClosingEventArgs e)
        {
            Application.Exit();
        }

        private void label9_Click(object sender, EventArgs e)
        {

        }

        private void txt_c_pass_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
