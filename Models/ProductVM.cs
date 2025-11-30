using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace web_bán_quần_áo.Models
{
    public class ProductVM
    {
        public int ProductID { get; set; }
        public string ProductName { get; set; }
        public decimal ProductPrice { get; set; }
        public string ProductImage { get; set; }
        // --- Phân trang ---
        public int TotalPages { get; set; }
        public int TotalItems { get; set; }
        public int? CategoryId { get; set; }
        public List<Product> Products { get; set; }
        public int Rating { get; set; } // từ 0 -> 5
    }
}
