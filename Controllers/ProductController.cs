using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Web.Razor.Tokenizer.Symbols;
using web_bán_quần_áo.Models;


namespace web_bán_quần_áo.Controllers
{
    public class ProductController : Controller
    {
        private MyStoreEntities db = new MyStoreEntities();

        // Hiển thị danh mục
        public ActionResult Categories()
        {
            var categories = db.Categories.ToList();  // Lấy tất cả category từ DB
            return View(categories);
        }

        // Hiển thị sản phẩm theo category
       public ActionResult ListByCategory(int? categoryId)
        {
            var products = db.Products
                             .Include(p => p.Category)
                             .Where(p => p.CategoryID == categoryId)
                             .ToList();

            return View(products);
        }


        // Chi tiết sản phẩm
        public ActionResult Details(int id, int? categoryId, int page = 1)
        {
          
            // Lấy sản phẩm chi tiết theo ID
            var product = db.Products.Find(id);
            if (product == null) return HttpNotFound();
            // Lưu categoryId để gửi sang View
            ViewBag.CategoryID = categoryId ?? product.CategoryID;

            // Tính giá tạm tính
            int quantity = 1;
            decimal estimatedValue = product.ProductPrice * quantity;

            // Lấy 8 sản phẩm cùng danh mục
            var relatedProducts = db.Products
                                    .Where(p => p.CategoryID == product.CategoryID && p.ProductID != id)
                                    .Take(8)
                                    .ToList();

            // Lấy 8 sản phẩm bán chạy nhất cùng danh mục
            var topProductsQuery = db.Products
                .Where(p => p.CategoryID == product.CategoryID)
                .Select(p => new
                {
                    Product = p,
                    QuantitySold = p.OrderDetails
                                    .Sum(od => (int?)od.Quantity) ?? 0   // FIX: tránh lỗi NULL
                })
                .OrderByDescending(x => x.QuantitySold)
                .Take(8)
                .ToList();

            var topProducts = topProductsQuery.Select(x => x.Product).ToList();

            // Tạo ViewModel
            var viewModel = new ProductDetailVM
            {
                Product = product,
                Quantity = quantity,
                EstimatedValue = estimatedValue,
                RelatedProducts = relatedProducts,
                TopProducts = topProducts
            };

            return View(viewModel);
        }
        public ActionResult Featured(int page = 1)
        {
            int pageSize = 8; // số sản phẩm trên mỗi trang

            // Sắp xếp trước khi Skip để LINQ to Entities không lỗi
            var products = db.Products.OrderBy(p => p.ProductID);

            // Tổng số sản phẩm
            int totalItems = products.Count();

            // Lấy sản phẩm cho trang hiện tại
            var items = products.Skip((page - 1) * pageSize)
                                .Take(pageSize)
                                .ToList();

            // Tính tổng số trang
            int totalPages = (int)Math.Ceiling((double)totalItems / pageSize);

            // Truyền thông tin phân trang sang View
            ViewBag.CurrentPage = page;
            ViewBag.TotalPages = totalPages;

            return View(items);
        }


        public ActionResult Search(string keyword)
            {
                if (string.IsNullOrEmpty(keyword))
                {
                    // nếu không nhập gì, trả về tất cả sản phẩm hoặc trang rỗng
                    return View(new List<Product>());
                }

                // tìm sản phẩm theo tên chứa từ khóa
                var products = db.Products
                                 .Where(p => p.ProductName.Contains(keyword))
                                 .ToList();

                return View(products);
            }
        public ActionResult Featured2()
        {
            // Danh sách ID sản phẩm nổi bật mà bạn muốn hiển thị
            var featuredIds = new List<int> { 1, 3, 5, 7 }; // thay bằng ID thật trong database
            List<ProductVM> products = db.Products
                .Where(p => featuredIds.Contains(p.ProductID))
                             .Select(p => new ProductVM
                             {
                                 ProductID = p.ProductID,
                                 ProductName = p.ProductName,
                                 ProductPrice = p.ProductPrice,
                                 ProductImage = p.ProductImage
                             })
                             .ToList();

            // Nếu muốn hiển thị theo đúng thứ tự trong featuredIds
            products = featuredIds.Select(id => products.FirstOrDefault(p => p.ProductID == id))
                                  .Where(p => p != null)
                                  .ToList();

            return PartialView("_Featured2", products); // partial view
        }
    }

    }


