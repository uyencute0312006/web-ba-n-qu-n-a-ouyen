using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.IO;
using System.Linq;
using System.Net;
using System.Web;
using System.Web.Mvc;
using web_bán_quần_áo.Models;






namespace web_bán_quần_áo.Areas.Admin.Controllers
{
    public class ProductsController : Controller
    {
        private MyStoreEntities db = new MyStoreEntities();

        // GET: Admin/Products
        // GET: Admin/Products
        public ActionResult Index(int? categoryId, string keyword = "", string sortOrder = "", int page = 1) { 

            int pageSize = 5; // số sản phẩm mỗi trang

            // Lấy danh sách sản phẩm
            var products = db.Products.Include(p => p.Category).AsQueryable();
            // Lọc theo danh mục (CategoryID)
            if (categoryId.HasValue)
            {
                products = products.Where(p => p.CategoryID == categoryId.Value);
            }


            // Tìm kiếm
            if (!string.IsNullOrEmpty(keyword))
            {
                products = products.Where(p => p.ProductName.Contains(keyword));
            }

            // Sắp xếp
            switch (sortOrder)
            {
                case "name_asc": products = products.OrderBy(p => p.ProductName); break;
                case "name_desc": products = products.OrderByDescending(p => p.ProductName); break;
                case "price_asc": products = products.OrderBy(p => p.ProductPrice); break;
                case "price_desc": products = products.OrderByDescending(p => p.ProductPrice); break;
                default: products = products.OrderBy(p => p.ProductID); break;
            }

            // Phân trang
            int totalItems = products.Count();
            var items = products.Skip((page - 1) * pageSize).Take(pageSize).ToList();
            int totalPages = (int)Math.Ceiling((double)totalItems / pageSize);




            var vm = new ProductSearchVM
            {
                Keyword = keyword,
                SortOrder = sortOrder,
                Page = page,
                Products = items,
                TotalItems = totalItems,
                TotalPages = totalPages
            };

            return View(vm);}


        // GET: Admin/Products/Details/5
        public ActionResult Details(int? id)
        {
            if (id == null)
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);

            web_bán_quần_áo.Models.Product product = db.Products.Find(id);
            if (product == null)
                return HttpNotFound();

            return View(product);
        }

        // GET: Admin/Products/Create
        public ActionResult Create()
        {
            ViewBag.CategoryID = new SelectList(db.Categories, "CategoryID", "CategoryName");
            return View();
        }

        // POST: Admin/Products/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(web_bán_quần_áo.Models.Product product, HttpPostedFileBase ImageFile)
        {
            if (ModelState.IsValid)
            {
                // Nếu có file upload
                if (ImageFile != null && ImageFile.ContentLength > 0)
                {
                    string folderPath = Server.MapPath("~/Content/Images");

                    // Tạo thư mục nếu chưa có
                    if (!Directory.Exists(folderPath))
                    {
                        Directory.CreateDirectory(folderPath);
                    }

                    // Lấy tên file
                    string fileName = Path.GetFileName(ImageFile.FileName);
                    string fullPath = Path.Combine(folderPath, fileName);

                    // Lưu file
                    ImageFile.SaveAs(fullPath);

                    // Gán đường dẫn tương đối để lưu vào DB
                    product.ProductImage = "~/Content/Images/" + fileName;
                }

                db.Products.Add(product);
                db.SaveChanges();
                return RedirectToAction("Index");
            }

            ViewBag.CategoryID = new SelectList(db.Categories, "CategoryID", "CategoryName", product.CategoryID);
            return View(product);
        }

        // GET: Admin/Products/Edit/5
        public ActionResult Edit(int? id)
        {
            if (id == null)
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);

            web_bán_quần_áo.Models.Product product = db.Products.Find(id);
            if (product == null)
                return HttpNotFound();

            ViewBag.CategoryID = new SelectList(db.Categories, "CategoryID", "CategoryName", product.CategoryID);
            return View(product);
        }

        // POST: Admin/Products/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(web_bán_quần_áo.Models.Product product, HttpPostedFileBase ImageFile)
        {
            if (ModelState.IsValid)
            {
                // Lấy sản phẩm cũ trong DB
                var existingProduct = db.Products.AsNoTracking().FirstOrDefault(p => p.ProductID == product.ProductID);
                if (existingProduct == null)
                    return HttpNotFound();

                // Nếu có ảnh mới, upload và thay thế
                if (ImageFile != null && ImageFile.ContentLength > 0)
                {
                    string folderPath = Server.MapPath("~/hihi/Images");

                    if (!Directory.Exists(folderPath))
                    {
                        Directory.CreateDirectory(folderPath);
                    }

                    string fileName = Path.GetFileName(ImageFile.FileName);
                    string fullPath = Path.Combine(folderPath, fileName);
                    ImageFile.SaveAs(fullPath);

                    product.ProductImage = "~/Content/Images/" + fileName;
                }
                else
                {
                    // Giữ nguyên ảnh cũ nếu không chọn ảnh mới
                    product.ProductImage = existingProduct.ProductImage;
                }

                db.Entry(product).State = EntityState.Modified;
                db.SaveChanges();
                return RedirectToAction("Index");
            }

            ViewBag.CategoryID = new SelectList(db.Categories, "CategoryID", "CategoryName", product.CategoryID);
            return View(product);
        }

        // GET: Admin/Products/Delete/5
        public ActionResult Delete(int? id)
        {
            if (id == null)
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);

            web_bán_quần_áo.Models.Product product = db.Products.Find(id);
            if (product == null)
                return HttpNotFound();

            return View(product);
        }

        // POST: Admin/Products/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            web_bán_quần_áo.Models.Product product = db.Products.Find(id);

            // Xóa ảnh trên server nếu có
            if (!string.IsNullOrEmpty(product.ProductImage))
            {
                string fullPath = Server.MapPath(product.ProductImage);
                if (System.IO.File.Exists(fullPath))
                {
                    System.IO.File.Delete(fullPath);
                }
            }

            db.Products.Remove(product);
            db.SaveChanges();
            return RedirectToAction("Index");
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                db.Dispose();
            }
            base.Dispose(disposing);
        }
    }
}
