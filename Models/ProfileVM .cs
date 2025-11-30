using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
namespace web_bán_quần_áo.Models

{
    public class ProfileVM
    {
        // Hiển thị thông tin
         public string FullName { get; set; }
            public string Username { get; set; }  // readonly
            public string Email { get; set; }
            public string Phone { get; set; }
            public string Address { get; set; }

            // Dành cho đổi mật khẩu
            public string OldPassword { get; set; }
            public string NewPassword { get; set; }
            public string ConfirmPassword { get; set; }
            public string Avatar { get; set; }

    }

}
