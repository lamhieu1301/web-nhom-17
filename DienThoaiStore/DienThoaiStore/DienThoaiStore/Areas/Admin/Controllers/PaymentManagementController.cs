using Microsoft.AspNetCore.Mvc;

namespace DienThoaiStore.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class PaymentManagementController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        [HttpGet]
        public IActionResult Edit(int id)
        {
            ViewBag.Id = id;
            return View();
        }
    }
}
