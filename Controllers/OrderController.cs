using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using web_bán_quần_áo.Models;
using System.Data.Entity;
namespace web_bán_quần_áo.Controllers
{
    public class OrderController : Controller
    {
        // GET: Cart
        private MyStoreEntities db = new MyStoreEntities();

        // Lấy giỏ hàng từ Session
        private List<CartItem> GetCartService()
        {
            var cart = Session["Cart"] as List<CartItem>;
            if (cart == null)
            {
                cart = new List<CartItem>();
                Session["Cart"] = cart;
            }
            return cart;
        }

        // Hiển thị giỏ hàng
        public ActionResult Index()
        {
            var cart = GetCartService();
            return View(cart);
        }

        // Thêm sản phẩm vào giỏ hàng
        [HttpPost]
        public ActionResult AddItem(int ProductID, int quantity = 1)
        {
            var cart = GetCartService();
            var product = db.Products.Find(ProductID);
            if (product != null)
            {
                var item = cart.FirstOrDefault(c => c.ProductID == ProductID);
                if (item != null)
                {
                    item.Quantity += quantity;
                }
                else
                {
                    cart.Add(new CartItem
                    {
                        ProductImage = product.ProductImage,
                        ProductID = product.ProductID,
                        ProductName = product.ProductName,
                        UnitPrice = product.ProductPrice,
                        Quantity = quantity
                    });
                }
            }
            return RedirectToAction("Index");
        }

        // Xóa 1 sản phẩm
        [HttpPost]
        public ActionResult RemoveItem(int ProductID)
        {
            var cart = GetCartService();
            var item = cart.FirstOrDefault(c => c.ProductID == ProductID);
            if (item != null)
            {
                cart.Remove(item);
            }
            return RedirectToAction("Index");
        }

        // Xóa hết giỏ hàng
        [HttpPost]
        public ActionResult ClearCart()
        {
            Session["Cart"] = new List<CartItem>();
            return RedirectToAction("Index");
        }

        // Cập nhật số lượng sản phẩm
        [HttpPost]
        public ActionResult UpdateQuantity(int ProductID, int quantity)
        {
            var cart = GetCartService();
            var item = cart.FirstOrDefault(c => c.ProductID == ProductID);
            if (item != null)
            {
                item.Quantity = quantity;
            }
            return RedirectToAction("Index");
        }
        [HttpGet]
        public ActionResult Checkout()
        {
            var username = Session["Username"]?.ToString();
            if (username == null)
                return RedirectToAction("Login", "Account");

            var customer = db.Customers.FirstOrDefault(c => c.Username == username);
            if (customer == null)
                return RedirectToAction("Index", "Trangchu");

            var cart = GetCartService();

            var model = new CheckoutVM
            {
                CartItems = cart,
                CustomerID = customer.CustomerID,
                ShippingAddress = customer.CustomerAddress,
                Username = username,
                PaymentMethod = "COD", // mặc định
                ShippingMethod = "Giao hàng nhanh", // mặc định
                RecipientPhone = customer.CustomerPhone,
            };

            return View(model);
        }
        [HttpPost]
        public ActionResult PlaceOrder(CheckoutVM model)
        {
            var username = Session["Username"]?.ToString();
            var customer = db.Customers.FirstOrDefault(c => c.Username == username);
            if (customer == null)
                return RedirectToAction("Login", "Account");

            var cart = GetCartService();
            if (!cart.Any())
                return RedirectToAction("Index", "Order");
            DateTime vnTime = TimeZoneInfo.ConvertTimeBySystemTimeZoneId(
       DateTime.UtcNow, "SE Asia Standard Time");
            // Tạo Order
            Order order = new Order
            {
                CustomerID = customer.CustomerID, // tránh lỗi FK
                OrderDate = vnTime,
                TotalAmount = cart.Sum(c => c.TotalPrice),
                ShippingAddress = model.ShippingAddress,
                // ghi hình thức thanh toán
                PaymentMethod = model.PaymentMethod,

                // tình trạng thanh toán → cho mặc định "Chưa thanh toán"
                PaymentStatus = "Chưa thanh toán",

                // Cái này map từ ShippingMethod trong form
                DeliveryMethod = model.ShippingMethod
            };

            db.Orders.Add(order);
            db.SaveChanges(); // lưu Order trước

            // Thêm chi tiết đơn hàng
            foreach (var item in cart)
            {
                OrderDetail detail = new OrderDetail
                {
                    OrderID = order.OrderID,
                    ProductID = item.ProductID,
                    Quantity = item.Quantity,
                    UnitPrice = item.UnitPrice
                };
                db.OrderDetails.Add(detail);
            }
            db.SaveChanges();

            cart.Clear(); // Xóa giỏ hàng

            return RedirectToAction("OrderSuccess", new { orderId = order.OrderID });

        }
        public ActionResult OrderSuccess(int orderId)
        {
            // Lấy đơn hàng theo ID
            var order = db.Orders.FirstOrDefault(o => o.OrderID == orderId);
            if (order == null)
                return RedirectToAction("Index", "Trangchu");

            // Lấy danh sách sản phẩm của đơn hàng
            var orderDetails = db.OrderDetails
                                 .Where(d => d.OrderID == orderId)
                                 .ToList();
            DateTime vnTime = TimeZoneInfo.ConvertTimeBySystemTimeZoneId(
       DateTime.UtcNow, "SE Asia Standard Time");
            // Tạo ViewModel để gửi sang View
            var model = new OrderSuccessVM
            {
                OrderID = order.OrderID,
                OrderDate = vnTime,
                TotalAmount = order.TotalAmount,
                PaymentStatus = order.PaymentStatus,
                PaymentMethod = order.PaymentMethod,
                ShippingMethod = order.DeliveryMethod,
                ShippingAddress = order.ShippingAddress,
                OrderDetails = orderDetails
            };

            return View(model);
        }


