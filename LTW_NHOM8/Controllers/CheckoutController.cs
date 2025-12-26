using LTW_NHOM8.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.Mvc;

namespace LTW_NHOM8.Controllers
{
    public class CheckoutController : Controller
    {
        private DB_LTWEntities db = new DB_LTWEntities();

        // Helper: lấy cart từ session (ưu tiên cart theo user nếu có)
        private List<CartItem> GetCartFromSession()
        {
            // Nếu user đã login và CartController lưu theo key "Cart_{userId}"
            var user = Session["USER"] as User;
            if (user != null)
            {
                var key = "Cart_" + user.UserId;
                var perUser = Session[key] as List<CartItem>;
                if (perUser != null) return perUser;
            }

            // fallback: session chung "CART"
            var cart = Session["CART"] as List<CartItem>;
            return cart;
        }

        // GET: Checkout
        public ActionResult Index()
        {
            var cart = GetCartFromSession();
            if (cart == null || cart.Count == 0)
            {
                // Redirect về trang Shop (action Shop trong ProductController)
                return RedirectToAction("Shop", "Product");
            }

            var user = Session["USER"] as User;
            var model = new CheckoutViewModel
            {
                CartItems = cart,
                CustomerName = user?.FullName ?? "",
                Phone = user?.Phone ?? "",
                UserId = user?.UserId ?? 0,
                IsLoggedIn = user != null
            };

            return View(model);
        }

        // POST: Checkout/Confirm
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Confirm(CheckoutViewModel model)
        {
            var user = Session["USER"] as User;
            if (user == null)
            {
                ModelState.AddModelError("", "Bạn cần đăng nhập trước khi đặt hàng!");
                return RedirectToAction("Login", "User");
            }

            var cart = GetCartFromSession();
            if (cart == null || cart.Count == 0)
            {
                ModelState.AddModelError("", "Giỏ hàng trống!");
                return RedirectToAction("Shop", "Product");
            }

            if (!ModelState.IsValid)
            {
                model.CartItems = cart;
                model.IsLoggedIn = true;
                return View("Index", model);
            }

            decimal totalAmount = cart.Sum(item => item.Quantity * item.Price);

            var order = new Order
            {
                UserId = user.UserId,
                CustomerName = model.CustomerName,
                Phone = model.Phone,
                Address = model.Address,
                Status = "PENDING",
                CreatedAt = DateTime.Now,
                TotalAmount = (long)totalAmount
            };

            db.Orders.Add(order);
            db.SaveChanges();

            foreach (var item in cart)
            {
                var orderItem = new OrderItem
                {
                    OrderId = order.OrderId,
                    ProductId = item.ProductId,
                    ProductName = item.ProductName,
                    Quantity = item.Quantity,
                    UnitPrice = (long)item.Price
                };

                db.OrderItems.Add(orderItem);

                var product = db.Products.Find(item.ProductId);
                if (product != null)
                {
                    product.Stock -= item.Quantity;
                    if (product.Stock < 0) product.Stock = 0;
                }
            }

            db.SaveChanges();

            // Xóa giỏ hàng (cả per-user key và fallback)
            if (user != null) Session.Remove("Cart_" + user.UserId);
            Session.Remove("CART");

            return RedirectToAction("Confirmation", new { orderId = order.OrderId });
        }

        // GET: Checkout/Confirmation/5
        public ActionResult Confirmation(int? orderId)
        {
            if (orderId == null)
                return RedirectToAction("Shop", "Product");

            var user = Session["USER"] as User;
            if (user == null)
                return RedirectToAction("Login", "User");

            var order = db.Orders.Find(orderId);
            if (order == null || order.UserId != user.UserId)
                return HttpNotFound();

            return View(order);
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