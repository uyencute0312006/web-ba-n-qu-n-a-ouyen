using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace web_bán_quần_áo.Models
{
    public class MyOrderVM
    {
        
    public int OrderID { get; set; }               // Mã đơn hàng
        public DateTime OrderDate { get; set; }        // Ngày đặt
        public string PaymentStatus { get; set; }      // Trạng thái đơn
        public decimal TotalAmount { get; set; }       // Tổng tiền
        public string ProductNames { get; set; }       // Tên sản phẩm ghép lại
    }
}