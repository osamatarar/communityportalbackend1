using System.Net.Mail;
using System.Net;

namespace CommunityPortal.Helpers
{
    public static  class EmailHelper
    {
        private static readonly string _smtpServer = "smtp.gmail.com";
        private static readonly int _port = 587;
        private static readonly string _senderEmail = "expertdeveloper781@gmail.com";
        private static readonly string _senderName = "Abacus Consulting";
        private static readonly string _username = "expertdeveloper781@gmail.com";
        private static readonly string _password = "wmdzpfpbhekqbmik";
        private static readonly bool _enableSsl = true;

        public static async Task SendWelcomeEmailAsync(string toEmail, string fullName, string username, string password)
        {
            var subject = "Welcome to Community Portal";

            var body = $@"
<!DOCTYPE html>
<html>
<head>
  <meta charset='UTF-8'>
  <meta name='viewport' content='width=device-width, initial-scale=1.0'>
  <style>
    body {{
      font-family: Arial, sans-serif;
      background-color: #f4f4f7;
      margin: 0;
      padding: 0;
      color: #333;
    }}
    .container {{
      max-width: 600px;
      margin: 20px auto;
      background: #ffffff;
      border-radius: 8px;
      box-shadow: 0 2px 6px rgba(0,0,0,0.1);
      overflow: hidden;
    }}
    .header {{
      background: #4a90e2;
      color: #fff;
      text-align: center;
      padding: 20px;
    }}
    .header h1 {{
      margin: 0;
      font-size: 22px;
    }}
    .content {{
      padding: 30px;
      line-height: 1.6;
    }}
    .content h2 {{
      color: #4a90e2;
      margin-bottom: 10px;
    }}
    .details {{
      background: #f9f9f9;
      border: 1px solid #e0e0e0;
      padding: 15px;
      border-radius: 5px;
      margin: 20px 0;
    }}
    .details p {{
      margin: 5px 0;
      font-size: 14px;
    }}
    .footer {{
      text-align: center;
      font-size: 12px;
      color: #777;
      padding: 20px;
      background: #f4f4f7;
    }}
  </style>
</head>
<body>
  <div class='container'>
    <div class='header'>
      <h1>Welcome to Community Portal</h1>
    </div>
    <div class='content'>
      <h2>Hello {fullName},</h2>
      <p>We’re excited to let you know that your account has been created successfully. Below are your login details:</p>
      <div class='details'>
        <p><b>Username:</b> {username}</p>
        <p><b>Password:</b> {password}</p>
      </div>
      <p>Please keep this information safe. For security reasons, we recommend changing your password after your first login.</p>
      <p>We’re glad to have you on board!</p>
    </div>
    <div class='footer'>
      <p>© {DateTime.UtcNow.Year} Community Portal. All rights reserved.</p>
    </div>
  </div>
</body>
</html>";

            await SendEmailAsync(toEmail, subject, body);
        }



        public static async Task SendOtpEmail(string toEmail, string otpCode, string purpose, int expiryMinutes = 10)
        {
            var subject = $"{purpose} OTP - Community Portal";
            var body = $@"
<!DOCTYPE html>
<html lang='en'>
<head>
  <meta charset='UTF-8'>
  <meta name='viewport' content='width=device-width, initial-scale=1.0'>
  <title>OTP Verification</title>
  <style>
    body {{
      margin: 0;
      padding: 0;
      background-color: #f4f4f7;
      font-family: 'Segoe UI', Tahoma, Geneva, Verdana, sans-serif;
      color: #333;
    }}
    .container {{
      max-width: 600px;
      margin: 30px auto;
      background: #ffffff;
      padding: 40px 30px;
      border-radius: 10px;
      box-shadow: 0 4px 12px rgba(0,0,0,0.1);
    }}
    h2 {{
      color: #2c3e50;
      font-size: 22px;
      margin-bottom: 20px;
    }}
    p {{
      font-size: 15px;
      line-height: 1.6;
      margin: 8px 0;
    }}
    .otp {{
      display: inline-block;
      font-size: 28px;
      font-weight: bold;
      color: #ffffff;
      background: #4a90e2;
      padding: 12px 25px;
      border-radius: 6px;
      letter-spacing: 4px;
      margin: 20px 0;
    }}
    .footer {{
      font-size: 13px;
      color: #777;
      margin-top: 30px;
      text-align: center;
      border-top: 1px solid #eee;
      padding-top: 15px;
    }}
  </style>
</head>
<body>
  <div class='container'>
    <h2>Hello,</h2>
    <p>We received a request to use a One-Time Password (OTP) for <b>{purpose}</b>.</p>
    <p>Please use the OTP below:</p>
    <div class='otp'>{otpCode}</div>
    <p>This OTP will expire in <b>{expiryMinutes} minutes</b>. Do not share it with anyone for security reasons.</p>
    <p>If you did not request this, you can safely ignore this email.</p>
    <div class='footer'>
      © {DateTime.UtcNow.Year} Community Portal. All rights reserved.
    </div>
  </div>
</body>
</html>";


            await SendEmailAsync(toEmail, subject, body);
        }

        private static async Task SendEmailAsync(string toEmail, string subject, string body)
        {
            using (var client = new SmtpClient(_smtpServer, _port))
            {
                client.Credentials = new NetworkCredential(_username, _password);
                client.EnableSsl = _enableSsl;

                var mailMessage = new MailMessage
                {
                    From = new MailAddress(_senderEmail, _senderName),
                    Subject = subject,
                    Body = body,
                    IsBodyHtml = true
                };

                mailMessage.To.Add(toEmail);

                await client.SendMailAsync(mailMessage);
            }
        }
    }
}

