using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace web_bán_quần_áo.Models
{
    public class CartItem
    {
        public int ProductID { get; set; }
        public string ProductName { get; set; }

        public int Quantity { get; set; }
        public decimal UnitPrice { get; set; }
        public string ProductImage { get; set; } // <-- thêm cái này
        public decimal TotalPrice => Quantity * UnitPrice;
    }
}