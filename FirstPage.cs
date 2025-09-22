using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ONLINE_SYSTEM
{
    public partial class FirstPage: Form
    {
        public FirstPage()
        {
            InitializeComponent();
        }

        private void lbl_studentlogin_Click(object sender, EventArgs e)
        {
            StudentLogin studentlogin = new StudentLogin();
            this.Hide();
            System.Threading.Thread.Sleep(1000);
            studentlogin.ShowDialog();
            this.Close();
        }

        private void guna2Button2_Click(object sender, EventArgs e)
        {
            AdminLogin adminLogin = new AdminLogin();
            this.Hide();
            System.Threading.Thread.Sleep(1000);
            adminLogin.ShowDialog();
            this.Close();
        }

        private void btn_professors_Click(object sender, EventArgs e)
        {
            
            ProfessorLogin profLogin = new ProfessorLogin();
            this.Hide();
            System.Threading.Thread.Sleep(1000);
            profLogin.ShowDialog();
            this.Show();
        }
    }
}
