using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace web_bán_quần_áo.Models
{
    public class ProductDetailVM

    {
        public Product Product { get; set; } // Sản phẩm chi tiết
        public int Quantity { get; set; } = 1; // Số lượng sản phẩm mặc định là 1
        public decimal EstimatedValue { get; set; } // Tính giá tạm thời

        public int PageNumber { get; set; } // Trang hiện tại
        public int PageSize { get; set; } = 8; // Số sản phẩm mỗi trang

        // Danh sách và sản phẩm cùng danh mục
        public List<Product> RelatedProducts { get; set; } // Sử dụng PagedList cho sản phẩm liên quan

        // Danh sách sản phẩm bán chạy nhất cùng danh mục
        public List<Product> TopProducts { get; set; } // Sử dụng PagedList cho sản phẩm bán chạy nhất
    }
}
    
