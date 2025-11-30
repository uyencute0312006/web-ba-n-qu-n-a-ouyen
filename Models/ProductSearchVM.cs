using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace web_bán_quần_áo.Models

{
    public class ProductSearchVM
    {
        // --- Tiêu chí tìm kiếm ---
        public string Keyword { get; set; }
        public string SortOrder { get; set; }
        public int Page { get; set; }
        public decimal? MinPrice { get; set; }
        public decimal? MaxPrice { get; set; }
        public List<Product> Products { get; set; }
        public string ProductImage { get; set; }

        public string ProductName { get; set; }




        // --- Phân trang ---
        public int TotalPages { get; set; }
        public int TotalItems { get; set; }
        public int? CategoryId { get; set; }

    }
}