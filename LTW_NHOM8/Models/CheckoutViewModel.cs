using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace LTW_NHOM8.Models
{
    public class CheckoutViewModel
    {
        public int UserId { get; set; }
        public string CustomerName { get; set; }
        public string Phone { get; set; }
        public string Address { get; set; }
        public string Note { get; set; }
        public bool IsLoggedIn { get; set; }
        public List<CartItem> CartItems { get; set; }
    }
}