using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace web_bán_quần_áo.Models
{
    public class OrderSuccessVM
    {
        public int OrderID { get; set; }
        // Lưu giờ đặt hàng, đã là giờ Việt Nam
        public DateTime OrderDate { get; set; }

        // Hiển thị ngày giờ dạng dd/MM/yyyy HH:mm
        public string OrderDateVN
        {
            get
            {
                return OrderDate.ToString("dd/MM/yyyy HH:mm");
            }
        }
        public decimal TotalAmount { get; set; }
        public string PaymentStatus { get; set; }
        public string PaymentMethod { get; set; }
        public string ShippingMethod { get; set; }
        public string ShippingAddress { get; set; }
        public List<OrderDetail> OrderDetails { get; set; }  // chứa sản phẩm, số lượng, giá, tổng tiền
    }
}