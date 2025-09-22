using System;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text.RegularExpressions;
using System.Windows.Forms;

namespace ONLINE_SYSTEM
{
    public partial class ResetPasswordForm : Form
    {
        private string connectionString =
            "Data Source=LAPTOP-5M87FU3S\\SQLEXPRESS;Initial Catalog=AttendanceAppDb;Integrated Security=True;Encrypt=False";

        private string userEmail;
        private string generatedOtp;
        private string userRole;

        public ResetPasswordForm(string email, string role)
        {
            InitializeComponent();
            userEmail = email;
            userRole = role;

            SessionManager.StartTracking();
            SessionManager.OnSessionTimeout += HandleSessionTimeout;

            this.MouseMove += ResetActivity;
            this.KeyPress += ResetActivity;

            txt_newpass.PasswordChar = '●';
            txt_reenterpass.PasswordChar = '●';

            // Set initial label text
            lblLength.Text = "● At least 8 characters";
            lblUpperLower.Text = "● Uppercase and lowercase required";
            lblDigit.Text = "● At least 1 digit";
            lblSpecial.Text = "● At least 1 special character";

            // Start all as Red
            lblLength.ForeColor = Color.Red;
            lblUpperLower.ForeColor = Color.Red;
            lblDigit.ForeColor = Color.Red;
            lblSpecial.ForeColor = Color.Red;

            // Attach event
            txt_newpass.TextChanged += TxtPassword_TextChanged;
        }

        private void TxtPassword_TextChanged(object sender, EventArgs e)
        {
            string password = txt_newpass.Text;

            // 1. Length check
            lblLength.ForeColor = password.Length >= 8 ?
                System.Drawing.Color.Green : System.Drawing.Color.Red;

            // 2. Upper + lower case check
            bool hasUpper = Regex.IsMatch(password, "[A-Z]");
            bool hasLower = Regex.IsMatch(password, "[a-z]");
            lblUpperLower.ForeColor = (hasUpper && hasLower) ?
                System.Drawing.Color.Green : System.Drawing.Color.Red;

            // 3. At least 1 digit
            lblDigit.ForeColor = Regex.IsMatch(password, "[0-9]") ?
                System.Drawing.Color.Green : System.Drawing.Color.Red;

            // 4. At least 1 special character
            lblSpecial.ForeColor = Regex.IsMatch(password, "[^a-zA-Z0-9]") ?
                System.Drawing.Color.Green : System.Drawing.Color.Red;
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

        // ---------------- Validation Helpers ----------------
        private bool IsStrongPassword(string password)
        {
            return password.Length >= 8 &&
                   password.Any(char.IsUpper) &&
                   password.Any(char.IsLower) &&
                   password.Any(char.IsDigit) &&
                   password.Any(ch => !char.IsLetterOrDigit(ch));
        }

        private bool IsPasswordAlreadyUsed(string password)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = "";

                if (userRole.Equals("Students", StringComparison.OrdinalIgnoreCase))
                    query = "SELECT COUNT(*) FROM Students WHERE Email=@Email AND Password=@Password";
                else if (userRole.Equals("Admins", StringComparison.OrdinalIgnoreCase))
                    query = "SELECT COUNT(*) FROM Admins WHERE Email=@Email AND Password=@Password";
                else if (userRole.Equals("Professors", StringComparison.OrdinalIgnoreCase))
                    query = "SELECT COUNT(*) FROM Professors WHERE Email=@Email AND Password=@Password";
                else
                    return false;

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@Email", userEmail);
                    cmd.Parameters.AddWithValue("@Password", password);

                    conn.Open();
                    int result = (int)cmd.ExecuteScalar();
                    return result > 0;
                }
            }
        }

        // ---------------- Reset Password in DB ----------------
        private void ResetPasswordInDatabase(string newPassword)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string updateQuery = "";

                if (userRole.Equals("Students", StringComparison.OrdinalIgnoreCase))
                {
                    updateQuery = "UPDATE Students SET Password=@NewPassword, FailedAttempts=0, IsLocked=0 WHERE Email=@Email";
                }
                else if (userRole.Equals("Professors", StringComparison.OrdinalIgnoreCase))
                {
                    updateQuery = "UPDATE Professors SET Password=@NewPassword, FailedAttempts=0, IsLocked=0 WHERE Email=@Email";
                }
                else if (userRole.Equals("Admins", StringComparison.OrdinalIgnoreCase))
                {
                    updateQuery = "UPDATE Admins SET Password=@NewPassword, FailedAttempts=0, IsLocked=0 WHERE Email=@Email";
                }
                else
                {
                    MessageBox.Show("Invalid user role. Cannot update password.");
                    return;
                }

                using (SqlCommand cmd = new SqlCommand(updateQuery, conn))
                {
                    cmd.Parameters.AddWithValue("@NewPassword", newPassword);
                    cmd.Parameters.AddWithValue("@Email", userEmail);

                    cmd.ExecuteNonQuery();
                }
            }

            MessageBox.Show("Password changed successfully!");
            ClearPasswordFields();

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


        // ---------------- Confirm Reset ----------------
        private void btn_confirm_Click(object sender, EventArgs e)
        {
            string newPassword = txt_newpass.Text.Trim();
            string retypePassword = txt_reenterpass.Text.Trim();

            if (string.IsNullOrEmpty(newPassword) || string.IsNullOrEmpty(retypePassword))
            {
                MessageBox.Show("Please fill in both password fields.");
                ClearPasswordFields();
                return;
            }

            if (newPassword != retypePassword)
            {
                MessageBox.Show("Passwords do not match.");
                ClearPasswordFields();
                return;
            }

            if (!IsStrongPassword(newPassword))
            {
                MessageBox.Show("Password does not meet security requirements.");
                ClearPasswordFields();
                return;
            }

            if (IsPasswordAlreadyUsed(newPassword))
            {
                MessageBox.Show("You cannot reuse your old password. Please choose a new one.");
                ClearPasswordFields();
                return;
            }

            // ✅ Admin → requires OTP
            if (userRole == "Admins" || userRole == "Students" || userRole == "Professors")
            {
                generatedOtp = new Random().Next(100000, 999999).ToString();
                AppHelpers.SendOtpWithGmailApi(userEmail, generatedOtp);
                MessageBox.Show("An OTP has been sent to your Gmail. Please verify.");

                using (var otpForm = new OTPForm(userEmail, generatedOtp))
                {
                    if (otpForm.ShowDialog() == DialogResult.OK &&
                        otpForm.EnteredOtp == generatedOtp)
                    {
                        ResetPasswordInDatabase(newPassword);
                    }
                    else
                    {
                        MessageBox.Show("Invalid OTP. Please try again.");
                        ClearPasswordFields();
                    }
                }
            }
            else // ✅ Student → reset directly
            {
                ResetPasswordInDatabase(newPassword);
            }
        }

        private void ClearPasswordFields()
        {
            txt_newpass.Clear();
            txt_reenterpass.Clear();
            txt_newpass.Focus();
        }

        // ---------------- Show/Hide Password ----------------
        private void ckb_reenterpass_CheckedChanged(object sender, EventArgs e)
        {
            txt_reenterpass.PasswordChar = ckb_reenterpass.Checked ? '\0' : '●';
        }

        private void ckb_newpass_CheckedChanged(object sender, EventArgs e)
        {
            txt_newpass.PasswordChar = ckb_newpass.Checked ? '\0' : '●';
        }

        private void txt_newpass_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
