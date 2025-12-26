using LTW_NHOM8.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace LTW_NHOM8.Controllers
{
    public class AdminController : Controller
    {

        private DB_LTWEntities db = new DB_LTWEntities();

        // GET: Admin
        public ActionResult Index()
        {
            return View();
        }

        public ActionResult Revenue()
        {
            var u = Session["USER"] as LTW_NHOM8.Models.User;
            if (u == null || (u.Role ?? "").ToUpper() != "ADMIN")
                return RedirectToAction("Login", "User");

            // ====== 1) Mốc thời gian ======
            var today = DateTime.Today;
            var endToday = today.AddDays(1);

            var from30 = today.AddDays(-29);
            var to30 = endToday;

            var firstMonth = new DateTime(today.Year, today.Month, 1);
            var nextMonth = firstMonth.AddMonths(1);

            var yearStart = new DateTime(today.Year, 1, 1);
            var yearEnd = yearStart.AddYears(1);

            // ====== 2) Query đơn đã thanh toán (30 ngày) ======
            var paidOrders30 = db.Orders.Where(o =>
                o.CreatedAt >= from30 && o.CreatedAt < to30 &&
                o.Status != null && o.Status.ToUpper() == "PAID"
            );

            // ====== 3) KPI ======
            decimal revenueToday = db.Orders
                .Where(o =>
                    o.CreatedAt >= today && o.CreatedAt < endToday &&
                    o.Status != null && o.Status.ToUpper() == "PAID"
                )
                .Sum(o => (decimal?)o.TotalAmount) ?? 0m;

            decimal revenueThisMonth = db.Orders
                .Where(o =>
                    o.CreatedAt >= firstMonth && o.CreatedAt < nextMonth &&
                    o.Status != null && o.Status.ToUpper() == "PAID"
                )
                .Sum(o => (decimal?)o.TotalAmount) ?? 0m;

            int ordersToday = db.Orders.Count(o =>
                o.CreatedAt >= today && o.CreatedAt < endToday &&
                o.Status != null && o.Status.ToUpper() == "PAID"
            );

            int orders30 = paidOrders30.Count();

            ViewBag.RevenueToday = revenueToday;
            ViewBag.RevenueThisMonth = revenueThisMonth;
            ViewBag.OrdersToday = ordersToday;
            ViewBag.Orders30 = orders30;

            // ====== 4) TOP sản phẩm bán chạy 30 ngày (theo SỐ LƯỢNG) ======
            var topProducts = (
                from oi in db.OrderItems
                join o in paidOrders30 on oi.OrderId equals o.OrderId
                join p in db.Products on oi.ProductId equals p.ProductId
                group oi by new { p.ProductId, p.ProductName } into g
                select new
                {
                    g.Key.ProductName,
                    Qty = g.Sum(x => (int?)x.Quantity) ?? 0,
                    Revenue = g.Sum(x => (decimal?)x.Quantity * x.UnitPrice) ?? 0m
                }
            )
            .OrderByDescending(x => x.Qty)
            .Take(8)
            .ToList();

            ViewBag.TopProducts = topProducts.Select(x => Tuple.Create(x.ProductName, x.Qty, x.Revenue)).ToList();
            ViewBag.TopLabels = topProducts.Select(x => x.ProductName).ToArray();
            ViewBag.TopQty = topProducts.Select(x => x.Qty).ToArray();
            ViewBag.TopRevenue = topProducts.Select(x => x.Revenue).ToArray();

            // ====== 5) Doanh thu theo từng tháng trong năm ======
            var monthData = db.Orders
                .Where(o =>
                    o.CreatedAt >= yearStart && o.CreatedAt < yearEnd &&
                    o.Status != null && o.Status.ToUpper() == "PAID"
                )
                .GroupBy(o => o.CreatedAt.Month)
                .Select(g => new
                {
                    Month = g.Key,
                    Revenue = g.Sum(x => (decimal?)x.TotalAmount) ?? 0m
                })
                .ToList();

            var monthRevenueArr = new decimal[12];
            foreach (var m in monthData)
                monthRevenueArr[m.Month - 1] = m.Revenue;

            ViewBag.MonthLabels = Enumerable.Range(1, 12).Select(i => "T" + i).ToArray();
            ViewBag.MonthRevenue = monthRevenueArr;

            return View();
        }

        public ActionResult Users(string q = "")
        {
            var admin = Session["USER"] as User;
            if (admin == null || admin.Role != "ADMIN")
                return RedirectToAction("Login", "User");

            var users = db.Users.AsQueryable();

            if (!string.IsNullOrWhiteSpace(q))
            {
                q = q.Trim();
                users = users.Where(u =>
                    u.Email.Contains(q) ||
                    u.FullName.Contains(q) ||
                    u.Phone.Contains(q)
                );
            }

            return View(users
                .OrderByDescending(u => u.UserId)
                .ToList());
        }

        [HttpPost]
        public ActionResult ToggleActive(int id)
        {
            var admin = Session["USER"] as User;
            if (admin == null || admin.Role != "ADMIN")
                return RedirectToAction("Login", "User");

            var user = db.Users.Find(id);
            if (user == null)
                return HttpNotFound();

            // Không cho admin tự khóa mình
            if (user.UserId == admin.UserId)
                return RedirectToAction("Users");

            user.IsActive = !user.IsActive;
            db.SaveChanges();

            return RedirectToAction("Users");
        }

    }
}