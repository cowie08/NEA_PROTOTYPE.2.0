using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SQLite;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace NEA_PROTOTYPE._2._0
{
    public partial class SignUpForm : Form
    {
        public SignUpForm()
        {
            InitializeComponent();
        }

        private void textBox4_TextChanged(object sender, EventArgs e)
        {

        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void btnExitSignUP_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text.Trim();
            string firstName = txtFirstName.Text.Trim();
            string surname = txtSurname.Text.Trim();
            string email = txtEmail.Text.Trim();
            string phone = txtPhonenum.Text.Trim();
            bool beenBefore = chkBeentoAgameBefore.Checked;

            if (string.IsNullOrEmpty(username) ||
                string.IsNullOrEmpty(password) ||
                string.IsNullOrEmpty(firstName) ||
                string.IsNullOrEmpty(surname) ||
                string.IsNullOrEmpty(email) ||
                string.IsNullOrEmpty(phone))
            {
                MessageBox.Show("All field need to be filled in.");
                return;
            }

            try
            {
                
                string dbPath = "Data Source=football.db";
                using (var con = new SQLiteConnection(dbPath))
                {
                    con.Open();
                    string sql = "INSERT INTO users (username, password, firstName, surname, email, phone, beenBefore) " +
                                 "VALUES (@username, @password, @firstName, @surname, @email, @phone, @beenBefore)";
                    using (var cmd = new SQLiteCommand(sql, con))
                    {
                        cmd.Parameters.AddWithValue("@username", username);
                        cmd.Parameters.AddWithValue("@password", password);
                        cmd.Parameters.AddWithValue("@firstName", firstName);
                        cmd.Parameters.AddWithValue("@surname", surname);
                        cmd.Parameters.AddWithValue("@email", email);
                        cmd.Parameters.AddWithValue("@phone", phone);
                        cmd.Parameters.AddWithValue("@beenBefore", beenBefore ? "Yes" : "No");
                        cmd.ExecuteNonQuery();
                    }
                    con.Close();
                }

                MessageBox.Show("Your account has been created SUCCESSFULLY");
                this.Close();
            }

            catch (Exception ex)
            {
                MessageBox.Show("ERROR " + ex.Message);
            }
        }

        private void SignUpForm_Load(object sender, EventArgs e)
        {

        }
    }
}

    
    

