using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace MvcAuthApp.Helpers
{
    public static class OtpHelper
    {
        public static string GenerateOtp()
        {
            Random rnd = new Random();
            return rnd.Next(100000, 999999).ToString(); // 6 digit
        }
    }
}