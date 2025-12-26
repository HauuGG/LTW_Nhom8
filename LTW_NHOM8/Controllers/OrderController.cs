using LTW_NHOM8.Models;
using System;
using System.Linq;
using System.Net;
using System.Web.Mvc;

namespace LTW_NHOM8.Controllers
{
    public class OrderController : Controller
    {
        private DB_LTWEntities db = new DB_LTWEntities();

        // Kiểm tra user đã login
        private bool CheckLogin()
        {
            return Session["USER"] != null;
        }

        protected override void OnActionExecuting(ActionExecutingContext filterContext)
        {
            if (!CheckLogin())
            {
                filterContext.Result = RedirectToAction("Login", "User");
            }
            base.OnActionExecuting(filterContext);
        }

        // GET: Order
        public ActionResult Index(int page = 1)
        {
            var user = Session["USER"] as User;
            const int pageSize = 5;

            // Lấy danh sách order của user
            var orders = db.Orders
                .Where(o => o.UserId == user.UserId)
                .OrderByDescending(o => o.OrderId)
                .ToList();

            int totalItems = orders.Count();
            int totalPages = (int)Math.Ceiling((double)totalItems / pageSize);
            if (page < 1) page = 1;
            if (page > totalPages) page = totalPages;

            var data = orders
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToList();

            ViewBag.Page = page;
            ViewBag.TotalPages = totalPages;
            ViewBag.TotalItems = totalItems;
            ViewBag.UserName = user.FullName;

            return View(data);
        }

        // GET: Order/Detail/5
        public ActionResult Detail(int? id)
        {
            if (id == null)
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);

            var user = Session["USER"] as User;
            var order = db.Orders.Find(id);

            // Kiểm tra order tồn tại và thuộc về user hiện tại
            if (order == null || order.UserId != user.UserId)
                return HttpNotFound();

            return View(order);
        }

        // POST: Order/Cancel/5 (Hủy đơn hàng)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Cancel(int? id)
        {
            if (id == null)
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);

            var user = Session["USER"] as User;
            var order = db.Orders.Find(id);

            // Kiểm tra
            if (order == null || order.UserId != user.UserId)
                return HttpNotFound();

            // Chỉ hủy được nếu status là PENDING
            if (order.Status != "PENDING")
            {
                TempData["Error"] = "Chỉ có thể hủy đơn hàng ở trạng thái 'Chờ xác nhận'!";
                return RedirectToAction("Detail", new { id = id });
            }

            try
            {
                // Cập nhật status
                order.Status = "CANCELLED";

                // Hoàn lại tồn kho
                foreach (var item in order.OrderItems)
                {
                    var product = db.Products.Find(item.ProductId);
                    if (product != null)
                    {
                        product.Stock += item.Quantity;
                    }
                }

                db.SaveChanges();
                TempData["Success"] = "Đơn hàng đã được hủy thành công!";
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