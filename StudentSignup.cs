using System;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text.RegularExpressions;
using System.Windows.Forms;

namespace ONLINE_SYSTEM
{
    public partial class StudentSignup : Form
    {
        private string connectionString = "Data Source=LAPTOP-5M87FU3S\\SQLEXPRESS;Initial Catalog=AttendanceAppDb;Integrated Security=True;Encrypt=False";

        public StudentSignup()
        {
            InitializeComponent();
            LoadNextStudentId(); // Auto-generate ID on form load

            SessionManager.StartTracking();
            SessionManager.OnSessionTimeout += HandleSessionTimeout;

            this.MouseMove += ResetActivity;
            this.KeyPress += ResetActivity;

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
            txtPassword.TextChanged += TxtPassword_TextChanged;
        }

        private void TxtPassword_TextChanged(object sender, EventArgs e)
        {
            string password = txtPassword.Text;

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

        // ✅ Check password strength
        private bool IsStrongPassword(string password)
        {
            return password.Length >= 8 &&
                   password.Any(char.IsUpper) &&
                   password.Any(char.IsLower) &&
                   password.Any(char.IsDigit) &&
                   password.Any(ch => !char.IsLetterOrDigit(ch));
        }

        // ✅ Only allow Gmail accounts
        private bool IsGmailAddress(string email)
        {
            return email.EndsWith("@gmail.com", StringComparison.OrdinalIgnoreCase);
        }

        // ✅ Generate Student ID (e.g., 20250100001)
        private string GenerateStudentId(SqlConnection conn)
        {
            string prefix = DateTime.Now.Year.ToString() + "01"; // Example: 202501
            string query = "SELECT TOP 1 StudentIDNumber FROM Students " +
                           "WHERE StudentIDNumber LIKE @Prefix + '%' " +
                           "ORDER BY StudentIDNumber DESC";

            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@Prefix", prefix);
                object result = cmd.ExecuteScalar();

                if (result != null)
                {
                    string lastId = result.ToString();
                    int lastNumber = int.Parse(lastId.Substring(prefix.Length));
                    return prefix + (lastNumber + 1).ToString("D5");
                }
                else
                {
                    return prefix + "00001"; // First student ID
                }
            }
        }

        // ✅ Load the next student ID in textbox
        private void LoadNextStudentId()
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string nextId = GenerateStudentId(conn);
                txtStudentID.Text = nextId;
                txtStudentID.ReadOnly = true;
            }
        }

        // 🔙 Back to login
        private void lbl_back_Click(object sender, EventArgs e)
        {
            StudentLogin studentLogin = new StudentLogin();
            this.Hide();
            studentLogin.ShowDialog();
            this.Close();
        }

        // 👁 Show/hide password
        private void checkbox_showpass_CheckedChanged(object sender, EventArgs e)
        {
            txtPassword.PasswordChar = checkbox_showpass.Checked ? '\0' : '●';
        }

        // 🔑 Navigate to login form
        private void btn_studentlogin_Click(object sender, EventArgs e)
        {
            StudentLogin studentLogin = new StudentLogin();
            this.Hide();
            studentLogin.ShowDialog();
            this.Close();
        }

        // ✍ Signup button
        private void btn_studentsig_Click(object sender, EventArgs e)
        {
            string studentIdNumber = txtStudentID.Text.Trim();
            string fullName = txtFullName.Text.Trim();
            string email = txtEmail.Text.Trim();
            string password = txtPassword.Text.Trim();
            DateTime birthday = dtpBirthday.Value;

            // 1. Validation
            if (string.IsNullOrEmpty(fullName) || string.IsNullOrEmpty(email) || string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Please fill all fields.");
                return;
            }

            if (!IsGmailAddress(email))
            {
                MessageBox.Show("Email must be a valid Gmail address (ending with @gmail.com).");
                return;
            }

            if (!IsStrongPassword(password))
            {
                MessageBox.Show("Password must be at least 8 characters long and include:\n• Uppercase\n• Lowercase\n• Digit\n• Special character");
                return;
            }

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();

                // 2. Check duplicate Email
                string checkQuery = "SELECT COUNT(*) FROM Students WHERE Email=@Email";
                using (SqlCommand checkCmd = new SqlCommand(checkQuery, conn))
                {
                    checkCmd.Parameters.AddWithValue("@Email", email);
                    int count = (int)checkCmd.ExecuteScalar();

                    if (count > 0)
                    {
                        MessageBox.Show("This Email is already registered.");
                        return;
                    }
                }

                // 3. Check duplicate Password
                string checkPasswordQuery = "SELECT COUNT(*) FROM Students WHERE Password=@Password";
                using (SqlCommand pwdCmd = new SqlCommand(checkPasswordQuery, conn))
                {
                    pwdCmd.Parameters.AddWithValue("@Password", password);
                    int pwdCount = (int)pwdCmd.ExecuteScalar();

                    if (pwdCount > 0)
                    {
                        MessageBox.Show("This password is already used. Please choose another.");
                        return;
                    }
                }

                // 4. Insert student record
                string query = @"INSERT INTO Students 
                                (StudentIDNumber, FullName, Birthday, Email, Password, FailedAttempts, IsVerified) 
                                VALUES (@StudentID, @FullName, @Birthday, @Email, @Password, 0, 0)";
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@StudentID", studentIdNumber);
                    cmd.Parameters.AddWithValue("@FullName", fullName);
                    cmd.Parameters.AddWithValue("@Birthday", birthday);
                    cmd.Parameters.AddWithValue("@Email", email);
                    cmd.Parameters.AddWithValue("@Password", password);

                    cmd.ExecuteNonQuery();
                }

                // 5. Generate OTP
                string verificationOtp = new Random().Next(100000, 999999).ToString();

                try
                {
                    AppHelpers.SendOtpWithGmailApi(email, verificationOtp); // ✅ Send via Gmail API
                    MessageBox.Show("A verification code has been sent to your email. Please check your inbox.");
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error sending OTP: " + ex.Message);
                    return;
                }

                // 6. Show OTP Form
                using (var otpForm = new OTPForm(email, verificationOtp))
                {
                    if (otpForm.ShowDialog() == DialogResult.OK)
                    {
                        if (otpForm.EnteredOtp == verificationOtp)
                        {
                            using (SqlCommand verifyCmd = new SqlCommand("UPDATE Students SET IsVerified = 1 WHERE Email = @Email", conn))
                            {
                                verifyCmd.Parameters.AddWithValue("@Email", email);
                                verifyCmd.ExecuteNonQuery();
                            }

                            MessageBox.Show($"Signup successful! Your Student ID is: {studentIdNumber}");
                            System.Threading.Thread.Sleep(2000);

                            StudentLogin studentLogin = new StudentLogin();
                            this.Hide();
                            studentLogin.ShowDialog();
                            this.Close();
                        }
                        else
                        {
                            MessageBox.Show("Invalid verification code. Please try again.");
                        }
                    }
                }
            }
        }

        private void guna2Panel3_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}
