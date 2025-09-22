using Guna.UI2.WinForms;
using System;
using System.Windows.Forms;

namespace ONLINE_SYSTEM
{
    public partial class OTPForm : Form
    {
        private string email;
        private string generatedOtp;
        private int timeLeft = 60; // 60 seconds countdown

        public string EnteredOtp { get; private set; }

        public OTPForm(string userEmail, string otp)
        {
            InitializeComponent();
            email = userEmail;
            generatedOtp = otp;

            SetupTimer();
            SetupOtpBoxes();
        }

        // ================================
        // Setup OTP Textboxes Behavior
        // ================================
        private void SetupOtpBoxes()
        {
            txt1.TextChanged += (s, e) => MoveNext(txt1, txt2);
            txt2.TextChanged += (s, e) => MoveNext(txt2, txt3);
            txt3.TextChanged += (s, e) => MoveNext(txt3, txt4);
            txt4.TextChanged += (s, e) => MoveNext(txt4, txt5);
            txt5.TextChanged += (s, e) => MoveNext(txt5, txt6);

            txt2.KeyDown += (s, e) => MoveBack(txt2, txt1, e);
            txt3.KeyDown += (s, e) => MoveBack(txt3, txt2, e);
            txt4.KeyDown += (s, e) => MoveBack(txt4, txt3, e);
            txt5.KeyDown += (s, e) => MoveBack(txt5, txt4, e);
            txt6.KeyDown += (s, e) => MoveBack(txt6, txt5, e);
        }

        private void MoveNext(Guna2TextBox current, Guna2TextBox next)
        {
            if (current.Text.Length == 1) // auto jump when 1 digit is typed
                next.Focus();
        }

        private void MoveBack(Guna2TextBox current, Guna2TextBox previous, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Back && string.IsNullOrEmpty(current.Text))
                previous.Focus();
        }

        // ================================
        // Timer Setup
        // ================================
        private void SetupTimer()
        {
            timer1.Interval = 1000; // 1 second
            timer1.Tick += CountdownTimer_Tick;
            timer1.Start();

            timeLeft = 60;
            lblTimer.Text = $"Time left: {timeLeft} seconds";
            linklbl_resentotp.Enabled = false; // disabled at first
        }

        private void CountdownTimer_Tick(object sender, EventArgs e)
        {
            if (timeLeft > 0)
            {
                lblTimer.Text = $"Time left: {timeLeft} seconds";
                timeLeft--;
            }
            else
            {
                timer1.Stop();
                lblTimer.Text = "OTP expired. Please resend.";
                linklbl_resentotp.Enabled = true; // Enable resend
                ClearOtpFields();
            }
        }

        // ================================
        // Get OTP Input
        // ================================
        private string GetEnteredOtpCode()
        {
            return txt1.Text + txt2.Text + txt3.Text + txt4.Text + txt5.Text + txt6.Text;
        }

        // ================================
        // Verify Button
        // ================================
        private void btn_verify_Click(object sender, EventArgs e)
        {
            EnteredOtp = GetEnteredOtpCode();

            if (string.IsNullOrEmpty(EnteredOtp) || EnteredOtp.Length < 6)
            {
                MessageBox.Show("Please enter the 6-digit OTP code.");
                return;
            }

            if (EnteredOtp == generatedOtp)
            {
                timer1.Stop();
                MessageBox.Show("OTP verified successfully!");
                ClearOtpFields();

                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            else
            {
                MessageBox.Show("Invalid OTP. Try again.");
                ClearOtpFields();
                txt1.Focus();
            }
        }

        // ================================
        // Resend OTP
        // ================================
        private void linklbl_resentotp_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            try
            {
                // Generate new OTP
                Random rand = new Random();
                generatedOtp = rand.Next(100000, 999999).ToString();

                // Send new OTP to Gmail
                AppHelpers.SendOtpWithGmailApi(email, generatedOtp);

                // Reset timer
                timeLeft = 60;
                linklbl_resentotp.Enabled = false;
                timer1.Start();
                lblTimer.Text = $"Time left: {timeLeft} seconds";

                ClearOtpFields();
                txt1.Focus();

                MessageBox.Show("A new OTP has been sent to your Gmail.");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error resending OTP: " + ex.Message);
            }
        }

        // ================================
        // Clear OTP Fields
        // ================================
        private void ClearOtpFields()
        {
            txt1.Clear();
            txt2.Clear();
            txt3.Clear();
            txt4.Clear();
            txt5.Clear();
            txt6.Clear();
        }
    }
}
