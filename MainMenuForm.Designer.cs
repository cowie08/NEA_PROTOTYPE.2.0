namespace NEA_PROTOTYPE._2._0
{
    partial class MainMenuForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea1 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend legend1 = new System.Windows.Forms.DataVisualization.Charting.Legend();
            System.Windows.Forms.DataVisualization.Charting.Series series1 = new System.Windows.Forms.DataVisualization.Charting.Series();
            this.lblMainMenu = new System.Windows.Forms.Label();
            this.gb_mainmenu = new System.Windows.Forms.GroupBox();
            this.btnViewUsers = new System.Windows.Forms.Button();
            this.btnVuewChart = new System.Windows.Forms.Button();
            this.btnCloseProgram = new System.Windows.Forms.Button();
            this.DataGridViewUsers = new System.Windows.Forms.DataGridView();
            this.AttendanceChart = new System.Windows.Forms.DataVisualization.Charting.Chart();
            this.gb_mainmenu.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.DataGridViewUsers)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.AttendanceChart)).BeginInit();
            this.SuspendLayout();
            // 
            // lblMainMenu
            // 
            this.lblMainMenu.AutoSize = true;
            this.lblMainMenu.Font = new System.Drawing.Font("Microsoft Sans Serif", 20.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblMainMenu.Location = new System.Drawing.Point(61, 25);
            this.lblMainMenu.Name = "lblMainMenu";
            this.lblMainMenu.Size = new System.Drawing.Size(511, 31);
            this.lblMainMenu.TabIndex = 0;
            this.lblMainMenu.Text = "Welcome to Football Ticketing System";
            // 
            // gb_mainmenu
            // 
            this.gb_mainmenu.BackColor = System.Drawing.Color.White;
            this.gb_mainmenu.Controls.Add(this.AttendanceChart);
            this.gb_mainmenu.Controls.Add(this.btnCloseProgram);
            this.gb_mainmenu.Controls.Add(this.DataGridViewUsers);
            this.gb_mainmenu.Controls.Add(this.btnVuewChart);
            this.gb_mainmenu.Controls.Add(this.btnViewUsers);
            this.gb_mainmenu.Controls.Add(this.lblMainMenu);
            this.gb_mainmenu.Location = new System.Drawing.Point(82, 22);
            this.gb_mainmenu.Name = "gb_mainmenu";
            this.gb_mainmenu.Size = new System.Drawing.Size(638, 416);
            this.gb_mainmenu.TabIndex = 1;
            this.gb_mainmenu.TabStop = false;
            // 
            // btnViewUsers
            // 
            this.btnViewUsers.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnViewUsers.Location = new System.Drawing.Point(54, 91);
            this.btnViewUsers.Name = "btnViewUsers";
            this.btnViewUsers.Size = new System.Drawing.Size(240, 84);
            this.btnViewUsers.TabIndex = 1;
            this.btnViewUsers.Text = "View Users";
            this.btnViewUsers.UseVisualStyleBackColor = true;
            this.btnViewUsers.Click += new System.EventHandler(this.btnViewUsers_Click);
            // 
            // btnVuewChart
            // 
            this.btnVuewChart.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnVuewChart.Location = new System.Drawing.Point(54, 210);
            this.btnVuewChart.Name = "btnVuewChart";
            this.btnVuewChart.Size = new System.Drawing.Size(240, 84);
            this.btnVuewChart.TabIndex = 2;
            this.btnVuewChart.Text = "View Previous attendance charts";
            this.btnVuewChart.UseVisualStyleBackColor = true;
            this.btnVuewChart.Click += new System.EventHandler(this.btnVuewChart_Click);
            // 
            // btnCloseProgram
            // 
            this.btnCloseProgram.BackColor = System.Drawing.Color.DarkRed;
            this.btnCloseProgram.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnCloseProgram.Location = new System.Drawing.Point(467, 350);
            this.btnCloseProgram.Name = "btnCloseProgram";
            this.btnCloseProgram.Size = new System.Drawing.Size(165, 66);
            this.btnCloseProgram.TabIndex = 11;
            this.btnCloseProgram.Text = "CLOSE PROGRAM";
            this.btnCloseProgram.UseVisualStyleBackColor = false;
            this.btnCloseProgram.Click += new System.EventHandler(this.btnCloseProgram_Click);
            // 
            // DataGridViewUsers
            // 
            this.DataGridViewUsers.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.DataGridViewUsers.Location = new System.Drawing.Point(310, 91);
            this.DataGridViewUsers.Name = "DataGridViewUsers";
            this.DataGridViewUsers.Size = new System.Drawing.Size(304, 136);
            this.DataGridViewUsers.TabIndex = 12;
            this.DataGridViewUsers.Visible = false;
            // 
            // AttendanceChart
            // 
            chartArea1.Name = "ChartArea1";
            this.AttendanceChart.ChartAreas.Add(chartArea1);
            legend1.Name = "Legend1";
            this.AttendanceChart.Legends.Add(legend1);
            this.AttendanceChart.Location = new System.Drawing.Point(18, 295);
            this.AttendanceChart.Name = "AttendanceChart";
            series1.ChartArea = "ChartArea1";
            series1.Legend = "Legend1";
            series1.Name = "Series1";
            this.AttendanceChart.Series.Add(series1);
            this.AttendanceChart.Size = new System.Drawing.Size(443, 115);
            this.AttendanceChart.TabIndex = 13;
            this.AttendanceChart.Visible = false;
            // 
            // MainMenuForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.Red;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.gb_mainmenu);
            this.Name = "MainMenuForm";
            this.Text = "MainMenuForm";
            this.gb_mainmenu.ResumeLayout(false);
            this.gb_mainmenu.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.DataGridViewUsers)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.AttendanceChart)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Label lblMainMenu;
        private System.Windows.Forms.GroupBox gb_mainmenu;
        private System.Windows.Forms.Button btnVuewChart;
        private System.Windows.Forms.Button btnViewUsers;
        private System.Windows.Forms.Button btnCloseProgram;
        private System.Windows.Forms.DataGridView DataGridViewUsers;
        private System.Windows.Forms.DataVisualization.Charting.Chart AttendanceChart;
    }
}