using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;


namespace web_bán_quần_áo.Models
{
    [MetadataType(typeof(OrderMetadata))]
    public partial class Order
    {
        // Không cần thêm gì ở đây
    }

    public class OrderMetadata
    {

        public int OrderID { get; set; }

        [DisplayName("Ngày đặt")]
        public DateTime OrderDate { get; set; }

        [DisplayName("Tổng tiền")]
        public decimal TotalAmount { get; set; }

        [DisplayName("Trạng thái thanh toán")]
        public string PaymentStatus { get; set; }


        [DisplayName("Địa chỉ giao hàng")]
        public string ShippingAddress { get; set; }

        [DisplayName("Khách hàng")]
        public Customer Customer { get; set; }

        public int CustomerID { get; set; }
    }
}
