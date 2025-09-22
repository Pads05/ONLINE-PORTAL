using System;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace ONLINE_SYSTEM
{
    public partial class ForgotPasswordForm : Form
    {
        private string connectionString =
            "Data Source=LAPTOP-5M87FU3S\\SQLEXPRESS;Initial Catalog=AttendanceAppDb;Integrated Security=True;Encrypt=False";

        private string userRole;

        public ForgotPasswordForm(string role)
        {
            InitializeComponent();
            userRole = role;

            SessionManager.StartTracking();
            SessionManager.OnSessionTimeout += HandleSessionTimeout;

            this.MouseMove += ResetActivity;
            this.KeyPress += ResetActivity;

            this.txt_registeredemail.Enter += new System.EventHandler(this.txtEmail_Enter);
            this.txt_registeredemail.Leave += new System.EventHandler(this.txtEmail_Leave);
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

        // ================================
        // UI Hints for Email Textbox
        // ================================
        private void txtEmail_Enter(object sender, EventArgs e)
        {
            lblPasswordHint.Text = "Enter a registered Gmail (must end with @gmail.com)";
            lblPasswordHint.Visible = true;
        }

        private void txtEmail_Leave(object sender, EventArgs e)
        {
            lblPasswordHint.Visible = false;
        }

        // ================================
        // Confirm Button Click
        // ================================
        private void btn_confirm_Click(object sender, EventArgs e)
        {
            string email = txt_registeredemail.Text.Trim();

            if (string.IsNullOrEmpty(email))
            {
                MessageBox.Show("Enter your registered Gmail.");
                return;
            }

            if (!email.EndsWith("@gmail.com", StringComparison.OrdinalIgnoreCase))
            {
                MessageBox.Show("Email must be a valid Gmail address (ending with @gmail.com).");
                return;
            }

            // Check if email exists in database
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();

                // Use case-insensitive role check
                string query = "";

                if (userRole.Equals("Students", StringComparison.OrdinalIgnoreCase))
                {
                    query = "SELECT COUNT(*) FROM Students WHERE LTRIM(RTRIM(Email))=@Email";
                }
                else if (userRole.Equals("Professors", StringComparison.OrdinalIgnoreCase))
                {
                    query = "SELECT COUNT(*) FROM Professors WHERE LTRIM(RTRIM(Email))=@Email";
                }
                else if (userRole.Equals("Admins", StringComparison.OrdinalIgnoreCase))
                {
                    query = "SELECT COUNT(*) FROM Admins WHERE LTRIM(RTRIM(Email))=@Email";
                }

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@Email", email);

                    int count = (int)cmd.ExecuteScalar();

                    if (count == 0)
                    {
                        MessageBox.Show($"Email not registered in the system for {userRole}s.");
                        return;
                    }
                }
            }

            // Generate OTP
            string otp = new Random().Next(100000, 999999).ToString();

            try
            {
                // ✅ Send OTP based on userRole
                if (userRole.Equals("Students", StringComparison.OrdinalIgnoreCase))
                {
                    AppHelpers.SendOtpWithGmailApi(email, otp);
                    MessageBox.Show("An OTP has been sent to the registered Student Gmail.");
                }
                else if (userRole.Equals("Professors", StringComparison.OrdinalIgnoreCase))
                {
                    AppHelpers.SendOtpWithGmailApi(email, otp);
                    MessageBox.Show("An OTP has been sent to the registered Professor Gmail.");
                }
                else if (userRole.Equals("Admins", StringComparison.OrdinalIgnoreCase))
                {
                    AppHelpers.SendOtpWithGmailApi(email, otp);
                    MessageBox.Show("An OTP has been sent to the registered Admin Gmail.");
                }

                // ✅ Open OTP Verification Form
                using (var otpForm = new OTPForm(email, otp))
                    {
                        if (otpForm.ShowDialog() == DialogResult.OK && otpForm.EnteredOtp == otp)
                        {
                            // ✅ Open Reset Password Form
                            using (var resetForm = new ResetPasswordForm(email, userRole))
                            {
                                resetForm.ShowDialog();
                            }
                        }
                        else
                        {
                            MessageBox.Show("Invalid OTP. Please try again.");
                        }
                    }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error sending OTP: " + ex.Message);
            }
        }

        // ================================
        // Back Button Click
        // ================================
        private void btn_back_Click(object sender, EventArgs e)
        {
            

            if (userRole == "Students")
            {
                using (var studentLogin = new StudentLogin())
                {
                    this.Hide();
                    studentLogin.ShowDialog();
                    this.Close();
                }
            }
            else if (userRole == "Professors")
            {
                using (var professorlogin = new ProfessorLogin())
                {
                    this.Hide();
                    professorlogin.ShowDialog();
                    this.Close();
                }
            }
            else if (userRole == "Admins")
            {
                using (var adminLogin = new AdminLogin())
                {
                    this.Hide();
                    adminLogin.ShowDialog();
                    this.Close();
                }
            }

            
        }
    }
}