        public ActionResult MyOrder(string search = "", string status = "All")
        {
            // Lấy username từ session
            var username = Session["Username"]?.ToString();
            var customer = db.Customers.FirstOrDefault(c => c.Username == username);
            if (customer == null) return RedirectToAction("Login", "Account");

            // Lấy dữ liệu Orders và OrderDetails ra bộ nhớ trước
            var ordersData = db.Orders
                .Where(o => o.CustomerID == customer.CustomerID)
                .Include(o => o.OrderDetails.Select(d => d.Product)) // load sản phẩm luôn
                .ToList(); // quan trọng: đưa dữ liệu ra bộ nhớ

            // Tạo view model với string.Join
            var orders = ordersData.Select(o => new MyOrderVM
            {
                OrderID = o.OrderID,
                OrderDate = o.OrderDate,
                PaymentStatus = o.PaymentStatus,
                TotalAmount = o.TotalAmount,
                ProductNames = string.Join(", ", o.OrderDetails.Select(d => d.Product.ProductName))
            }).AsQueryable(); // convert về IQueryable để filter tiếp

            // Lọc theo trạng thái nếu không phải "All"
            if (status != "All")
            {
                orders = orders.Where(o => o.PaymentStatus == status);
            }

            // Tìm kiếm theo mã đơn hàng hoặc tên sản phẩm
            if (!string.IsNullOrEmpty(search))
            {
                orders = orders.Where(o => o.OrderID.ToString().Contains(search) ||
                                           o.ProductNames.Contains(search));
            }

            // Sắp xếp theo ngày đặt hàng giảm dần
            var model = orders.OrderByDescending(o => o.OrderDate).ToList();

            // Lưu lại filter để view hiển thị
            ViewBag.SelectedStatus = status;
            ViewBag.SearchTerm = search;

            return View(model);
        }
        public ActionResult Details(int id)
        {
            // Lấy đơn hàng theo ID
            var order = db.Orders
                          .Include("OrderDetails.Product")
                          .SingleOrDefault(o => o.OrderID == id);

            if (order == null)
            {
                return HttpNotFound();
            }

            return View(order);
        }
        [HttpPost]
        public ActionResult ReorderSingle(int productId, int quantity = 1)
        {
            // Lấy sản phẩm từ database
            var product = db.Products.Find(productId);
            if (product == null)
                return HttpNotFound();

            // Lấy giỏ hàng từ session
            var cart = Session["Cart"] as List<CartItem>;
            if (cart == null)
            {
                cart = new List<CartItem>();
                Session["Cart"] = cart;
            }

            // Kiểm tra sản phẩm đã có trong giỏ chưa
            var existingItem = cart.FirstOrDefault(c => c.ProductID == product.ProductID);
            if (existingItem != null)
            {
                existingItem.Quantity += quantity;
            }
            else
            {
                cart.Add(new CartItem
                {
                    ProductID = product.ProductID,
                    ProductName = product.ProductName,
                    ProductImage = product.ProductImage,
                    UnitPrice = product.ProductPrice,
                    Quantity = quantity
                });
            }
            Session["Cart"] = cart;

            // Chuyển hướng về giỏ hàng
            return RedirectToAction("Index", "Order");
        }
        [HttpPost]
        public ActionResult ReorderAll(int orderId)
        {
            // Lấy đơn hàng
            var order = db.Orders.Include("OrderDetails.Product")
                                 .SingleOrDefault(o => o.OrderID == orderId);
            if (order == null)
                return HttpNotFound();

            var cart = Session["Cart"] as List<CartItem> ?? new List<CartItem>();

            foreach (var item in order.OrderDetails)
            {
                var existingItem = cart.FirstOrDefault(c => c.ProductID == item.ProductID);
                if (existingItem != null)
                    existingItem.Quantity += item.Quantity;
                else
                    cart.Add(new CartItem
                    {
                        ProductID = item.ProductID,
                        ProductName = item.Product.ProductName,
                        ProductImage = item.Product.ProductImage,
                        UnitPrice = item.UnitPrice,
                        Quantity = item.Quantity
                    });
            }

            Session["Cart"] = cart;

            return RedirectToAction("Index", "Order");
        }
        [HttpPost]
        public ActionResult CancelOrder(int orderId)
        {
            // Lấy đơn hàng từ DB
            var order = db.Orders.FirstOrDefault(o => o.OrderID == orderId);

            if (order == null)
            {
                // Nếu không tìm thấy đơn hàng
                return HttpNotFound();
            }

            // Chỉ cho hủy nếu đơn hàng chưa thanh toán
            if (order.PaymentStatus == "Chưa thanh toán")
            {
                order.PaymentStatus = "Đã hủy"; // Thay đổi trạng thái
                db.SaveChanges(); // Lưu vào DB
            }

            return RedirectToAction("MyOrder"); // Quay lại trang danh sách đơn
        }


    }
}



