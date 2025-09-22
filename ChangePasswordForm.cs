using System;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text.RegularExpressions;
using System.Windows.Forms;

namespace ONLINE_SYSTEM
{
    public partial class ChangePasswordForm : Form
    {
        private string connectionString =
            "Data Source=LAPTOP-5M87FU3S\\SQLEXPRESS;Initial Catalog=AttendanceAppDb;Integrated Security=True;Encrypt=False";
        private string userEmail;
        private string userRole; // "Students", "Admins", or "Professors"

        public ChangePasswordForm(string email, string role)
        {
            InitializeComponent();
            userEmail = email;
            userRole = role;

            SessionManager.StartTracking();
            SessionManager.OnSessionTimeout += HandleSessionTimeout;

            this.MouseMove += ResetActivity;
            this.KeyPress += ResetActivity;

            reenterpass.PasswordChar = '●';
            newpass.PasswordChar = '●';
            currentpass.PasswordChar = '●';

            // Rules label
            lblLength.Text = "● At least 8 characters";
            lblUpperLower.Text = "● Uppercase and lowercase required";
            lblDigit.Text = "● At least 1 digit";
            lblSpecial.Text = "● At least 1 special character";

            lblLength.ForeColor = Color.Red;
            lblUpperLower.ForeColor = Color.Red;
            lblDigit.ForeColor = Color.Red;
            lblSpecial.ForeColor = Color.Red;

            newpass.TextChanged += TxtPassword_TextChanged;
        }

        private void TxtPassword_TextChanged(object sender, EventArgs e)
        {
            string password = newpass.Text;

            lblLength.ForeColor = password.Length >= 8 ? Color.Green : Color.Red;
            lblUpperLower.ForeColor = (Regex.IsMatch(password, "[A-Z]") && Regex.IsMatch(password, "[a-z]")) ? Color.Green : Color.Red;
            lblDigit.ForeColor = Regex.IsMatch(password, "[0-9]") ? Color.Green : Color.Red;
            lblSpecial.ForeColor = Regex.IsMatch(password, "[^a-zA-Z0-9]") ? Color.Green : Color.Red;
        }

        private void ResetActivity(object sender, EventArgs e) => SessionManager.RefreshActivity();

        private void HandleSessionTimeout()
        {
            MessageBox.Show("You have been logged out due to inactivity.", "Session Timeout", MessageBoxButtons.OK, MessageBoxIcon.Information);

            this.Invoke((MethodInvoker)delegate
            {
                this.Hide();
                SessionManager.StopTracking();
                new FirstPage().Show();
                this.Close();
            });
        }

        private bool IsStrongPassword(string password)
        {
            return password.Length >= 8 &&
                   password.Any(char.IsUpper) &&
                   password.Any(char.IsLower) &&
                   password.Any(char.IsDigit) &&
                   password.Any(ch => !char.IsLetterOrDigit(ch));
        }

        private void btn_save_Click(object sender, EventArgs e)
        {
            string currentPassword = currentpass.Text.Trim();
            string newPassword = newpass.Text.Trim();
            string confirmPassword = reenterpass.Text.Trim();

            if (string.IsNullOrEmpty(currentPassword) || string.IsNullOrEmpty(newPassword) || string.IsNullOrEmpty(confirmPassword))
            {
                MessageBox.Show("All fields are required.");
                return;
            }

            if (newPassword != confirmPassword)
            {
                MessageBox.Show("New password and confirm password do not match.");
                return;
            }

            if (!IsStrongPassword(newPassword))
            {
                MessageBox.Show("Password must contain at least 8 characters, uppercase, lowercase, digit, and special character.");
                return;
            }

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();

                string table = (userRole == "Students") ? "Students" :
                               (userRole == "Admins") ? "Admins" : "Professors";

                string checkQuery = $"SELECT Password FROM {table} WHERE Email=@Email";
                using (SqlCommand checkCmd = new SqlCommand(checkQuery, conn))
                {
                    checkCmd.Parameters.AddWithValue("@Email", userEmail);
                    object result = checkCmd.ExecuteScalar();

                    if (result == null)
                    {
                        MessageBox.Show($"{userRole} not found.");
                        return;
                    }

                    string dbPassword = result.ToString();
                    if (dbPassword != currentPassword)
                    {
                        MessageBox.Show("Current password is incorrect.");
                        return;
                    }

                    if (dbPassword == newPassword)
                    {
                        MessageBox.Show("New password cannot be the same as the current password.");
                        return;
                    }
                }

                // ✅ Generate OTP
                string otp = new Random().Next(100000, 999999).ToString();

                try
                {
                    // Send OTP via Gmail API
                    AppHelpers.SendOtpWithGmailApi(userEmail, otp);
                    MessageBox.Show("An OTP has been sent to your Gmail.");

                    // ✅ Open OTP Form
                    using (var otpForm = new OTPForm(userEmail, otp))
                    {
                        if (otpForm.ShowDialog() == DialogResult.OK && otpForm.EnteredOtp == otp)
                        {
                            // ✅ Update password in DB after OTP success
                            string updateQuery = $"UPDATE {table} SET Password=@Password WHERE Email=@Email";
                            using (SqlCommand updateCmd = new SqlCommand(updateQuery, conn))
                            {
                                updateCmd.Parameters.AddWithValue("@Password", newPassword);
                                updateCmd.Parameters.AddWithValue("@Email", userEmail);
                                updateCmd.ExecuteNonQuery();
                            }

                            MessageBox.Show("Password updated successfully! Please log in again.");

                            // Redirect to login
                            this.Hide();
                            if (userRole == "Students")
                                new StudentLogin().ShowDialog();
                            else if (userRole == "Professors")
                                new ProfessorLogin().ShowDialog();
                            else
                                new AdminLogin().ShowDialog();

                            this.Close();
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
        }

        // ---------------- Show/Hide Password ----------------
        private void showpass_CheckedChanged(object sender, EventArgs e)
        {
            reenterpass.PasswordChar = showpass.Checked ? '\0' : '●';
        }

        private void cmb_newpass_CheckedChanged(object sender, EventArgs e)
        {
            newpass.PasswordChar = cmb_newpass.Checked ? '\0' : '●';
        }

        private void cmb_currentpass_CheckedChanged(object sender, EventArgs e)
        {
            currentpass.PasswordChar = cmb_currentpass.Checked ? '\0' : '●';
        }

        private void btn_studentlogin_Click(object sender, EventArgs e)
        {
            this.Hide();
            if (userRole == "Students")
                new Studentmainform(userEmail).ShowDialog();
            else if (userRole == "Admins")
                new Adminmainform(userEmail).ShowDialog();
            else
                new ProfessorMainForm(userEmail).ShowDialog();
            this.Close();
        }
    }
}
