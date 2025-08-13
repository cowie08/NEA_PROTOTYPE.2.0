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
    public partial class LogInForm : Form
    {
        public LogInForm()
        {
            InitializeComponent();
        }

        private void btnLogIn_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text.Trim();

            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Please re-enter username and password");
                return;
            }

            try
            {
                string dbPath = "Data Source=football.db";
                using (var con = new SQLiteConnection(dbPath))
                {
                    con.Open();
                    string sql = "SELECT password FROM users WHERE username = @username";
                    using (var cmd = new SQLiteCommand(sql, con))
                    {
                        cmd.Parameters.AddWithValue("@username", username);
                        var result = cmd.ExecuteScalar();

                        if (result != null)
                        {
                            string storedPassword = result.ToString();
                            if (storedPassword == password)
                            {

                                MessageBox.Show("Login is successful!");

                                MainMenuForm menu = new MainMenuForm();
                                menu.Show();

                                
                                this.Close();
                            }
                            else
                            {
                                MessageBox.Show("INCORRECT PASSWORD");
                            }
                        }
                        else
                        {
                            MessageBox.Show("Username cannot be found!");
                        }
                    }
                    con.Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("ERROR " + ex.Message);
            }
        }

        private void btnExitLogIn_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
