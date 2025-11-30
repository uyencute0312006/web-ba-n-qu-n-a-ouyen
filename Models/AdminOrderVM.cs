using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace web_bán_quần_áo.Models
{
   
        public class AdminOrderVM
        {
            public int OrderID { get; set; }
            public string CustomerName { get; set; }
            public decimal TotalAmount { get; set; }
            public string PaymentStatus { get; set; }
            public string ShippingAddress { get; set; }
            public DateTime OrderDate { get; set; } // vẫn giữ UTC
            public string OrderDateVN
            {
                get
                {
                    return TimeZoneInfo.ConvertTimeBySystemTimeZoneId(
                        OrderDate, "SE Asia Standard Time").ToString("dd/MM/yyyy HH:mm");
                }
            }
        }

    }
