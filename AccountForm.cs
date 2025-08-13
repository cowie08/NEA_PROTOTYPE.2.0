using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace NEA_PROTOTYPE._2._0
{
    public partial class AccountForm : Form
    {
        public AccountForm()
        {
            InitializeComponent();
        }

        private void btnSignUP_Click(object sender, EventArgs e)
        {
            this.Hide();
            SignUpForm signup = new SignUpForm();
            signup.ShowDialog();
            this.Show();
        }

        private void btnLogIN_Click(object sender, EventArgs e)
        {
            LogInForm login = new LogInForm();
            login.Owner = this;    
            this.Hide();          
            login.ShowDialog();    
        }
    }
}
