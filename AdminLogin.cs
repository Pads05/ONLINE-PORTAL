using System;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text.RegularExpressions;
using System.Windows.Forms;

namespace ONLINE_SYSTEM
{
    public partial class AdminLogin : Form
    {
        private readonly string connectionString =
            "Data Source=LAPTOP-5M87FU3S\\SQLEXPRESS;Initial Catalog=AttendanceAppDb;Integrated Security=True;Encrypt=False";

        private readonly string UserRole = "Admins";

        public AdminLogin()
        {
            InitializeComponent();

            SessionManager.StartTracking();
            SessionManager.OnSessionTimeout += HandleSessionTimeout;

            this.MouseMove += ResetActivity;
            this.KeyPress += ResetActivity;

            // Password strength labels
            lblLength.Text = "● At least 8 characters";
            lblUpperLower.Text = "● Uppercase and lowercase required";
            lblDigit.Text = "● At least 1 digit";
            lblSpecial.Text = "● At least 1 special character";

            lblLength.ForeColor = Color.Red;
            lblUpperLower.ForeColor = Color.Red;
            lblDigit.ForeColor = Color.Red;
            lblSpecial.ForeColor = Color.Red;

            txt_adminpass.TextChanged += TxtPassword_TextChanged;

            // ✅ Load Remember Me on form load
            LoadRememberMe();
        }

        private void TxtPassword_TextChanged(object sender, EventArgs e)
        {
            string password = txt_adminpass.Text;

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
            using (SqlCommand cmd = new SqlCommand("UPDATE Admins SET FailedAttempts = 0, IsLocked = 0 WHERE Email=@Email", conn))
            {
                cmd.Parameters.AddWithValue("@Email", email);
                cmd.ExecuteNonQuery();
            }
        }

        private void IncrementFailedAttempts(SqlConnection conn, string email, int newCount)
        {
            using (SqlCommand cmd = new SqlCommand("UPDATE Admins SET FailedAttempts=@Attempts WHERE Email=@Email", conn))
            {
                cmd.Parameters.AddWithValue("@Attempts", newCount);
                cmd.Parameters.AddWithValue("@Email", email);
                cmd.ExecuteNonQuery();
            }
        }

        // ✅ Remember Me: Save & Load
        private void LoadRememberMe()
        {
            if (Properties.Settings.Default.AdminRememberMe)
            {
                txt_adminemail.Text = Properties.Settings.Default.AdminLastEmail;
                ckb_rememberme.Checked = true;
            }
            else
            {
                if (!string.IsNullOrEmpty(Properties.Settings.Default.AdminLastEmail))
                {
                    SetPlaceholder(txt_adminemail, $"Try: {Properties.Settings.Default.AdminLastEmail}");
                }
            }
        }

        private void SaveRememberMe(string email, bool remember)
        {
            Properties.Settings.Default.AdminRememberMe = remember;
            Properties.Settings.Default.AdminLastEmail = remember ? email : "";
            Properties.Settings.Default.Save();
        }

        // Placeholder workaround (since no PlaceholderText in .NET Framework)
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

        private void btn_signin_Click(object sender, EventArgs e)
        {
            string email = txt_adminemail.Text.Trim();
            string password = txt_adminpass.Text.Trim();

            if (string.IsNullOrEmpty(email) || string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Please enter Email and Password.");
                return;
            }

            if (!IsGmailAddress(email))
            {
                MessageBox.Show("Email must be a valid Gmail address (ending with @gmail.com).");
                return;
            }

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();

                string query = "SELECT AdminIDNumber, Email, Password, FailedAttempts, IsLocked FROM Admins WHERE Email=@Email";
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@Email", email);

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
                                MessageBox.Show("Your account is locked after 3 failed attempts. Please reset your password.");
                                ResetPasswordForm resetForm = new ResetPasswordForm(email, "Admins");
                                this.Hide();
                                resetForm.ShowDialog();
                                this.Close();
                                return;
                            }

                            if (password == dbPassword)
                            {
                                ResetFailedAttempts(conn, email);

                                // ✅ Save Remember Me preference
                                SaveRememberMe(email, ckb_rememberme.Checked);

                                MessageBox.Show("Sign-in successful!");
                                this.Hide();
                                System.Threading.Thread.Sleep(2000);
                                Adminmainform adminForm = new Adminmainform(email);
                                adminForm.ShowDialog();
                                this.Close();
                            }
                            else
                            {
                                failedAttempts++;
                                if (failedAttempts >= 3)
                                {
                                    string lockQuery = "UPDATE Admins SET FailedAttempts=3, IsLocked=1 WHERE Email=@Email";
                                    using (SqlCommand lockCmd = new SqlCommand(lockQuery, conn))
                                    {
                                        lockCmd.Parameters.AddWithValue("@Email", email);
                                        lockCmd.ExecuteNonQuery();
                                    }

                                    MessageBox.Show("You have reached 3 failed attempts. Your account is now locked. Please reset your password.");
                                    ResetPasswordForm resetForm = new ResetPasswordForm(email, "Admins");
                                    this.Hide();
                                    resetForm.ShowDialog();
                                    this.Close();
                                }
                                else
                                {
                                    IncrementFailedAttempts(conn, email, failedAttempts);
                                    MessageBox.Show("Invalid password. Attempt " + failedAttempts + " of 3.");
                                }
                            }
                        }
                        else
                        {
                            MessageBox.Show("Admin account not found. Contact system administrator.");
                        }
                    }
                }
            }
        }

        private void lbl_forgotpass_Click_1(object sender, EventArgs e)
        {
            ForgotPasswordForm forgotPasswordForm = new ForgotPasswordForm(UserRole);
            this.Hide();
            forgotPasswordForm.ShowDialog();
            this.Close();
        }

        private void showpass_CheckedChanged(object sender, EventArgs e)
        {
            txt_adminpass.PasswordChar = showpass.Checked ? '\0' : '●';
        }

        private void btn_back_Click(object sender, EventArgs e)
        {
            FirstPage firstPage = new FirstPage();
            this.Hide();
            firstPage.ShowDialog();
            this.Close();
        }
    }
}
