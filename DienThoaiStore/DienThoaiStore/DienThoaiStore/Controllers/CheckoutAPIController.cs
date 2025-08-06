using DienThoaiStore.Data;
using DienThoaiStore.DTOs;
using DienThoaiStore.Helpers;
using DienThoaiStore.Models;
using DienThoaiStore.Models.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging; // THÊM USING NÀY
using System;
using System.Linq;
using System.Net;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;

namespace DienThoaiStore.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class CheckoutAPIController : ControllerBase
    {
        private readonly ApplicationDbContext _context;
        private readonly IConfiguration _configuration;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly ILogger<CheckoutAPIController> _logger; // THÊM DÒNG NÀY

        // SỬA CONSTRUCTOR ĐỂ NHẬN ILogger
        public CheckoutAPIController(ApplicationDbContext context, IConfiguration configuration, IHttpContextAccessor httpContextAccessor, ILogger<CheckoutAPIController> logger)
        {
            _context = context;
            _configuration = configuration;
            _httpContextAccessor = httpContextAccessor;
            _logger = logger; // GÁN GIÁ TRỊ
        }

        // PHƯƠNG THỨC PlaceOrder GIỮ NGUYÊN
        [HttpPost("PlaceOrder")]
        public async Task<IActionResult> PlaceOrder([FromBody] CheckoutRequestDto model)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var userId = GetCurrentUserId();
            if (userId == null) return Unauthorized();

            var cartItems = await _context.CartItems
                .Where(ci => ci.UserID == userId)
                .Include(ci => ci.ProductVariant)
                    .ThenInclude(pv => pv.Product)
                .ToListAsync();

            if (!cartItems.Any())
                return BadRequest(new { message = "Giỏ hàng của bạn đang trống." });

            using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                decimal subtotal = cartItems.Sum(item => item.Quantity * item.ProductVariant.Price);
                var delivery = await _context.Deliveries.FindAsync(model.DeliveryId);
                decimal shippingFee = delivery?.DeliveryCost ?? 0;

                decimal discountAmount = 0;
                if (model.VoucherId.HasValue && model.VoucherId.Value > 0)
                {
                    var voucher = await _context.Vouchers
                        .Include(v => v.Promotion)
                        .FirstOrDefaultAsync(v => v.VoucherID == model.VoucherId.Value);

                    if (voucher?.Promotion is Promotion promo)
                    {
                        var now = DateTime.Now;
                        bool validDate = (!promo.StartDate.HasValue || now >= promo.StartDate.Value)
                                         && (!promo.EndDate.HasValue || now <= promo.EndDate.Value);
                        bool validAmount = !promo.MinOrderAmount.HasValue || subtotal >= promo.MinOrderAmount.Value;

                        if (promo.StatusPromotion && validDate && validAmount)
                        {
                            discountAmount = promo.DiscountType == DiscountType.FixedAmount
                                ? promo.DiscountValue
                                : subtotal * promo.DiscountValue / 100m;
                        }
                    }
                }

                var totalAmount = subtotal + shippingFee - discountAmount;

                var order = new Order
                {
                    UserID = userId.Value,
                    OrderDate = DateTime.Now,
                    TotalAmount = totalAmount,
                    StatusOrder = "Chờ thanh toán",
                    ShippingAddress = model.Address,
                    ShippingName = model.FullName,
                    ShippingPhone = model.PhoneNumber,
                    DeliveryID = model.DeliveryId,
                    PaymentID = model.PaymentId,
                    VoucherID = model.VoucherId
                };

                _context.Orders.Add(order);
                await _context.SaveChangesAsync();

                foreach (var item in cartItems)
                {
                    var variant = item.ProductVariant;
                    if (variant.Stock < item.Quantity)
                    {
                        await transaction.RollbackAsync();
                        return BadRequest(new { message = $"Sản phẩm {variant.Product.ProductName} không đủ hàng." });
                    }
                    variant.Stock -= item.Quantity;
                    var detail = new OrderDetail
                    {
                        OrderID = order.OrderID,
                        VariantID = item.VariantID,
                        Quantity = item.Quantity,
                        UnitPrice = variant.Price
                    };
                    _context.OrderDetails.Add(detail);
                }

                _context.CartItems.RemoveRange(cartItems);
                await _context.SaveChangesAsync();
                await transaction.CommitAsync();

                if (order.PaymentID == 4)
                {
                    var vnpayUrl = GenerateVNPayUrl(order);
                    return Ok(new { orderId = order.OrderID, paymentUrl = vnpayUrl });
                }

                return Ok(new { orderId = order.OrderID });
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                _logger.LogError(ex, "Lỗi nghiêm trọng khi đặt hàng."); // Log lỗi ra đây
                return StatusCode(500, new { message = ex.Message, detail = ex.ToString() });
            }
        }

        // THAY THẾ HOÀN TOÀN PHƯƠNG THỨC GenerateVNPayUrl BẰNG PHIÊN BẢN NÀY
        private string GenerateVNPayUrl(Order order)
        {
            try
            {
                var tmnCode = _configuration["VNPay:TmnCode"];
                var hashSecret = _configuration["VNPay:HashSecret"];
                var baseUrl = _configuration["VNPay:BaseUrl"];
                var returnUrl = _configuration["VNPay:ReturnUrl"];

                if (string.IsNullOrEmpty(tmnCode) || string.IsNullOrEmpty(hashSecret) ||
                    string.IsNullOrEmpty(baseUrl) || string.IsNullOrEmpty(returnUrl))
                {
                    _logger.LogError("VNPay config không đầy đủ: TmnCode={TmnCode}, BaseUrl={BaseUrl}, ReturnUrl={ReturnUrl}",
                        tmnCode, baseUrl, returnUrl);
                    throw new InvalidOperationException("VNPay configuration is incomplete");
                }

                var vnpay = new VNPayLibrary();
                var now = DateTime.Now;

                vnpay.AddRequestData("vnp_Version", "2.1.0");
                vnpay.AddRequestData("vnp_Command", "pay");
                vnpay.AddRequestData("vnp_TmnCode", tmnCode);
                vnpay.AddRequestData("vnp_Amount", ((long)(order.TotalAmount * 100)).ToString());
                vnpay.AddRequestData("vnp_CreateDate", now.ToString("yyyyMMddHHmmss"));
                vnpay.AddRequestData("vnp_CurrCode", "VND");

                string clientIpAddress = "127.0.0.1";
                var remoteIpAddress = _httpContextAccessor.HttpContext?.Connection?.RemoteIpAddress;
                if (remoteIpAddress != null)
                {
                    if (System.Net.IPAddress.IsLoopback(remoteIpAddress))
                    {
                        clientIpAddress = "127.0.0.1";
                    }
                    else
                    {
                        clientIpAddress = remoteIpAddress.MapToIPv4().ToString();
                    }
                }
                vnpay.AddRequestData("vnp_IpAddr", clientIpAddress);

                vnpay.AddRequestData("vnp_Locale", "vn");
                vnpay.AddRequestData("vnp_OrderInfo", $"Thanh toan don hang {order.OrderID}");
                vnpay.AddRequestData("vnp_OrderType", "other");
                vnpay.AddRequestData("vnp_ReturnUrl", returnUrl);
                vnpay.AddRequestData("vnp_TxnRef", order.OrderID.ToString());
                vnpay.AddRequestData("vnp_ExpireDate", now.AddMinutes(15).ToString("yyyyMMddHHmmss"));

                // Đoạn này dùng để ghi log dữ liệu sẽ được ký
                var signDataBuilder = new StringBuilder();
                foreach (var kvp in vnpay.GetRequestDataForSigning())
                {
                    signDataBuilder.Append(kvp.Key + "=" + kvp.Value + "&");
                }
                if (signDataBuilder.Length > 0)
                {
                    signDataBuilder.Remove(signDataBuilder.Length - 1, 1);
                }

                _logger.LogInformation("===== VNPAY DEBUG DATA =====");
                _logger.LogInformation("OrderID: {OrderId}, Amount: {Amount}", order.OrderID, order.TotalAmount);
                _logger.LogInformation("SignData: {SignData}", signDataBuilder.ToString());

                string paymentUrl = vnpay.CreateRequestUrl(baseUrl, hashSecret);

                _logger.LogInformation("Generated VNPAY URL: {Url}", paymentUrl);
                _logger.LogInformation("=============================");

                return paymentUrl;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Lỗi khi tạo VNPay URL cho đơn hàng {OrderId}", order.OrderID);
                throw;
            }
        }

        // SỬA LẠI CÁC PHƯƠNG THỨC RETURN VÀ IPN ĐỂ DÙNG LOGGER
        [HttpGet("payment-return")]
        [AllowAnonymous]
        public async Task<IActionResult> VNPayReturn()
        {
            _logger.LogInformation("Bắt đầu xử lý VNPay Return, Query: {Query}", HttpContext.Request.QueryString.ToString());

            var vnpayLibrary = new VNPayLibrary();
            var query = HttpContext.Request.Query;

            foreach (var (key, value) in query)
            {
                if (!string.IsNullOrEmpty(value))
                {
                    vnpayLibrary.AddResponseData(key, value);
                }
            }

            var vnp_SecureHash = vnpayLibrary.GetResponseData("vnp_SecureHash");
            var hashSecret = _configuration["VNPay:HashSecret"];
            bool isValidSignature = vnpayLibrary.ValidateSignature(vnp_SecureHash, hashSecret);

            string frontendSuccessUrl = _configuration["FrontendUrls:PaymentSuccess"] ?? "http://localhost:5000/payment-success";
            string frontendFailUrl = _configuration["FrontendUrls:PaymentFail"] ?? "http://localhost:5000/payment-fail";

            var vnp_ResponseCode = vnpayLibrary.GetResponseData("vnp_ResponseCode");
            var vnp_TxnRef = vnpayLibrary.GetResponseData("vnp_TxnRef");
            var vnp_Amount = vnpayLibrary.GetResponseData("vnp_Amount");
            var vnp_TransactionNo = vnpayLibrary.GetResponseData("vnp_TransactionNo");

            _logger.LogInformation("VNPay Return - Mã phản hồi: {ResponseCode}, Mã đơn hàng: {TxnRef}, Số tiền: {Amount}, Mã GD: {TransactionNo}",
                vnp_ResponseCode, vnp_TxnRef, vnp_Amount, vnp_TransactionNo);

            if (!isValidSignature)
            {
                _logger.LogWarning("VNPay Return - Chữ ký không hợp lệ!");
                return Redirect($"{frontendFailUrl}?errorCode=97&message=Invalid signature");
            }

            // Kiểm tra và cập nhật trạng thái đơn hàng
            if (int.TryParse(vnp_TxnRef, out int orderId))
            {
                var order = await _context.Orders.FindAsync(orderId);
                if (order != null)
                {
                    if (vnp_ResponseCode == "00")
                    {
                        // Chỉ cập nhật nếu đơn hàng chưa được thanh toán
                        if (order.StatusOrder != "Đã thanh toán")
                        {
                            order.StatusOrder = "Đã thanh toán";
                            await _context.SaveChangesAsync();
                            _logger.LogInformation("VNPay Return - Đã cập nhật trạng thái đơn hàng {OrderId} thành công.", orderId);
                        }
                        return Redirect($"{frontendSuccessUrl}?orderId={vnp_TxnRef}");
                    }
                    else
                    {
                        order.StatusOrder = "Thanh toán thất bại";
                        await _context.SaveChangesAsync();
                        _logger.LogWarning("VNPay Return - Thanh toán thất bại cho đơn hàng {OrderId}, mã lỗi: {ErrorCode}", orderId, vnp_ResponseCode);
                    }
                }
            }

            return Redirect($"{frontendFailUrl}?errorCode={vnp_ResponseCode}&orderId={vnp_TxnRef}");
        }

        [HttpGet("ipn")]
        [AllowAnonymous]
        public async Task<IActionResult> VNPayIpn()
        {
            _logger.LogInformation("Bắt đầu xử lý VNPay IPN, Query: {Query}", HttpContext.Request.QueryString.ToString());

            try
            {
                var vnpayLibrary = new VNPayLibrary();
                var query = HttpContext.Request.Query;

                foreach (var (key, value) in query)
                {
                    if (!string.IsNullOrEmpty(value))
                    {
                        vnpayLibrary.AddResponseData(key, value);
                    }
                }

                var vnp_SecureHash = vnpayLibrary.GetResponseData("vnp_SecureHash");
                var vnp_HashSecret = _configuration["VNPay:HashSecret"];

                if (string.IsNullOrEmpty(vnp_SecureHash))
                {
                    _logger.LogError("VNPay IPN - Không tìm thấy vnp_SecureHash");
                    return Ok(new { RspCode = "97", Message = "Missing SecureHash" });
                }

                bool isValidSignature = vnpayLibrary.ValidateSignature(vnp_SecureHash, vnp_HashSecret);

                if (!isValidSignature)
                {
                    _logger.LogWarning("VNPay IPN - Chữ ký không hợp lệ!");
                    return Ok(new { RspCode = "97", Message = "Invalid Checksum" });
                }

                var vnp_TxnRef = vnpayLibrary.GetResponseData("vnp_TxnRef");
                var vnp_Amount = vnpayLibrary.GetResponseData("vnp_Amount");
                var vnp_TransactionNo = vnpayLibrary.GetResponseData("vnp_TransactionNo");

                if (!int.TryParse(vnp_TxnRef, out int orderId))
                {
                    _logger.LogError("VNPay IPN - Không thể parse mã đơn hàng: {TxnRef}", vnp_TxnRef);
                    return Ok(new { RspCode = "01", Message = "Order not found" });
                }

                var order = await _context.Orders.FindAsync(orderId);
                if (order == null)
                {
                    _logger.LogError("VNPay IPN - Không tìm thấy đơn hàng với ID: {OrderId}", orderId);
                    return Ok(new { RspCode = "01", Message = "Order not found" });
                }

                // Kiểm tra số tiền có khớp không
                var expectedAmount = ((long)(order.TotalAmount * 100)).ToString();
                if (vnp_Amount != expectedAmount)
                {
                    _logger.LogError("VNPay IPN - Số tiền không khớp. Expected: {Expected}, Received: {Received}", expectedAmount, vnp_Amount);
                    return Ok(new { RspCode = "04", Message = "Invalid Amount" });
                }

                if (order.StatusOrder == "Đã thanh toán")
                {
                    _logger.LogInformation("VNPay IPN - Đơn hàng {OrderId} đã được xác nhận trước đó.", orderId);
                    return Ok(new { RspCode = "02", Message = "Order already confirmed" });
                }

                var vnp_ResponseCode = vnpayLibrary.GetResponseData("vnp_ResponseCode");
                var vnp_TransactionStatus = vnpayLibrary.GetResponseData("vnp_TransactionStatus");

                _logger.LogInformation("VNPay IPN - Mã phản hồi: {ResponseCode}, Trạng thái giao dịch: {TransactionStatus}, Mã GD: {TransactionNo}",
                    vnp_ResponseCode, vnp_TransactionStatus, vnp_TransactionNo);

                if (vnp_ResponseCode == "00" && vnp_TransactionStatus == "00")
                {
                    order.StatusOrder = "Đã thanh toán";
                    await _context.SaveChangesAsync();
                    _logger.LogInformation("VNPay IPN - Đã cập nhật thành công trạng thái đơn hàng {OrderId}.", orderId);
                    return Ok(new { RspCode = "00", Message = "Confirm Success" });
                }
                else
                {
                    order.StatusOrder = "Thanh toán thất bại";
                    await _context.SaveChangesAsync();
                    _logger.LogWarning("VNPay IPN - Giao dịch thất bại cho đơn hàng {OrderId}. ResponseCode: {ResponseCode}, TransactionStatus: {TransactionStatus}",
                        orderId, vnp_ResponseCode, vnp_TransactionStatus);
                    return Ok(new { RspCode = "99", Message = "Transaction failed" });
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "VNPay IPN - Lỗi nghiêm trọng khi xử lý IPN");
                return Ok(new { RspCode = "99", Message = "System Error" });
            }
        }

        private int? GetCurrentUserId()
        {
            var userIdString = User.FindFirstValue(ClaimTypes.NameIdentifier);
            return int.TryParse(userIdString, out int userId) ? userId : (int?)null;
        }
    }
}