using System;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text.RegularExpressions;
using System.Windows.Forms;

namespace ONLINE_SYSTEM
{
    public partial class StudentLogin : Form
    {
        private string connectionString =
            "Data Source=LAPTOP-5M87FU3S\\SQLEXPRESS;Initial Catalog=AttendanceAppDb;Integrated Security=True;Encrypt=False";
        private string UserRole = "Students";

        public StudentLogin()
        {
            InitializeComponent();

            // Password rules labels
            lblLength.Text = "● At least 8 characters";
            lblUpperLower.Text = "● Uppercase and lowercase required";
            lblDigit.Text = "● At least 1 digit";
            lblSpecial.Text = "● At least 1 special character";

            lblLength.ForeColor = Color.Red;
            lblUpperLower.ForeColor = Color.Red;
            lblDigit.ForeColor = Color.Red;
            lblSpecial.ForeColor = Color.Red;

            txt_studentpass.TextChanged += TxtPassword_TextChanged;

            // Load Remember Me settings
            LoadRememberMe();

            SessionManager.StartTracking();
            SessionManager.OnSessionTimeout += HandleSessionTimeout;

            this.MouseMove += ResetActivity;
            this.KeyPress += ResetActivity;
        }

        private void LoadRememberMe()
        {
            if (Properties.Settings.Default.RememberMe)
            {
                txt_studentemail.Text = Properties.Settings.Default.LastEmail;
                ckb_rememberme.Checked = true;
            }
            else
            {
                if (!string.IsNullOrEmpty(Properties.Settings.Default.LastEmail))
                {
                    SetPlaceholder(txt_studentemail, $"Try: {Properties.Settings.Default.LastEmail}");
                }
            }
        }

        private void SetPlaceholder(TextBox textBox, string placeholder)
        {
            textBox.ForeColor = Color.Gray;
            textBox.Text = placeholder;

            textBox.GotFocus += (s, e) =>
            {
                if (textBox.Text == placeholder)
                {
                    textBox.Text = "";
                    textBox.ForeColor = Color.Black;
                }
            };

            textBox.LostFocus += (s, e) =>
            {
                if (string.IsNullOrWhiteSpace(textBox.Text))
                {
                    textBox.Text = placeholder;
                    textBox.ForeColor = Color.Gray;
                }
            };
        }


        private void SaveRememberMe(string email)
        {
            if (ckb_rememberme.Checked)
            {
                Properties.Settings.Default.LastEmail = email;
                Properties.Settings.Default.RememberMe = true;
            }
            else
            {
                // Just save the last used email for suggestion
                Properties.Settings.Default.LastEmail = email;
                Properties.Settings.Default.RememberMe = false;
            }

            Properties.Settings.Default.Save();
        }

