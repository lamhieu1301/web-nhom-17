using Microsoft.AspNetCore.Mvc;

namespace DienThoaiStore.Controllers
{
    public class CartController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
