using LTW_NHOM8.Models;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.IO;
using System.Linq;
using System.Net;
using System.Web;
using System.Web.Mvc;

namespace LTW_NHOM8.Controllers
{
    public class AdminProductController : Controller
    {
        private DB_LTWEntities db = new DB_LTWEntities();

        // Kiểm tra quyền Admin
        private bool IsAdmin()
        {
            var user = Session["USER"] as User;
            return user != null && user.Role == "ADMIN";
        }

        protected override void OnActionExecuting(ActionExecutingContext filterContext)
        {
            if (!IsAdmin())
            {
                filterContext.Result = RedirectToAction("Login", "User");
            }
            base.OnActionExecuting(filterContext);
        }

        // GET: AdminProduct
        public ActionResult Index(int page = 1)
        {
            const int pageSize = 10;
            if (page < 1) page = 1;

            var products = db.Products.OrderByDescending(p => p.ProductId);
            int totalItems = products.Count();
            int totalPages = (int)Math.Ceiling((double)totalItems / pageSize);

            var data = products
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToList();

            ViewBag.Page = page;
            ViewBag.TotalPages = totalPages;
            ViewBag.TotalItems = totalItems;

            return View(data);
        }

        // GET: AdminProduct/Create
        public ActionResult Create()
        {
            return View();
        }

        // POST: AdminProduct/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        
        public ActionResult Create(Product product, HttpPostedFileBase ImageUpload)
        {
            // Loại bỏ kiểm tra MainImage trong ModelState vì ta xử lý thủ công bằng file upload
            ModelState.Remove("MainImage");

            if (ModelState.IsValid)
            {
                try
                {
                    // Xử lý Upload ảnh
                    if (ImageUpload != null && ImageUpload.ContentLength > 0)
                    {
                        string fileName = Path.GetFileName(ImageUpload.FileName);
                        string path = Path.Combine(Server.MapPath("~/Content/img/main/"), fileName);

                        // Tạo thư mục nếu chưa có
                        string directory = Server.MapPath("~/Content/img/main/");
                        if (!Directory.Exists(directory)) Directory.CreateDirectory(directory);

                        ImageUpload.SaveAs(path);
                        product.MainImage = fileName; // Gán tên file để lưu vào DB
                    }
                    else
                    {
                        product.MainImage = "no-image.png"; // Giá trị mặc định nếu không chọn ảnh
                    }

                    product.IsActive = true;
                    db.Products.Add(product);
                    db.SaveChanges();

                    // Gán thông báo thành công
                    TempData["Success"] = "Thêm sản phẩm " + product.ProductName + " thành công!";

                    // QUAY VỀ TRANG INDEX
                    return RedirectToAction("Index");
                }
                catch (Exception ex)
                {
                    ModelState.AddModelError("", "Lỗi lưu dữ liệu: " + ex.Message);
                }
            }

            // Nếu code chạy đến đây nghĩa là có lỗi (ModelState không hợp lệ)
            // Nó sẽ trả về View Create kèm theo các thông báo lỗi cụ thể
            return View(product);
        }
        // GET: AdminProduct/Edit/5
        public ActionResult Edit(int? id)
        {
            if (id == null)
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);

            Product product = db.Products.Find(id);
            if (product == null)
                return HttpNotFound();

            return View(product);
        }

        // POST: AdminProduct/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(Product product, HttpPostedFileBase ImageUpload)
        {
            // 1. Loại bỏ kiểm tra MainImage vì ta xử lý thủ công
            ModelState.Remove("MainImage");

            if (ModelState.IsValid)
            {
                try
                {
                    // 2. Tìm đối tượng cũ trong DB
                    var existing = db.Products.Find(product.ProductId);
                    if (existing == null) return HttpNotFound();

                    // 3. Kiểm tra SKU/Slug unique (chỉ báo lỗi nếu trùng với sản phẩm KHÁC)
                    if (db.Products.Any(p => p.SKU == product.SKU && p.ProductId != product.ProductId))
                    {
                        ModelState.AddModelError("SKU", "SKU đã tồn tại!");
                        return View(product);
                    }
                    if (db.Products.Any(p => p.Slug == product.Slug && p.ProductId != product.ProductId))
                    {
                        ModelState.AddModelError("Slug", "Slug đã tồn tại!");
                        return View(product);
                    }

                    // 4. XỬ LÝ UPLOAD ẢNH
                    if (ImageUpload != null && ImageUpload.ContentLength > 0)
                    {
                        string fileName = Path.GetFileName(ImageUpload.FileName);
                        string path = Path.Combine(Server.MapPath("~/Content/img/main/"), fileName);

                        string directory = Server.MapPath("~/Content/img/main/");
                        if (!Directory.Exists(directory)) Directory.CreateDirectory(directory);

                        ImageUpload.SaveAs(path);
                        existing.MainImage = fileName; // Cập nhật tên file mới
                    }

                    // 5. CẬP NHẬT CÁC TRƯỜNG DỮ LIỆU
                    existing.SKU = product.SKU;
                    existing.ProductName = product.ProductName;
                    existing.Slug = product.Slug;
                    existing.Summary = product.Summary;
                    existing.Price = product.Price;
                    existing.Stock = product.Stock;

                    // Xử lý IsActive từ checkbox
                    //existing.IsActive = (Request.Form["IsActive"] != null && Request.Form["IsActive"].Contains("true"));
                    existing.IsActive = product.IsActive;
                    // 6. LƯU THAY ĐỔI
                    db.Entry(existing).State = EntityState.Modified;
                    db.SaveChanges();

                    TempData["Success"] = "Cập nhật sản phẩm thành công!";

                    // 7. CHUYỂN HƯỚNG VỀ INDEX (Tương tự Create)
                    return RedirectToAction("Index");
                }
                catch (Exception ex)
                {
                    // Hiển thị lỗi cụ thể nếu quá trình SaveChanges thất bại
                    ModelState.AddModelError("", "Lỗi hệ thống: " + ex.Message);
                }
            }

            // Nếu bị kẹt lại ở đây, nghĩa là ModelState.IsValid = false
            // Bạn có thể đặt breakpoint ở đây để kiểm tra lỗi trong ModelState
            return View(product);
        }
        public ActionResult Delete(int? id)
        {
            if (id == null)
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);

            Product product = db.Products.Find(id);
            if (product == null)
                return HttpNotFound();

            return View(product);
        }

        // POST: AdminProduct/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            Product product = db.Products.Find(id);
            if (product == null)
                return HttpNotFound();

            // Xóa ProductImages liên quan
            var images = db.ProductImages.Where(pi => pi.ProductId == id).ToList();
            foreach (var img in images)
            {
                db.ProductImages.Remove(img);
            }

            // Xóa CategoryDetails liên quan
            var catDetails = db.Categories.Where(c => c.Products.Any(p => p.ProductId == id))
                .SelectMany(c => c.Products.Where(p => p.ProductId == id)).ToList();

            db.Products.Remove(product);
            db.SaveChanges();

            TempData["Success"] = "Xóa sản phẩm thành công!";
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