        private void TxtPassword_TextChanged(object sender, EventArgs e)
        {
            string password = txt_studentpass.Text;

            lblLength.ForeColor = password.Length >= 8 ? Color.Green : Color.Red;
            bool hasUpper = Regex.IsMatch(password, "[A-Z]");
            bool hasLower = Regex.IsMatch(password, "[a-z]");
            lblUpperLower.ForeColor = (hasUpper && hasLower) ? Color.Green : Color.Red;
            lblDigit.ForeColor = Regex.IsMatch(password, "[0-9]") ? Color.Green : Color.Red;
            lblSpecial.ForeColor = Regex.IsMatch(password, "[^a-zA-Z0-9]") ? Color.Green : Color.Red;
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

        private bool IsGmailAddress(string email)
        {
            return email.EndsWith("@gmail.com", StringComparison.OrdinalIgnoreCase);
        }

        private void ResetFailedAttempts(SqlConnection conn, string email)
        {
            using (SqlCommand cmd = new SqlCommand("UPDATE Students SET FailedAttempts = 0, IsLocked = 0 WHERE Email=@Email", conn))
            {
                cmd.Parameters.AddWithValue("@Email", email);
                cmd.ExecuteNonQuery();
            }
        }

        private void btn_studentsignin_Click(object sender, EventArgs e)
        {
            string studentEmail = txt_studentemail.Text.Trim();
            string password = txt_studentpass.Text;

            if (string.IsNullOrEmpty(studentEmail) || string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Please enter registered Email and password.");
                return;
            }

            if (!IsGmailAddress(studentEmail))
            {
                MessageBox.Show("Email must be a valid Gmail address (ending with @gmail.com).");
                return;
            }

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();

                string query = "SELECT Password, FailedAttempts, IsLocked FROM Students WHERE Email=@Email";
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@Email", studentEmail);

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            string dbPassword = reader["Password"].ToString();
                            int failedAttempts = reader["FailedAttempts"] != DBNull.Value ? Convert.ToInt32(reader["FailedAttempts"]) : 0;
                            bool isLocked = reader["IsLocked"] != DBNull.Value && Convert.ToBoolean(reader["IsLocked"]);
                            reader.Close();

                            if (isLocked)
                            {
                                MessageBox.Show("Your account is locked due to too many failed attempts. Please reset your password.");
                                ResetPasswordForm resetForm = new ResetPasswordForm(studentEmail, "Students");
                                this.Hide();
                                resetForm.ShowDialog();
                                this.Close();
                                return;
                            }

                            if (dbPassword == password)
                            {
                                ResetFailedAttempts(conn, studentEmail);

                                // Save Remember Me + Suggested Email
                                SaveRememberMe(studentEmail);

                                MessageBox.Show("Sign-in successful!");
                                Studentmainform studentForm = new Studentmainform(studentEmail);
                                this.Hide();
                                System.Threading.Thread.Sleep(2000);
                                studentForm.ShowDialog();
                                this.Close();
                            }
                            else
                            {
                                failedAttempts++;
                                if (failedAttempts >= 3)
                                {
                                    string lockAccount = "UPDATE Students SET FailedAttempts=3, IsLocked=1 WHERE Email=@Email";
                                    using (SqlCommand lockCmd = new SqlCommand(lockAccount, conn))
                                    {
                                        lockCmd.Parameters.AddWithValue("@Email", studentEmail);
                                        lockCmd.ExecuteNonQuery();
                                    }

                                    MessageBox.Show("You have reached 3 failed attempts. Your account is now locked. Please reset your password.");

                                    ResetPasswordForm resetForm = new ResetPasswordForm(studentEmail, "Student");
                                    this.Hide();
                                    resetForm.ShowDialog();
                                    this.Close();
                                }
                                else
                                {
                                    string updateFail = "UPDATE Students SET FailedAttempts = @Attempts WHERE Email=@Email";
                                    using (SqlCommand failCmd = new SqlCommand(updateFail, conn))
                                    {
                                        failCmd.Parameters.AddWithValue("@Email", studentEmail);
                                        failCmd.Parameters.AddWithValue("@Attempts", failedAttempts);
                                        failCmd.ExecuteNonQuery();
                                    }

                                    MessageBox.Show("Invalid password. Attempt " + failedAttempts + " of 3.");
                                }
                            }
                        }
                        else
                        {
                            MessageBox.Show("Email not found.");
                        }
                    }
                }
            }
        }

        private void lbl_forgotpass_Click(object sender, EventArgs e)
        {
            ForgotPasswordForm forgotPasswordForm = new ForgotPasswordForm(UserRole);
            this.Hide();
            forgotPasswordForm.ShowDialog();
            this.Close();
        }

        private void btn_back_Click(object sender, EventArgs e)
        {
            FirstPage firstPage = new FirstPage();
            this.Hide();
            firstPage.ShowDialog();
            this.Close();
        }

        private void showpass_CheckedChanged(object sender, EventArgs e)
        {
            txt_studentpass.PasswordChar = showpass.Checked ? '\0' : '●';
        }

        private void btn_studentsignup_Click(object sender, EventArgs e)
        {
            StudentSignup signupForm = new StudentSignup();
            this.Hide();
            signupForm.ShowDialog();
            this.Close();
        }

        private void ckb_rememberme_CheckedChanged(object sender, EventArgs e)
        {
            // No action needed here, handled on login
        }
    }
}
