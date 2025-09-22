using Google.Apis.Auth.OAuth2;
using Google.Apis.Gmail.v1;
using Google.Apis.Gmail.v1.Data;
using Google.Apis.Services;
using Google.Apis.Util.Store;
using MimeKit;
using System;
using System.IO;
using System.Threading;

public static class AppHelpers
{
    private static string[] Scopes = { GmailService.Scope.GmailSend };
    private static string ApplicationName = "ASUS";

    public static void SendOtpWithGmailApi(string toEmail, string otp)
    {
        try
        {
            UserCredential credential;

            using (var stream = new FileStream("credentials.json", FileMode.Open, FileAccess.Read))
            {
                string credPath = "token.json";
                credential = GoogleWebAuthorizationBroker.AuthorizeAsync(
                    GoogleClientSecrets.FromStream(stream).Secrets,
                    Scopes,
                    "user",
                    CancellationToken.None,
                    new FileDataStore(credPath, true)).Result;
            }

            // Create Gmail API service
            var service = new GmailService(new BaseClientService.Initializer()
            {
                HttpClientInitializer = credential,
                ApplicationName = ApplicationName,
            });

            // Build the email message
            var message = new MimeMessage();
            message.From.Add(new MailboxAddress("Attendance System", "youraccount@gmail.com"));
            message.To.Add(MailboxAddress.Parse(toEmail));
            message.Subject = "Your OTP Code";
            message.Body = new TextPart("plain")
            {
                Text = $"Use verication code {otp} for  authentication."
            };

            // Convert to raw bytes
            using (var ms = new MemoryStream())
            {
                message.WriteTo(ms);
                var rawMessage = new Message
                {
                    Raw = Base64UrlEncode(ms.ToArray())
                };

                service.Users.Messages.Send(rawMessage, "me").Execute();
            }
        }
        catch (Exception ex)
        {
            System.Windows.Forms.MessageBox.Show("Error sending email: " + ex.Message);
        }
    }

    private static string Base64UrlEncode(byte[] input)
    {
        return Convert.ToBase64String(input)
            .Replace('+', '-')
            .Replace('/', '_')
            .Replace("=", "");
    }
}
