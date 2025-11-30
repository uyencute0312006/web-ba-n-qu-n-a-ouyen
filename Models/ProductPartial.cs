using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace web_bán_quần_áo.Models

{
    [MetadataType(typeof(ProductMetadata))]
    public partial class Product
    {
        // Không cần thêm gì ở đây
    }

    // Class chứa tên hiển thị tiếng Việt
    public class ProductMetadata
    {
        [Display(Name = "Tên sản phẩm")]
        public string ProductName { get; set; }

        [Display(Name = "Mô tả sản phẩm")]
        public string ProductDecription { get; set; }

        [Display(Name = "Giá bán")]
        public decimal ProductPrice { get; set; }

        [Display(Name = "Hình ảnh")]
        public string ProductImage { get; set; }

        [Display(Name = "Danh mục")]
        public int CategoryID { get; set; }
    }
}
