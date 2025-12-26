using System.Linq;
using System.Web.Http;
using System.Data.Entity;
using LTW_NHOM8.Models;

namespace LTW_NHOM8.Controllers.Api
{
    public class InvoiceApiController : ApiController
    {
        private DB_LTWEntities db = new DB_LTWEntities();

        // GET api/invoice/7
        [HttpGet]
        [Route("api/invoice/{id}")]
        public IHttpActionResult GetInvoice(int id)
        {
            db.Configuration.ProxyCreationEnabled = false;
            db.Configuration.LazyLoadingEnabled = false;

            var order = db.Orders
                .Include(o => o.OrderItems)
                .FirstOrDefault(o => o.OrderId == id);

            if (order == null) return NotFound();

            return Ok(order);
        }


    }
}
