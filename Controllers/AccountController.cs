using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using web_bán_quần_áo.Models;

using System.Runtime.Remoting.Messaging;
using System.Web.Security;


namespace web_bán_quần_áo.Controllers
{
    public class AccountController : Controller
    {
        private MyStoreEntities db = new MyStoreEntities();
        public ActionResult Register()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Register(RegisterVM model)
        {
            if (ModelState.IsValid)
            {
                var exitingUser = db.Users.SingleOrDefault(u => u.Username == model.UserName);
                if (exitingUser != null)
                {
                    ModelState.AddModelError("UserName", "Tên đăng nhập này đã tồn tại!");
                    return View(model);
                }

                var user = new User
                {
                    Username = model.UserName,
                    Password = model.Password,
                    UserRole = "C"
                };
                db.Users.Add(user);
                db.SaveChanges(); // User đã tồn tại trong DB


                var customer = new Customer
                {
                    CustomerName = model.CustomerName,
                    CustomerEmail = model.CustomerEmail,
                    CustomerPhone = model.CustomerNumber,
                    CustomerAddress = model.CustomerAddress,
                    Username = model.UserName
                };
                db.Customers.Add(customer);

                db.SaveChanges();

                return RedirectToAction("Index", "Trangchu");
            }
            return View(model);
        }
        public ActionResult Login()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Login(LoginVM model)
        {
            // 1. Nếu nhập sai / thiếu -> báo lỗi luôn
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            // 2. Tìm user trong database
            var user = db.Users.SingleOrDefault(u =>
                u.Username == model.UserName &&
                u.Password == model.Password &&
                u.UserRole == "C"
            );

            // 3. Nếu user TỒN TẠI → đăng nhập
            if (user != null)
            {
                Session["Username"] = user.Username;

                FormsAuthentication.SetAuthCookie(user.Username, false);

                return RedirectToAction("Index", "Trangchu");
            }

            // 4. Nếu user KHÔNG TỒN TẠI → báo lỗi
            ModelState.AddModelError("", "Tên đăng nhập hoặc mật khẩu không đúng.");

            return View(model);
        }
        [HttpPost]
    [ValidateAntiForgeryToken]
    public ActionResult Logout()
    {
        // Xóa session hoặc cookie đăng nhập
        Session.Clear();
        FormsAuthentication.SignOut(); // nếu dùng FormsAuthentication

        // Chuyển về trang chủ
        return RedirectToAction("Index", "Trangchu");
    }
}
    }

