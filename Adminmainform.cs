using System;
using System.Windows.Forms;

namespace ONLINE_SYSTEM
{
    public partial class Adminmainform : Form
    {
        private ContextMenuStrip profileMenu;
        private readonly string adminEmail;

        public Adminmainform(string email)
        {
            InitializeComponent();

            adminEmail = email;
            SetupProfileMenu();

            // Start tracking inactivity
            SessionManager.StartTracking();
            SessionManager.OnSessionTimeout += HandleSessionTimeout;

            // Track user input/mouse move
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
                SessionManager.StopTracking(); // stop timer for this session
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
            using (ChangePasswordForm changeForm = new ChangePasswordForm(adminEmail, "Admins"))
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

        // Handle navigation back to Admin login form
        private void NavigateToLogin()
        {
            this.Hide();
            using (AdminLogin loginForm = new AdminLogin())
            {
                loginForm.ShowDialog();
            }
            this.Close();
        }


        // This is just for designer support (can be left empty)
        private void btn_profile_Click(object sender, EventArgs e)
        {
        }
    }
}
