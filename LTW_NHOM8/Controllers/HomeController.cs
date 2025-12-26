using LTW_NHOM8.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace LTW_NHOM8.Controllers
{
    public class HomeController : Controller
    {
        private DB_LTWEntities db = new DB_LTWEntities();
        public ActionResult Index()
        {
            // ===== Categories =====
            var categoriesRaw = db.Categories
                .Select(c => new
                {
                    c.CategoryId,
                    c.CategoryName,
                    ProductCount = c.Products.Count(p => p.IsActive == true)
                })
                .OrderBy(x => x.CategoryName)
                .ToList();

            // đổi sang Tuple để view không bị lỗi dynamic binder
            ViewBag.Categories = categoriesRaw
                .Select(x => Tuple.Create(x.CategoryId, x.CategoryName, x.ProductCount))
                .ToList();

            // ===== Featured Products: 8 sản phẩm mới nhất =====
            var featured = db.Products
                .Where(p => p.IsActive == true)
                .OrderByDescending(p => p.ProductId)
                .Take(8)
                .ToList();

            return View(featured);
        }

        public ActionResult About()
        {
            ViewBag.Message = "Your application description page.";

            return View();
        }

        public ActionResult Contact()
        {
            ViewBag.Message = "Your contact page.";

            return View();
        }
    }
}