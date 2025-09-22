using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Text.RegularExpressions;
using System.Windows.Forms;

namespace ONLINE_SYSTEM
{
    public partial class ProfessorLogin : Form
    {
        private readonly string connectionString =
            "Data Source=LAPTOP-5M87FU3S\\SQLEXPRESS;Initial Catalog=AttendanceAppDb;Integrated Security=True;Encrypt=False";

        private readonly string UserRole = "Professors";

        public ProfessorLogin()
        {
            InitializeComponent();

            SessionManager.StartTracking();
            SessionManager.OnSessionTimeout += HandleSessionTimeout;

            this.MouseMove += ResetActivity;
            this.KeyPress += ResetActivity;

            // Load Remember Me preference
            LoadRememberMe();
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

        // ✅ Placeholder logic for compatibility (since no PlaceholderText in .NET Framework)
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

        private void LoadRememberMe()
        {
            if (Properties.Settings.Default.ProfRememberMe)
            {
                txt_professoremail.Text = Properties.Settings.Default.ProfLastEmail;
                ckb_rememberme.Checked = true;
            }
            else
            {
                if (!string.IsNullOrEmpty(Properties.Settings.Default.ProfLastEmail))
                {
                    SetPlaceholder(txt_professoremail, $"Try: {Properties.Settings.Default.ProfLastEmail}");
                }
            }
        }

        private void SaveRememberMe(string email, bool remember)
        {
            Properties.Settings.Default.ProfRememberMe = remember;
            Properties.Settings.Default.ProfLastEmail = remember ? email : "";
            Properties.Settings.Default.Save();
        }

        private bool IsGmailAddress(string email)
        {
            return email.EndsWith("@gmail.com", StringComparison.OrdinalIgnoreCase);
        }

        private void ResetFailedAttempts(SqlConnection conn, string email)
        {
            using (SqlCommand cmd = new SqlCommand("UPDATE Professors SET FailedAttempts = 0, IsLocked = 0 WHERE Email=@Email", conn))
            {
                cmd.Parameters.AddWithValue("@Email", email);
                cmd.ExecuteNonQuery();
            }
        }

        private void btn_signin_Click(object sender, EventArgs e)
        {
            string professorEmail = txt_professoremail.Text.Trim();
            string password = txt_professorpass.Text;

            if (string.IsNullOrEmpty(professorEmail) || string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Please enter registered Email and password.");
                return;
            }

            if (!IsGmailAddress(professorEmail))
            {
                MessageBox.Show("Email must be a valid Gmail address (ending with @gmail.com).");
                return;
            }

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();

                string query = "SELECT Password, FailedAttempts, IsLocked FROM Professors WHERE Email=@Email";
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@Email", professorEmail);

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
                                ResetPasswordForm resetForm = new ResetPasswordForm(professorEmail, "Professors");
                                this.Hide();
                                resetForm.ShowDialog();
                                this.Close();
                                return;
                            }

                            if (dbPassword == password)
                            {
                                ResetFailedAttempts(conn, professorEmail);

                                // ✅ Save Remember Me choice
                                SaveRememberMe(professorEmail, ckb_rememberme.Checked);

                                MessageBox.Show("Sign-in successful!");
                                ProfessorMainForm mainForm = new ProfessorMainForm(professorEmail);
                                this.Hide();
                                mainForm.ShowDialog();
                                this.Close();
                            }
                            else
                            {
                                failedAttempts++;
                                if (failedAttempts >= 3)
                                {
                                    string lockAccount = "UPDATE Professors SET FailedAttempts=3, IsLocked=1 WHERE Email=@Email";
                                    using (SqlCommand lockCmd = new SqlCommand(lockAccount, conn))
                                    {
                                        lockCmd.Parameters.AddWithValue("@Email", professorEmail);
                                        lockCmd.ExecuteNonQuery();
                                    }

                                    MessageBox.Show("You have reached 3 failed attempts. Your account is now locked. Please reset your password.");

                                    ResetPasswordForm resetForm = new ResetPasswordForm(professorEmail, "Professors");
                                    this.Hide();
                                    resetForm.ShowDialog();
                                    this.Close();
                                }
                                else
                                {
                                    string updateFail = "UPDATE Professors SET FailedAttempts = @Attempts WHERE Email=@Email";
                                    using (SqlCommand failCmd = new SqlCommand(updateFail, conn))
                                    {
                                        failCmd.Parameters.AddWithValue("@Email", professorEmail);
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

        private void showpass_CheckedChanged(object sender, EventArgs e)
        {
            txt_professorpass.PasswordChar = showpass.Checked ? '\0' : '●';
        }

        private void btn_back_Click(object sender, EventArgs e)
        {
            FirstPage firstPage = new FirstPage();
            this.Hide();
            firstPage.ShowDialog();
            this.Close();
        }

        private void btn_studentsignup_Click(object sender, EventArgs e)
        {
            ProfessorSignup signupForm = new ProfessorSignup();
            this.Hide();
            signupForm.ShowDialog();
            this.Close();
        }
    }
}
