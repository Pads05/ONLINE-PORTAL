using System;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text.RegularExpressions;
using System.Windows.Forms;

namespace ONLINE_SYSTEM
{
    public partial class ProfessorSignup : Form
    {
        private string connectionString = "Data Source=LAPTOP-5M87FU3S\\SQLEXPRESS;Initial Catalog=AttendanceAppDb;Integrated Security=True;Encrypt=False";

        public ProfessorSignup()
        {
            InitializeComponent();
            LoadNextProfessorId();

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
            txt_professorspass.TextChanged += TxtPassword_TextChanged;
        }

        private void TxtPassword_TextChanged(object sender, EventArgs e)
        {
            string password = txt_professorspass.Text;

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

        // ✅ Only allow Gmail accounts
        private bool IsGmailAddress(string email)
        {
            return email.EndsWith("@gmail.com", StringComparison.OrdinalIgnoreCase);
        }

        // ✅ Generate Student ID (e.g., 20250100001)
        private string GenerateStudentId(SqlConnection conn)
        {
            string prefix = DateTime.Now.Year.ToString() + "01"; // Example: 202501
            string query = "SELECT TOP 1 ProfessorIDNumber FROM Professors " +
                           "WHERE ProfessorIDNumber LIKE @Prefix + '%' " +
                           "ORDER BY ProfessorIDNumber DESC";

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

        private void LoadNextProfessorId()
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string nextId = GenerateStudentId(conn);
                txt_professorId.Text = nextId;
                txt_professorId.ReadOnly = true;
            }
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

        private bool IsStrongPassword(string password)
        {
            return password.Length >= 8 &&
                   password.Any(char.IsUpper) &&
                   password.Any(char.IsLower) &&
                   password.Any(char.IsDigit) &&
                   password.Any(ch => !char.IsLetterOrDigit(ch));
        }

        private void btn_professorsignup_Click(object sender, EventArgs e)
        {
            string professorIdNumber = txt_professorId.Text.Trim();
            string fullName = txt_professorsfullname.Text.Trim();
            string email = txt_professorsemail.Text.Trim();
            string password = txt_professorspass.Text.Trim();
            string department = cmb_professordepartment.Text.ToString();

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
                string checkQuery = "SELECT COUNT(*) FROM Professors WHERE Email=@Email";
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
                string checkPasswordQuery = "SELECT COUNT(*) FROM Professors WHERE Password=@Password";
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
                string query = @"INSERT INTO Professors 
                                (ProfessorIDNumber, FullName, Department, Email, Password, FailedAttempts, IsVerified) 
                                VALUES (@ProfessorID, @FullName, @Department, @Email, @Password, 0, 0)";
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@ProfessorID", professorIdNumber);
                    cmd.Parameters.AddWithValue("@FullName", fullName);
                    cmd.Parameters.AddWithValue("@Department", department);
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
                            using (SqlCommand verifyCmd = new SqlCommand("UPDATE Professors SET IsVerified = 1 WHERE Email = @Email", conn))
                            {
                                verifyCmd.Parameters.AddWithValue("@Email", email);
                                verifyCmd.ExecuteNonQuery();
                            }

                            MessageBox.Show($"Signup successful! Your Professor ID is: {professorIdNumber}");
                            System.Threading.Thread.Sleep(2000);

                            ProfessorLogin profLogin = new ProfessorLogin();
                            this.Hide();
                            profLogin.ShowDialog();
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

        private void checkbox_showpass_CheckedChanged(object sender, EventArgs e)
        {
            txt_professorspass.PasswordChar = checkbox_showpass.Checked ? '\0' : '●';
        }

        private void btn_studentlogin_Click(object sender, EventArgs e)
        {
            ProfessorLogin profLogin = new ProfessorLogin();
            this.Hide();
            profLogin.ShowDialog();
            this.Close();
        }

        private void ProfessorSignup_Load(object sender, EventArgs e)
        {
            string[] Program = { "ICT" };
            for (int i = 0; i < 1; i++)
            {
                cmb_professordepartment.Items.Add(Program[i].ToString());
            }
        }

        private void guna2Panel3_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}
