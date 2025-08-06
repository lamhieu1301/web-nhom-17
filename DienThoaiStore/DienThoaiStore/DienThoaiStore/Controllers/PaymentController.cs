// Mở file: DienThoaiStore/Controllers/PaymentController.cs

using DienThoaiStore.Data;
using Microsoft.AspNetCore.Mvc;
using System.Security.Cryptography;
using System.Text;

namespace DienThoaiStore.Controllers
{
    public class PaymentController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly IConfiguration _config;

        public PaymentController(ApplicationDbContext context, IConfiguration config)
        {
            _context = context;
            _config = config;
        }

        // =============================================================
        // CÁC PHƯƠNG THỨC HIỆN TẠI CỦA BẠN (GIỮ NGUYÊN)
        // =============================================================
        [HttpPost]
        public IActionResult CreatePaymentUrl(int orderId)
        {
            // ... Giữ nguyên code hiện tại của bạn ...
            var order = _context.Orders.FirstOrDefault(o => o.OrderID == orderId);
            if (order == null) return NotFound();

            var vnp_Url = "https://sandbox.vnpayment.vn/paymentv2/vpcpay.html";
            var vnp_ReturnUrl = "https://localhost:7072/payment/PaymentCallback";
            var vnp_TmnCode = _config["VNPay:TmnCode"];
            var vnp_HashSecret = _config["VNPay:HashSecret"];

            var vnp_Params = new SortedDictionary<string, string>
            {
                { "vnp_Version", "2.1.0" },
                { "vnp_Command", "pay" },
                { "vnp_TmnCode", vnp_TmnCode },
                { "vnp_Amount", ((int)(order.TotalAmount * 100)).ToString() },
                { "vnp_CurrCode", "VND" },
                { "vnp_TxnRef", order.OrderID.ToString() },
                { "vnp_OrderInfo", $"Thanh toan don hang #{order.OrderID}" },
                { "vnp_OrderType", "other" },
                { "vnp_Locale", "vn" },
                { "vnp_ReturnUrl", vnp_ReturnUrl },
                { "vnp_IpAddr", HttpContext.Connection.RemoteIpAddress?.ToString() },
                { "vnp_CreateDate", DateTime.Now.ToString("yyyyMMddHHmmss") }
            };

            var hashData = string.Join("&", vnp_Params.Select(p => $"{p.Key}={p.Value}"));
            string secureHash = HmacSHA512(hashData, vnp_HashSecret);
            vnp_Params.Add("vnp_SecureHash", secureHash);

            string paymentUrl = vnp_Url + "?" + string.Join("&", vnp_Params.Select(p => $"{p.Key}={Uri.EscapeDataString(p.Value)}"));

            return Redirect(paymentUrl);
        }

        public IActionResult PaymentCallback()
        {
            // ... Giữ nguyên code hiện tại của bạn ...
            return View();
        }

        // =============================================================
        // PHẦN THÊM MỚI
        // Thêm 2 Action dưới đây vào cuối Controller
        // =============================================================

        /// <summary>
        /// Action này chịu trách nhiệm hiển thị trang khi thanh toán thành công.
        /// </summary>
        [HttpGet]
        public IActionResult PaymentSuccess()
        {
            // JavaScript trên View sẽ tự lấy orderId từ query string của URL,
            // vì vậy chúng ta không cần truyền model vào đây.
            return View();
        }

        /// <summary>
        /// Action này chịu trách nhiệm hiển thị trang khi thanh toán thất bại.
        /// </summary>
        [HttpGet]
        public IActionResult PaymentFail()
        {
            // Bạn có thể lấy errorCode từ URL và hiển thị thông báo lỗi tương ứng nếu muốn.
            // Ví dụ: ViewBag.ErrorCode = Request.Query["errorCode"];
            return View();
        }


        // =============================================================
        // HÀM HELPER HIỆN TẠI CỦA BẠN (GIỮ NGUYÊN)
        // =============================================================
        private string HmacSHA512(string inputData, string key)
        {
            var keyBytes = Encoding.UTF8.GetBytes(key);
            var inputBytes = Encoding.UTF8.GetBytes(inputData);
            using var hmac = new HMACSHA512(keyBytes);
            var hashBytes = hmac.ComputeHash(inputBytes);
            return BitConverter.ToString(hashBytes).Replace("-", "").ToLower();
        }
    }
}