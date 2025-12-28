using MvcAuthApp.Helpers;
using MvcAuthApp.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace MvcAuthApp.Controllers
{
    [Authorize]
    public class AdminController : Controller
    {
        AuthDbMVCEntities db = new AuthDbMVCEntities();

        private bool IsAdmin()
        {
            return Session["Role"]?.ToString() == "Admin";
        }
        // GET: Admin
        public ActionResult Index()
        {
            if (Session["UserId"] == null || Session["Role"]?.ToString() != "Admin")
            {
                return RedirectToAction("Login", "Account");
            }


            return View();
        }

        public ActionResult Users()
        {
            if (!IsAdmin()) return RedirectToAction("Login", "Account");

            var users = db.Users
                .Where(u => u.IsDeleted == false)
                .ToList();
            return View(users);
        }

        public ActionResult Toggle(int id)
        {
            if (!IsAdmin()) return RedirectToAction("Login", "Account");

            var user = db.Users.Find(id);
            user.IsActive = !user.IsActive;
            db.SaveChanges();

            return RedirectToAction("Users");
        }

        public ActionResult ChangeRole(int id, string role)
        {
            if (!IsAdmin()) return RedirectToAction("Login", "Account");

            var user = db.Users.Find(id);
            user.Role = role;
            db.SaveChanges();

            return RedirectToAction("Users");
        }

        public ActionResult Delete(int id)
        {
            if (Session["Role"]?.ToString() != "Admin")
                return RedirectToAction("Login", "Account");

            var user = db.Users.Find(id);
            if (user == null)
                return HttpNotFound();

            user.IsDeleted = true;
            user.IsActive = false; // optional but recommended

            db.SaveChanges();

            TempData["Success"] = "User deleted successfully (soft delete).";
            return RedirectToAction("Users");
        }

        public ActionResult DeletedUsers()
        {
            if (Session["Role"]?.ToString() != "Admin")
                return RedirectToAction("Login", "Account");

            var users = db.Users
                .Where(u => u.IsDeleted == true)
                .ToList();

            return View(users);
        }

        public ActionResult Restore(int id)
        {
            if (Session["Role"]?.ToString() != "Admin")
                return RedirectToAction("Login", "Account");

            var user = db.Users.Find(id);
            if (user == null)
                return HttpNotFound();

            user.IsDeleted = false;
            user.IsActive = true;

            db.SaveChanges();

            TempData["Success"] = "User restored successfully.";

            return RedirectToAction("DeletedUsers");
        }



        [Authorize]
        public ActionResult ResetPassword(int id)
        {
            if (!IsAdmin())
                return RedirectToAction("Login", "Account");

            var user = db.Users.Find(id);
            if (user == null)
                return HttpNotFound();

            return View(user);
        }

        [HttpPost]
        [Authorize]
        public ActionResult ResetPassword(int id, string newPassword)
        {
            if (!IsAdmin())
                return RedirectToAction("Login", "Account");

            var user = db.Users.Find(id);
            if (user == null)
                return HttpNotFound();

            // 🔐 HASH PASSWORD
            user.PasswordHash = PasswordHelper.HashPassword(newPassword);

            // ✅ ACTIVATE USER
            user.IsActive = true;
            user.EmailVerified = true;

            // 🔐 CLEAR OTP DATA
            user.OtpCode = null;
            user.OtpExpiry = null;

            db.SaveChanges();

            TempData["Success"] = "Password reset successfully";

            return RedirectToAction("Users");
        }


    }
}