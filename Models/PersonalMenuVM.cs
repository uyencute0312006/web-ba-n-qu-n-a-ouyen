using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace web_bán_quần_áo.Models
{
    public class PersonalMenuVM
    {
        // Người dùng đã đăng nhập hay chưa
        public bool IsLoggedIn { get; set; }

        // Tên hiển thị khi đã đăng nhập
        public string Username { get; set; }

        // Số lượng món trong giỏ
        public int CartCount { get; set; }

        // (tuỳ chọn) link đến trang chủ
        public string HomeUrl { get; set; } = "/TrangChu/Gioithieu";
    }
}