using DienThoaiStore.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace DienThoaiStore.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin")]
    public class OrderManagementController : Controller
    {
        private readonly ApplicationDbContext _context;

        public OrderManagementController(ApplicationDbContext context)
        {
            _context = context;
        }

        public IActionResult Index(string searchString, string statusFilter)
        {
            // Truyền danh sách trạng thái cho dropdown
            ViewBag.StatusList = new SelectList(new[]
            {
                "Tất cả",
                "Đang xử lý",
                "Đang giao",
                "Đã giao",
                "Đã hủy"
            });

            // Truyền các giá trị filter hiện tại
            ViewBag.CurrentSearch = searchString;
            ViewBag.CurrentStatus = statusFilter;

            return View();
        }

        public async Task<IActionResult> Details(int id)
        {
            var order = await _context.Orders
                .Include(o => o.User)
                .FirstOrDefaultAsync(o => o.OrderID == id);

            if (order == null)
            {
                return NotFound();
            }

            ViewBag.OrderId = id;
            return View();
        }
    }
}