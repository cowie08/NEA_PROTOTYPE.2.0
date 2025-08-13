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
    public partial class MainMenuForm : Form
    {
        public MainMenuForm()
        {
            InitializeComponent();
        }

        private void btnViewUsers_Click(object sender, EventArgs e)
        {
            try
            {
                string dbPath = "Data Source=football.db";
                using (var con = new SQLiteConnection(dbPath))
                {
                    con.Open();
                    string sql = "SELECT username, firstName, surname, email, phone, beenBefore FROM users";
                    using (var da = new SQLiteDataAdapter(sql, con))
                    {
                        DataTable dt = new DataTable();
                        da.Fill(dt);
                        DataGridViewUsers.DataSource = dt;
                        DataGridViewUsers.Visible = true;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("ERROR (data cannot be loaded) " + ex.Message);
            }
        }

        private void btnVuewChart_Click(object sender, EventArgs e)
        {
            try
            {
                string dbPath = "Data Source=football.db";
                using (var con = new SQLiteConnection(dbPath))
                {
                    con.Open();
                    string sql = "SELECT beenBefore, COUNT(*) FROM users GROUP BY beenBefore";
                    using (var cmd = new SQLiteCommand(sql, con))
                    {
                        using (var reader = cmd.ExecuteReader())
                        {
                            AttendanceChart.Series.Clear();
                            AttendanceChart.Series.Add("Attendance");
                            AttendanceChart.Series["Attendance"].ChartType = System.Windows.Forms.DataVisualization.Charting.SeriesChartType.Pie;

                            while (reader.Read())
                            {
                                var rawValue = reader.GetValue(0);
                                string beenBeforeStr = rawValue.ToString();
                                int beenBefore;

                                if (beenBeforeStr.Equals("Yes", StringComparison.OrdinalIgnoreCase))
                                    beenBefore = 1;
                                else if (beenBeforeStr.Equals("No", StringComparison.OrdinalIgnoreCase))
                                    beenBefore = 0;
                                else
                                    beenBefore = Convert.ToInt32(beenBeforeStr); // fallback if numeric

                                int count = Convert.ToInt32(reader.GetValue(1));

                                string label = beenBefore == 1 ? "Been Before" : "Never Been Before";
                                AttendanceChart.Series["Attendance"].Points.AddXY(label, count);
                            }
                        }
                    }
                }

                AttendanceChart.Visible = true;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading chart: " + ex.Message);
            }
        }

        private void btnCloseProgram_Click(object sender, EventArgs e)
        {
            Application.Exit();

        }
    }
}
