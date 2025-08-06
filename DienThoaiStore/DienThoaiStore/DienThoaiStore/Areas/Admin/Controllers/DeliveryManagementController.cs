using Microsoft.AspNetCore.Mvc;

namespace DienThoaiStore.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class DeliveryManagementController : Controller
    {
        // Hiển thị danh sách giao hàng
        public IActionResult Index()
        {
            return View();
        }

        // Hiển thị form tạo mới
        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        // Hiển thị form chỉnh sửa
        [HttpGet]
        public IActionResult Edit(int id)
        {
            ViewBag.Id = id;
            return View();
        }
    }
}
