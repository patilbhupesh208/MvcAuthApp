using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Mail;
using System.Web;

namespace MvcAuthApp.Helpers
{
    public static class EmailHelper
    {
        public static void SendOtp(string toEmail, string otp)
        {
            using (var smtp = new SmtpClient("smtp.gmail.com", 587))
            {
                smtp.EnableSsl = true;
                smtp.UseDefaultCredentials = false;
                smtp.Credentials = new NetworkCredential(
                    "patilbhupesh52@gmail.com",
                    "lygo tjgx kgfd wvlo"
                );

                using (var mail = new MailMessage())
                {
                    mail.From = new MailAddress("patilbhupesh52@gmail.com", "Mvc Auth App");
                    mail.To.Add(toEmail);
                    mail.Subject = "Verify Your Account";
                    mail.Body = $"Your OTP is: {otp}";
                    mail.IsBodyHtml = false;

                    smtp.Send(mail);
                }
            }
        }
    }
}