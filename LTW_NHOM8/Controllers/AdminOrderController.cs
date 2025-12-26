using LTW_NHOM8.Models;
using System;
using System.Linq;
using System.Net;
using System.Web.Mvc;

namespace LTW_NHOM8.Controllers
{
    public class AdminOrderController : Controller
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

        // GET: AdminOrder
        public ActionResult Index(string status = "", int page = 1)
        {
            const int pageSize = 10;
            if (page < 1) page = 1;

            var query = db.Orders.AsQueryable();

            // Lọc theo status
            if (!string.IsNullOrEmpty(status))
            {
                query = query.Where(o => o.Status == status);
            }

            var orders = query.OrderByDescending(o => o.OrderId).ToList();

            int totalItems = orders.Count();
            int totalPages = (int)Math.Ceiling((double)totalItems / pageSize);

            var data = orders
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToList();

            ViewBag.Page = page;
            ViewBag.TotalPages = totalPages;
            ViewBag.TotalItems = totalItems;
            ViewBag.CurrentStatus = status;

            // Thống kê
            ViewBag.TotalOrders = db.Orders.Count();
            ViewBag.PendingOrders = db.Orders.Count(o => o.Status == "PENDING");
            ViewBag.PaidOrders = db.Orders.Count(o => o.Status == "PAID");
            ViewBag.ShippedOrders = db.Orders.Count(o => o.Status == "SHIPPED");
            ViewBag.DeliveredOrders = db.Orders.Count(o => o.Status == "DELIVERED");
            ViewBag.CancelledOrders = db.Orders.Count(o => o.Status == "CANCELLED");

            return View(data);
        }

        // GET: AdminOrder/Detail/5
        public ActionResult Detail(int? id)
        {
            if (id == null)
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);

            var order = db.Orders.Find(id);
            if (order == null)
                return HttpNotFound();

            return View(order);
        }

        // POST: AdminOrder/UpdateStatus/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult UpdateStatus(int? id, string newStatus)
        {
            if (id == null)
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);

            var order = db.Orders.Find(id);
            if (order == null)
                return HttpNotFound();

            // Danh sách status hợp lệ
            string[] validStatuses = { "PENDING", "PAID", "SHIPPED", "DELIVERED", "CANCELLED" };
            if (!validStatuses.Contains(newStatus))
            {
                TempData["Error"] = "Trạng thái không hợp lệ!";
                return RedirectToAction("Detail", new { id = id });
            }

            try
            {
                order.Status = newStatus;

                // Nếu hủy, hoàn lại tồn kho
                if (newStatus == "CANCELLED")
                {
                    foreach (var item in order.OrderItems)
                    {
                        var product = db.Products.Find(item.ProductId);
                        if (product != null)
                        {
                            product.Stock += item.Quantity;
                        }
                    }
                }

                db.SaveChanges();
                TempData["Success"] = "Cập nhật trạng thái đơn hàng thành công!";
            }
            catch (Exception ex)
            {
                TempData["Error"] = "Có lỗi xảy ra: " + ex.Message;
            }

            return RedirectToAction("Detail", new { id = id });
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