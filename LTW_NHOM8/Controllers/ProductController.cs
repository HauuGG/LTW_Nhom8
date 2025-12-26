using LTW_NHOM8.Models;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Net;
using System.Web;
using System.Web.Mvc;
using System.Data.Entity;
namespace LTW_NHOM8.Controllers
{
    public class ProductController : Controller
    {
        private DB_LTWEntities db = new DB_LTWEntities();

        // GET: Product
        public ActionResult Index()
        {
            return View();
        }
        public ActionResult Shop(string q, string price, int? categoryId, int page = 1, string sort = "new")
        {
            var products = db.Products.Where(p => p.IsActive == true).AsQueryable();

            // Search
            if (!string.IsNullOrWhiteSpace(q))
            {
                q = q.Trim();
                products = products.Where(p => p.ProductName.Contains(q) || p.SKU.Contains(q));
            }

            // Price filter
            if (!string.IsNullOrWhiteSpace(price))
            {
                var arr = price.Split('-');
                if (arr.Length == 2
                    && long.TryParse(arr[0], out long min)
                    && long.TryParse(arr[1], out long max))
                {
                    products = products.Where(p => p.Price >= min && p.Price <= max);
                }
            }

            // Category filter
            if (categoryId.HasValue)
            {
                products = products.Where(p => p.Categories.Any(c => c.CategoryId == categoryId.Value));
            }

            // ✅ SORT
            switch ((sort ?? "").ToLower())
            {
                case "old":        // cũ -> mới
                    products = products.OrderBy(p => p.ProductId);
                    break;

                case "price_asc":  // giá thấp -> cao
                    products = products.OrderBy(p => p.Price);
                    break;

                case "price_desc": // giá cao -> thấp
                    products = products.OrderByDescending(p => p.Price);
                    break;

                case "new":        // mới -> cũ
                default:
                    products = products.OrderByDescending(p => p.ProductId);
                    break;
            }

            // ✅ Pagination (9 sản phẩm / trang)
            int pageSize = 9;
            int total = products.Count();
            int totalPages = (int)Math.Ceiling((double)total / pageSize);

            var data = products.Skip((page - 1) * pageSize).Take(pageSize).ToList();

            // pass cho View để giữ query khi phân trang / sorting
            ViewBag.Page = page;
            ViewBag.TotalPages = totalPages;
            ViewBag.Q = q;
            ViewBag.Price = price;
            ViewBag.CategoryId = categoryId;
            ViewBag.Sort = sort;

            return View(data);
        }

        public ActionResult Details(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }

            // include ProductImages and Category -> CategoryGroup (để xác định hãng)
            var product = db.Products
                .Include(p => p.ProductImages)
                .Include(p => p.Categories.Select(c => c.CategoryGroup))
                .FirstOrDefault(p => p.ProductId == id && p.IsActive == true);

            if (product == null)
            {
                return HttpNotFound();
            }

            // Tìm category thuộc nhóm "Hãng" của product (ưu tiên GroupCode == "brand" hoặc GroupName chứa "Hãng"/"Brand")
            var brandCategoryIds = product.Categories
                .Where(c => c.CategoryGroup != null &&
                           (
                               (c.CategoryGroup.GroupCode != null && c.CategoryGroup.GroupCode.Equals("brand", StringComparison.OrdinalIgnoreCase))
                               || (c.CategoryGroup.GroupName != null && (c.CategoryGroup.GroupName.IndexOf("hãng", StringComparison.OrdinalIgnoreCase) >= 0 || c.CategoryGroup.GroupName.IndexOf("brand", StringComparison.OrdinalIgnoreCase) >= 0))
                           ))
                .Select(c => c.CategoryId)
                .ToList();

            // Nếu không tìm được category thuộc nhóm Hãng, fallback lấy tất cả category của product
            if (!brandCategoryIds.Any())
            {
                brandCategoryIds = product.Categories.Select(c => c.CategoryId).ToList();
            }

            // Lấy products liên quan theo cùng hãng (cùng category trong brandCategoryIds), exclude current
            var related = db.Products
                .Include(p => p.ProductImages)
                .Include(p => p.Categories)
                .Where(p => p.IsActive == true
                            && p.ProductId != product.ProductId
                            && p.Categories.Any(c => brandCategoryIds.Contains(c.CategoryId)))
                .OrderByDescending(p => p.ProductId)
                .Take(8)
                .ToList();

            ViewBag.RelatedProducts = related;

            return View(product);
        }
    }
}