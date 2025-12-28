using MvcAuthApp.Helpers;
using MvcAuthApp.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Web.Security;

namespace MvcAuthApp.Controllers
{
    [AllowAnonymous] // ✅ Controller-level allow
    public class AccountController : Controller
    {
        // GET: Account
        public ActionResult Index()
        {
            return View();
        }

        AuthDbMVCEntities db = new AuthDbMVCEntities();

        // ✅ ALLOW WITHOUT LOGIN
        [AllowAnonymous]
        public ActionResult Register()
        {
            return View();
        }

        [HttpPost]
        [AllowAnonymous]
        public ActionResult Register(User model)
        {
            if (ModelState.IsValid)
            {
                model.PasswordHash = PasswordHelper.HashPassword(Request["Password"]);
                model.Role = "User";

                model.IsActive = false;
                model.EmailVerified = (bool?)false;

                model.OtpCode = OtpHelper.GenerateOtp();
                model.OtpExpiry = DateTime.Now.AddMinutes(10);
                model.CreatedAt = DateTime.Now;

                db.Users.Add(model);
                db.SaveChanges();

                EmailHelper.SendOtp(model.Email, model.OtpCode);

                return RedirectToAction("VerifyOtp", new { email = model.Email });
            }
            return View(model);
        }

        // ✅ ALLOW WITHOUT LOGIN
        [AllowAnonymous]
        public ActionResult Login()
        {
            return View();
        }

        [HttpPost]
        [AllowAnonymous]
        public ActionResult Login(string email, string password)
        {
            string cleanEmail = email.Trim().ToLower();
            string hash = PasswordHelper.HashPassword(password);

            var user = db.Users.FirstOrDefault(x =>
                x.Email.Trim().ToLower() == cleanEmail &&
                x.PasswordHash == hash &&
                x.IsDeleted == false &&
                x.IsActive == true
             );


            if (user == null)
            {
                ViewBag.Error = "Invalid credentials";
                return View();
            }

            FormsAuthentication.SetAuthCookie(user.Email, false);
            Session["UserId"] = user.UserId;
            Session["FullName"] = user.FullName;
            Session["Role"] = user.Role;

            return RedirectToAction("Dashboard", "Home");
        }

        public ActionResult Logout()
        {
            Session.Clear();
            Session.Abandon();

            return RedirectToAction("Login");
        }

        [AllowAnonymous]
        public ActionResult VerifyOtp(string email)
        {
            ViewBag.Email = email;
            return View();
        }

        [HttpPost]
        [AllowAnonymous]
        public ActionResult VerifyOtp(string email, string otp)
        {
            var user = db.Users.FirstOrDefault(x => x.Email == email);

            if (user != null &&
                user.OtpCode == otp &&
                user.OtpExpiry > DateTime.Now)
            {
                user.EmailVerified = true;
                user.IsActive = true;
                user.OtpCode = null;

                db.SaveChanges();

                return RedirectToAction("Login");
            }

            ViewBag.Error = "Invalid or Expired OTP";
            return View();
        }

        [AllowAnonymous]
        public ActionResult ForgotPassword()
        {
            return View();
        }

        [HttpPost]
        [AllowAnonymous]
        public ActionResult ForgotPassword(string email)
        {
            var user = db.Users.FirstOrDefault(x => x.Email.Trim().ToLower() == email.Trim().ToLower());

            if (user == null)
            {
                ViewBag.Message = "Email not found";
                return View();
            }

            user.OtpCode = OtpHelper.GenerateOtp();
            user.OtpExpiry = DateTime.Now.AddMinutes(10);

            db.SaveChanges();

            EmailHelper.SendOtp(user.Email, user.OtpCode);

            return RedirectToAction("VerifyForgotOtp", new { email = email });
        }

        [AllowAnonymous]
        public ActionResult VerifyForgotOtp(string email)
        {
            ViewBag.Email = email;
            return View();
        }

        [HttpPost]
        [AllowAnonymous]
        public ActionResult VerifyForgotOtp(string email, string otp)
        {
            var user = db.Users.FirstOrDefault(x => x.Email.Trim().ToLower() == email.Trim().ToLower());

            if (user != null &&
                user.OtpCode == otp &&
                user.OtpExpiry > DateTime.Now)
            {
                return RedirectToAction("ResetPassword", new { email = email });
            }

            ViewBag.Error = "Invalid or expired OTP";
            ViewBag.Email = email;
            return View();
        }

        [AllowAnonymous]
        public ActionResult ResetPassword(string email)
        {
            ViewBag.Email = email;
            return View();
        }

        [HttpPost]
        [AllowAnonymous]
        public ActionResult ResetPassword(string email, string newPassword)
        {
            var user = db.Users.FirstOrDefault(x => x.Email == email);

            if (user == null)
                return RedirectToAction("Login");

            // 🔐 Update password
            user.PasswordHash = PasswordHelper.HashPassword(newPassword);

            // 🔥 ACTIVATE USER
            user.IsActive = true;
            user.EmailVerified = true;

            // 🔐 Clear OTP
            user.OtpCode = null;
            user.OtpExpiry = null;

            db.SaveChanges();

            return RedirectToAction("Login");
        }

        public ActionResult TestMail()
        {
            EmailHelper.SendOtp("pankaj123@mailinator.com", "123456789");
            return Content("Mail Sent");
        }


    }

}