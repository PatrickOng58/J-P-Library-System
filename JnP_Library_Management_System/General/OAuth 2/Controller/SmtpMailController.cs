using Google.Apis.Auth.OAuth2;
using Google.Apis.Gmail.v1;
using Google.Apis.Gmail.v1.Data;
using Google.Apis.Services;
using Google.Apis.Util.Store;
using MimeKit;
using System;
using System.IO;
using System.Threading;
using System.Windows.Forms;

namespace JnP_Library_Management_System.General.SMTP.Controller
{
    public class SmtpMailController
    {
        public void SendWelcomeEmail_OAuth(string memberEmail, string memberName, string memberCode)
        {
            try
            {
                UserCredential credential;
                string[] Scopes = { GmailService.Scope.GmailSend };
                string ApplicationName = "JNP Library Mailer";

                using (var stream = new FileStream(@"..\..\Resources\credentials.json", FileMode.Open, FileAccess.Read))
                {
                    string credPath = "token.json";
                    credential = GoogleWebAuthorizationBroker.AuthorizeAsync(
                        GoogleClientSecrets.FromStream(stream).Secrets,
                        Scopes,
                        "user",
                        CancellationToken.None,
                        new FileDataStore(credPath, true)).Result;
                }

                // Create Gmail service
                var service = new GmailService(new BaseClientService.Initializer()
                {
                    HttpClientInitializer = credential,
                    ApplicationName = ApplicationName,
                });

                var message = new MimeMessage();
                message.From.Add(new MailboxAddress("J&P Library", "jnpholdingss@gmail.com"));
                message.To.Add(new MailboxAddress(memberName, memberEmail));
                message.Subject = "Welcome to our J&P Library Big Family!";

                string logoUrl = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, @"..\..\Resources\jnp-logo.png");
                string htmlBody = $@"
<div style='font-family: Arial; padding: 20px; color: #333;'>
            <div style='padding: 10px;'>
                 <img src='cid:jnpLogo' alt='J&P Library Logo' style='width:140px; height:auto; display:block;'>
            </div>
            <h2 style='color: #2a7ae2;'>Welcome to Our J&P Library Big Family, {memberName}!</h2>
            <p>We’re excited to have you as part of our library community.</p>
            <p><strong>Your Member Code: {memberCode}</strong></p>
            <p>You can now enjoy borrowing books, attending library events, and exploring our digital collection.</p>
            <br>
            <p>Best regards,<br><strong>J&P Library Team</strong><br>Johor Bahru, Johor, Malaysia</p>
        div>";

                var bodyBuilder = new BodyBuilder();
                bodyBuilder.HtmlBody = htmlBody;
                var image = bodyBuilder.LinkedResources.Add(logoUrl);
                image.ContentId = "jnpLogo"; // must match cid in <img>
                image.ContentType.MediaType = "image/png";
                image.ContentType.Name = Path.GetFileName(logoUrl);

                message.Body = bodyBuilder.ToMessageBody();

                using (var memoryStream = new MemoryStream())
                {
                    message.WriteTo(memoryStream);
                    var gmailMessage = new Google.Apis.Gmail.v1.Data.Message
                    {
                        Raw = Base64UrlEncode(memoryStream.ToArray())
                    };

                    service.Users.Messages.Send(gmailMessage, "me").Execute();
                }
            }
            catch (Exception ex)
            {
                DevExpress.XtraEditors.XtraMessageBox.Show("Failed to send email: " + ex.Message, "Email Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Helper for Base64 URL encoding
        private static string Base64UrlEncode(byte[] input)
        {
            return Convert.ToBase64String(input)
                .Replace('+', '-')
                .Replace('/', '_')
                .Replace("=", "");
        }
        //send an email to new member once registered
        //public void SendWelcomeEmail(string memberEmail, string memberName, string memberCode)
        //{
        //    try
        //    {
        //        MailMessage mail = new MailMessage();
        //        mail.From = new MailAddress("jnpholdingss@gmail.com", "J&P Library");
        //        mail.To.Add(memberEmail);
        //        mail.Subject = "Welcome to our J&P Library Big Family!";
        //        mail.IsBodyHtml = true;

        //        string logoPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, @"..\..\Resources\jnp-logo.png");

        //        //I let my logo png not downloadable to drive
        //        LinkedResource logo = new LinkedResource(logoPath, MediaTypeNames.Image.Jpeg);
        //        logo.ContentId = "jnpLogo";
        //        logo.TransferEncoding = TransferEncoding.Base64;

        //        // HTML 
        //        mail.Body = $@"
        //<div style='font-family: Arial; padding: 20px; color: #333;'>
        //    <div style='padding: 10px;'>
        //         <img src='cid:jnpLogo' alt='J&P Library Logo' style='width:140px; height:auto; display:block;'>
        //    </div>
        //    <h2 style='color: #2a7ae2;'>Welcome to Our J&P Library Big Family, {memberName}!</h2>
        //    <p>We’re excited to have you as part of our library community.</p>
        //    <p><strong>Your Member Code: {memberCode}</strong></p>
        //    <p>You can now enjoy borrowing books, attending library events, and exploring our digital collection.</p>
        //    <br>
        //    <p>Best regards,<br><strong>J&P Library Team</strong><br>Johor Bahru, Johor, Malaysia</p>
        //</div>";

        //        AlternateView view = AlternateView.CreateAlternateViewFromString(mail.Body, null, MediaTypeNames.Text.Html);
        //        view.LinkedResources.Add(logo);
        //        mail.AlternateViews.Add(view);

        //        SmtpClient smtp = new SmtpClient("smtp.gmail.com")
        //        {
        //            Port = 587,
        //            Credentials = new NetworkCredential("jnpholdingss@gmail.com", "lzsj hnmr fpts lvef"),
        //            EnableSsl = true
        //        };

        //        smtp.Send(mail);
        //    }
        //    catch (Exception ex)
        //    {
        //        DevExpress.XtraEditors.XtraMessageBox.Show("Failed to send welcome email: " + ex.Message, "Email Error",MessageBoxButtons.OK, MessageBoxIcon.Error);
        //    }
        //}
    }
}
