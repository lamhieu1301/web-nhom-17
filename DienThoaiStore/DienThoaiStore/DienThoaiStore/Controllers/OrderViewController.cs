using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DienThoaiStore.Controllers
{
    [Authorize]
    public class OrderViewController : Controller
    {
        [HttpGet("/Order/History")]
        public IActionResult History() => View();

        [HttpGet("/Order/Detail")]
        public IActionResult Detail(int id)
        {
            ViewBag.OrderId = id;
            return View();
        }
    }
}
