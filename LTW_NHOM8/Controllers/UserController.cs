using LTW_NHOM8.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace LTW_NHOM8.Controllers
{
    public class UserController : Controller
    {
        private DB_LTWEntities db = new DB_LTWEntities();
        // GET: User
        public ActionResult Index()
        {
            return View();
        }

        public ActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public ActionResult Login(string LoginIdentity, string Password)
        {
            var user = db.Users.FirstOrDefault(u =>
                (u.Email == LoginIdentity || u.Phone == LoginIdentity)
                && u.Password == Password);

            if (user == null)
            {
                ViewBag.LoginError = "Sai thông tin đăng nhập";
                ViewBag.ActiveTab = "login";
                return View();
            }

            Session["USER"] = user;

            if (user.Role != null && user.Role.ToUpper() == "ADMIN")
            {
                return RedirectToAction("Revenue", "Admin");
            }

            return RedirectToAction("Shop", "Product");
        }

        public ActionResult Register()
        {
            return RedirectToAction("Login");
        }

        [HttpPost]
        public ActionResult Register(string FullName, string Email, string Phone, string Password, string ConfirmPassword)
        {
            if (Password != ConfirmPassword)
            {
                ViewBag.RegisterError = "Mật khẩu không khớp";
                ViewBag.ActiveTab = "register";
                return View("Login");
            }

            if (db.Users.Any(u => u.Email == Email))
            {
                ViewBag.RegisterError = "Email đã tồn tại";
                ViewBag.ActiveTab = "register";
                return View("Login");
            }

            if (db.Users.Any(u => u.Phone == Phone))
            {
                ViewBag.RegisterError = "Số điện thoại đã tồn tại";
                ViewBag.ActiveTab = "register";
                return View("Login");
            }

            var user = new User
            {
                FullName = FullName,
                Email = Email,
                Phone = Phone,
                Password = Password,
                Role = "CUSTOMER",
                IsActive = true
            };

            db.Users.Add(user);
            db.SaveChanges();

            TempData["Success"] = "Đăng ký thành công. Vui lòng đăng nhập!";
            return RedirectToAction("Login");
        }

        public ActionResult Logout()
        {
            Session.Remove("USER");
            return RedirectToAction("Shop", "Product");
        }

        public ActionResult UserProfile()
        {
            var sess = Session["USER"] as User;
            if (sess == null) return RedirectToAction("Login");

            var u = db.Users.Find(sess.UserId);
            if (u == null) return RedirectToAction("Login");

            return View(u);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult UserProfile([Bind(Include = "UserId,Email,Password,FullName,Phone")] User form)
        {
            var sess = Session["USER"] as User;
            if (sess == null) return RedirectToAction("Login");

            var u = db.Users.Find(sess.UserId);
            if (u == null) return RedirectToAction("Login");

            if (string.IsNullOrWhiteSpace(form.Email))
                ModelState.AddModelError("Email", "Email không được để trống.");

            if (!string.IsNullOrWhiteSpace(form.Email))
            {
                var email = form.Email.Trim();
                bool exists = db.Users.Any(x => x.Email == email && x.UserId != u.UserId);
                if (exists) ModelState.AddModelError("Email", "Email đã tồn tại.");
            }

            if (!ModelState.IsValid)
            {
                u.Email = form.Email;
                u.FullName = form.FullName;
                u.Phone = form.Phone;
                return View(u);
            }

            u.Email = form.Email.Trim();
            u.FullName = form.FullName;
            u.Phone = form.Phone;

            if (!string.IsNullOrWhiteSpace(form.Password))
            {
                u.Password = form.Password;
            }

            db.SaveChanges();

            sess.Email = u.Email;
            sess.FullName = u.FullName;
            sess.Phone = u.Phone;
            Session["USER"] = sess;

            TempData["OK"] = "Cập nhật thông tin thành công.";
            return RedirectToAction("UserProfile");
        }

    }
}