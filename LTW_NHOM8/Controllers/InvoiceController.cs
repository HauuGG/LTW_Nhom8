using Newtonsoft.Json;
using System;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Threading.Tasks;
using System.Web.Mvc;
using LTW_NHOM8.Models;

public class InvoiceController : Controller
{
    public async Task<ActionResult> Print(int? orderId)
    {
        if (orderId == null) return HttpNotFound();

        var baseUrl = Request.Url.GetLeftPart(UriPartial.Authority).TrimEnd('/') + "/";

        using (var client = new HttpClient())
        {
            client.BaseAddress = new Uri(baseUrl);
            client.Timeout = TimeSpan.FromSeconds(20);
            client.DefaultRequestHeaders.Accept.Clear();
            client.DefaultRequestHeaders.Accept.Add(
                new MediaTypeWithQualityHeaderValue("application/json")
            );

            var res = await client.GetAsync($"api/invoice/{orderId.Value}");
            if (!res.IsSuccessStatusCode) return HttpNotFound();

            var json = await res.Content.ReadAsStringAsync();

            var order = JsonConvert.DeserializeObject<Order>(json);

            return View(order);
        }
    }
}
