// File: Controllers/CheckoutController.cs (đã sửa)

using DienThoaiStore.Data;
using DienThoaiStore.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.Security.Claims;
using System.Threading.Tasks;

namespace DienThoaiStore.Controllers
{
    [Authorize]
    public class CheckoutController : Controller
    {
        private readonly ApplicationDbContext _context;

        public CheckoutController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var userId = GetCurrentUserId();
            if (userId == null)
            {
                return RedirectToAction("Login", "Account");
            }

            var cartItems = await _context.CartItems
                .Where(ci => ci.UserID == userId)
                .Include(ci => ci.ProductVariant).ThenInclude(pv => pv.Product)
                .ToListAsync();

            if (!cartItems.Any())
            {
                TempData["Message"] = "Giỏ hàng của bạn đang trống, không thể thanh toán.";
                return RedirectToAction("Index", "Home");
            }

            var user = await _context.Users.FindAsync(userId);

            var viewModel = new CheckoutViewModel
            {
                CartItems = cartItems,
                // SỬA LẠI CHO ĐÚNG TÊN THUỘC TÍNH TRONG MODEL 'User'
                FullName = user?.FullName,
                Address = user?.Address,
                PhoneNumber = user?.Phone // Thuộc tính trong model User là "Phone"
            };

            return View(viewModel);
        }



        private int? GetCurrentUserId()
        {
            var userIdString = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (int.TryParse(userIdString, out int userId)) return userId;
            return null;
        }
        public async Task<IActionResult> Success(int orderId)
        {
            var userId = GetCurrentUserId();

            var order = await _context.Orders
                .FirstOrDefaultAsync(o => o.OrderID == orderId && o.UserID == userId);
            if (order == null) return NotFound();

            // Kiểm tra nếu user vừa được tặng mã GIAMGIA2025
            var hasGift = await _context.UserVouchers
                .Include(uv => uv.Voucher)
                .AnyAsync(uv =>
                    uv.UserID == userId &&
                    uv.Voucher.Code == "GIAMGIA2025" &&
                    !uv.IsUsed);

            ViewBag.GiftedVoucherCode = hasGift ? "GIAMGIA2025" : null;

            return View();
        }

    }

    // ViewModel này vẫn giữ nguyên vì nó chỉ là lớp trung gian,
    // nhưng cần đảm bảo file View đang dùng đúng tên "PhoneNumber"
    public class CheckoutViewModel
    {
        public List<CartItem> CartItems { get; set; } = new List<CartItem>();

        [Required(ErrorMessage = "Vui lòng nhập họ và tên")]
        public string FullName { get; set; }

        [Required(ErrorMessage = "Vui lòng nhập địa chỉ giao hàng")]
        public string Address { get; set; }

        [Required(ErrorMessage = "Vui lòng nhập số điện thoại")]
        [Phone(ErrorMessage = "Số điện thoại không hợp lệ")]
        public string PhoneNumber { get; set; }

        public decimal TotalAmount => CartItems?.Sum(item => item.Quantity * item.ProductVariant.Price) ?? 0;
    }
}