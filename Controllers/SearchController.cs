using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using web_bán_quần_áo.Models;

namespace web_bán_quần_áo.Controllers
{
    public class SearchController : Controller
    {
        public class ProductController : Controller
        {
            private MyStoreEntities db = new MyStoreEntities();

            // Action tìm kiếm nhiều sản phẩm
            [HttpGet]
            public ActionResult Search(string keyword)
            {
                if (string.IsNullOrEmpty(keyword))
                {
                    // Nếu không nhập gì thì hiện tất cả sản phẩm
                    var allProducts = db.Products.Select(p => new ProductVM
                    {
                        ProductID = p.ProductID,
                        ProductName = p.ProductName,
                        ProductPrice = p.ProductPrice,
                        ProductImage = p.ProductImage
                    }).ToList();

                    return View("AllProducts", allProducts);
                }

                // Tìm tất cả sản phẩm có tên chứa keyword
                var matchedProducts = db.Products
                    .Where(p => p.ProductName.Contains(keyword))
                    .Select(p => new ProductVM
                    {
                        ProductID = p.ProductID,
                        ProductName = p.ProductName,
                        ProductPrice = p.ProductPrice,
                        ProductImage = p.ProductImage
                    }).ToList();

                if (matchedProducts.Count == 0)
                {
                    ViewBag.Message = "Không tìm thấy sản phẩm!";
                    return View("NotFound");
                }

                return View("AllProducts", matchedProducts);
            }

            // Action hiển thị chi tiết
            public ActionResult Details(int id)
            {
                var product = db.Products.Find(id);
                if (product == null)
                    return HttpNotFound();

                var model = new ProductDetailVM
                {
                    Product = product
                };

                return View(model);
            }
        }
    }
}