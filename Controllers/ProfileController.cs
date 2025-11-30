using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using web_bán_quần_áo.Models;


namespace web_bán_quần_áo.Controllers
{
    public class ProfileController : Controller
    {
        // GET: Profile
        private MyStoreEntities db = new MyStoreEntities();

        // CHỈ COI THÔNG TIN USER ĐANG ĐĂNG NHẬP
        public ActionResult ProfileInfo()
        {
            string username = Session["Username"] as string;
            if (string.IsNullOrEmpty(username)) return RedirectToAction("Login", "Account");

            var user = db.Users.FirstOrDefault(u => u.Username == username);
            var customer = db.Customers.FirstOrDefault(c => c.Username == username);
            // đường dẫn ảnh dựa vào tên user
            string avatarPath = "~/Content/avatars/" + username + ".jpg";

            // nếu file chưa tồn tại → dùng ảnh mặc định
            if (!System.IO.File.Exists(Server.MapPath(avatarPath)))
            {
                avatarPath = "~/Content/Images/default-avatar.png";
            }

            var model = new ProfileVM
            {
                FullName = customer.CustomerName,
                Username = user.Username,
                Email = customer.CustomerEmail,
                Phone = customer.CustomerPhone,
                Address = customer.CustomerAddress,
                Avatar = avatarPath,
            };




            return View(model);
        }
        //Cập nhật profile
        public ActionResult Index()
        {
            string username = Session["Username"] as string;
            var user = db.Users.FirstOrDefault(u => u.Username == username);
            var customer = db.Customers.FirstOrDefault(c => c.Username == username);

            var model = new ProfileVM
            {
                FullName = customer.CustomerName,
                Username = user.Username,
                Email = customer.CustomerEmail,
                Phone = customer.CustomerPhone,
                Address = customer.CustomerAddress
            };
            return View(model);
        }

        // POST: cập nhật info
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult UpdateInfo(ProfileVM model)
        {
            string username = Session["Username"] as string;
            var customer = db.Customers.FirstOrDefault(c => c.Username == username);

            if (customer != null)
            {
                customer.CustomerEmail = model.Email;
                customer.CustomerPhone = model.Phone;
                customer.CustomerAddress = model.Address;
                db.SaveChanges();
                TempData["InfoSuccess"] = "Cập nhật thành công!";
            }

            return RedirectToAction("Index");
        }

        // POST: đổi mật khẩu
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult ChangePassword(ProfileVM model)
        {
            string username = Session["Username"] as string;
            var user = db.Users.FirstOrDefault(u => u.Username == username);

            if (user != null)
            {
                // Trim cả password cũ trong DB và password nhập vào
                if (user.Password.TrimEnd() == model.OldPassword.Trim())
                {
                    user.Password = model.NewPassword?.Trim(); // trim trước khi lưu
                    db.SaveChanges(); ;
                    TempData["PwSuccess"] = "Đổi mật khẩu thành công!";
                }
                else
                {
                    TempData["PwError"] = "Sai mật khẩu cũ!";
                }
            }

            return RedirectToAction("Index");
        }
    }
}
        
    
        
    
    