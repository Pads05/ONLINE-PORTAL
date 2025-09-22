using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.ListView;

namespace ONLINE_SYSTEM
{
    public partial class ProfessorMainForm: Form
    {
        private ContextMenuStrip profileMenu;
        private readonly string professoremail;

        public ProfessorMainForm(string email)
        {
            InitializeComponent();

            professoremail = email;
            SetupProfileMenu();

            SessionManager.StartTracking();
            SessionManager.OnSessionTimeout += HandleSessionTimeout;

            this.MouseMove += ResetActivity;
            this.KeyPress += ResetActivity;
        }

        private void ResetActivity(object sender, EventArgs e)
        {
            SessionManager.RefreshActivity();
        }

        private void HandleSessionTimeout()
        {
            MessageBox.Show("You have been logged out due to inactivity.", "Session Timeout", MessageBoxButtons.OK, MessageBoxIcon.Information);

            this.Invoke((MethodInvoker)delegate
            {
                this.Hide();
                SessionManager.StopTracking();
                FirstPage firstPage = new FirstPage();
                firstPage.Show();
                this.Close();
            });
        }

        // Setup the Profile button dropdown menu
        private void SetupProfileMenu()
        {
            profileMenu = new ContextMenuStrip();

            // Change Password option
            ToolStripMenuItem changePasswordItem = new ToolStripMenuItem("Change Password");
            changePasswordItem.Click += ChangePassword_Click;
            profileMenu.Items.Add(changePasswordItem);

            // Logout option
            ToolStripMenuItem logoutItem = new ToolStripMenuItem("Logout");
            logoutItem.Click += Logout_Click;
            profileMenu.Items.Add(logoutItem);

            // Attach menu to profile button
            btn_profile.Click += (s, e) =>
            {
                profileMenu.Show(btn_profile, 0, btn_profile.Height);
            };
        }

        // Change password action
        private void ChangePassword_Click(object sender, EventArgs e)
        {
            using (ChangePasswordForm changeForm = new ChangePasswordForm(professoremail, "Professors"))
            {
                this.Hide();
                changeForm.ShowDialog();
                this.Close();
            }


        }

        // Logout action
        private void Logout_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show("Are you sure you want to logout?",
                                                  "Logout",
                                                  MessageBoxButtons.YesNo,
                                                  MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                NavigateToLogin();
            }
        }

        // Handle navigation back to login form
        private void NavigateToLogin()
        {
            this.Hide();
            using (ProfessorLogin loginForm = new ProfessorLogin())
            {
                loginForm.ShowDialog();
            }
            this.Close();
        }

        private void btn_profile_Click(object sender, EventArgs e)
        {

        }
    }
}
