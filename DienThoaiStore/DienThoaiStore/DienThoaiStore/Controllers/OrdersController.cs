using DienThoaiStore.Data;
using DienThoaiStore.DTOs;
using DienThoaiStore.Helpers;
using DienThoaiStore.Models;
using DienThoaiStore.Models.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text.Json;

namespace DienThoaiStore.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class OrdersController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public OrdersController(ApplicationDbContext context)
        {
            _context = context;
        }




        // GET: api/orders/my-orders
        [HttpGet("my-orders")]
        public async Task<ActionResult<IEnumerable<OrderSummaryDto>>> GetMyOrders()
        {
            var userId = GetCurrentUserId();
            if (userId == null) return Unauthorized();

            var orders = await _context.Orders
                .Where(o => o.UserID == userId)
                .OrderByDescending(o => o.OrderDate)
                .Select(o => new OrderSummaryDto
                {
                    OrderID = o.OrderID,
                    OrderDate = o.OrderDate,
                    CustomerName = o.ShippingName,
                    TotalAmount = o.TotalAmount,
                    StatusOrder = o.StatusOrder
                })
                .ToListAsync();

            return Ok(orders);
        }

        [HttpGet]

        public async Task<ActionResult<IEnumerable<OrderSummaryDto>>> GetAllOrders([FromQuery] OrderParams orderParams)
        {
            var query = _context.Orders.AsQueryable();

            if (!string.IsNullOrEmpty(orderParams.Status))
            {
                query = query.Where(o => o.StatusOrder == orderParams.Status);
            }

            query = query.OrderByDescending(o => o.OrderDate);

            var dtoQuery = query.Select(o => new OrderSummaryDto
            {
                OrderID = o.OrderID,
                OrderDate = o.OrderDate,
                CustomerName = o.ShippingName,
                TotalAmount = o.TotalAmount,
                StatusOrder = o.StatusOrder
            });

            var pagedOrders = await PagedList<OrderSummaryDto>.CreateAsync(dtoQuery, orderParams.PageNumber, orderParams.PageSize);

            var paginationData = new
            {
                pagedOrders.TotalCount,
                pagedOrders.PageSize,
                pagedOrders.CurrentPage,
                pagedOrders.TotalPages,
                pagedOrders.HasNext,
                pagedOrders.HasPrevious
            };

            Response.Headers.Append("X-Pagination", JsonSerializer.Serialize(paginationData));
            return Ok(pagedOrders);
        }

        [HttpGet("{id}")]

        public async Task<ActionResult<OrderDetailAdminDto>> GetOrderDetailForAdmin(int id)
        {
            var order = await _context.Orders
                .Include(o => o.User)
                .Include(o => o.Delivery)
                .Include(o => o.Payment)
                .Include(o => o.Promotion)
                .Include(o => o.OrderDetails)
                    .ThenInclude(od => od.ProductVariant)
                        .ThenInclude(pv => pv.Product)
                .Where(o => o.OrderID == id)
                .Select(o => new OrderDetailAdminDto
                {
                    OrderID = o.OrderID,
                    OrderDate = o.OrderDate,
                    StatusOrder = o.StatusOrder,
                    TotalAmount = o.TotalAmount,
                    UserID = o.UserID,
                    UserName = o.User != null ? o.User.UserName : "Khách vãng lai",
                    ShippingName = o.ShippingName,
                    ShippingPhone = o.ShippingPhone,
                    ShippingAddress = o.ShippingAddress,
                    DeliveryMethod = o.Delivery.DeliveryName,
                    PaymentMethod = o.Payment.PaymentName,
                    VoucherID = o.VoucherID,
                    DiscountAmount = o.DiscountAmount ?? 0,
                    PromotionName = o.Promotion != null ? o.Promotion.PromotionName : "Không có",
                    OrderItems = o.OrderDetails.Select(od => new OrderDetailDtoForOrder
                    {
                        ProductID = od.ProductVariant.ProductID,
                        ProductName = od.ProductVariant.Product.ProductName,
                        ImageProduct = od.ProductVariant.Product.ImageProduct,
                        VariantInfo = $"{od.ProductVariant.Color}, {od.ProductVariant.Storage}",
                        Quantity = od.Quantity,
                        UnitPrice = od.UnitPrice
                    }).ToList()
                })
                .FirstOrDefaultAsync();

            if (order == null)
            {
                Console.WriteLine($"Order {id} not found or has invalid PromotionID.");
                return NotFound("Không tìm thấy đơn hàng hoặc dữ liệu khuyến mãi không hợp lệ.");
            }

            return Ok(order);
        }


        [HttpPut("{id}/status")]

        public async Task<IActionResult> UpdateOrderStatus(int id, [FromBody] string status)
        {
            var validStatuses = new List<string> { "Đang xử lý", "Đang giao", "Đã giao", "Đã hủy" };
            if (!validStatuses.Contains(status))
                return BadRequest("Trạng thái không hợp lệ.");

            var order = await _context.Orders.FindAsync(id);
            if (order == null) return NotFound();

            order.StatusOrder = status;
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private int? GetCurrentUserId()
        {
            var userIdString = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? User.FindFirstValue(JwtRegisteredClaimNames.Sub);
            if (int.TryParse(userIdString, out int userId))
                return userId;
            return null;
        }

        [HttpGet("user-detail/{id}")]

        public async Task<ActionResult<OrderDetailAdminDto>> GetOrderDetailForUser(int id)
        {
            var userId = GetCurrentUserId();
            if (userId == null) return Unauthorized();

            var order = await _context.Orders
                .Include(o => o.Delivery)
                .Include(o => o.Payment)
                .Include(o => o.OrderDetails)
                    .ThenInclude(od => od.ProductVariant)
                        .ThenInclude(pv => pv.Product)
                .Where(o => o.OrderID == id && o.UserID == userId)
               .Select(o => new OrderDetailAdminDto
               {
                   OrderID = o.OrderID,
                   OrderDate = o.OrderDate,
                   StatusOrder = o.StatusOrder,
                   TotalAmount = o.TotalAmount,
                   DiscountAmount = o.DiscountAmount ?? 0,
                   VoucherID = o.VoucherID,
                   UserID = o.UserID,
                   UserName = o.User != null ? o.User.UserName : "Khách vãng lai",
                   ShippingName = o.ShippingName,
                   ShippingPhone = o.ShippingPhone,
                   ShippingAddress = o.ShippingAddress,
                   DeliveryMethod = o.Delivery.DeliveryName,
                   PaymentMethod = o.Payment.PaymentName,
                   PromotionName = o.Promotion != null ? o.Promotion.PromotionName : "Không có",
                   OrderItems = o.OrderDetails.Select(od => new OrderDetailDtoForOrder
                   {
                       ProductID = od.ProductVariant.ProductID,
                       ProductName = od.ProductVariant.Product.ProductName,
                       ImageProduct = od.ProductVariant.Product.ImageProduct,
                       VariantInfo = $"{od.ProductVariant.Color}, {od.ProductVariant.Storage}",
                       Quantity = od.Quantity,
                       UnitPrice = od.UnitPrice
                   }).ToList()
               })

                .FirstOrDefaultAsync();

            if (order == null) return NotFound();
            return Ok(order);
        }
        // Thống kê theo ngày (mỗi ngày có tổng đơn hàng và tổng tiền)
        [HttpGet("statistics/daily")]
        public async Task<ActionResult<List<OrderStatisticDto>>> GetDailyStatistics()
        {
            var data = await _context.Orders
                .GroupBy(o => o.OrderDate.Date)
                .Select(g => new OrderStatisticDto
                {
                    Date = g.Key,
                    TotalOrders = g.Count(),
                    TotalAmount = g.Sum(o => o.TotalAmount)
                })
                .OrderByDescending(x => x.Date)
                .ToListAsync();

            return data;
        }

        // Thống kê theo tháng (năm + tháng)
        [HttpGet("statistics/monthly")]
        public async Task<ActionResult<List<OrderStatisticDto>>> GetMonthlyStatistics()
        {
            var data = await _context.Orders
                .GroupBy(o => new { o.OrderDate.Year, o.OrderDate.Month })
                .Select(g => new OrderStatisticDto
                {
                    Date = new DateTime(g.Key.Year, g.Key.Month, 1),
                    TotalOrders = g.Count(),
                    TotalAmount = g.Sum(o => o.TotalAmount)
                })
                .OrderByDescending(x => x.Date)
                .ToListAsync();

            return data;
        }

        // Thống kê theo năm
        [HttpGet("statistics/yearly")]
        public async Task<ActionResult<List<OrderStatisticDto>>> GetYearlyStatistics()
        {
            var data = await _context.Orders
                .GroupBy(o => o.OrderDate.Year)
                .Select(g => new OrderStatisticDto
                {
                    Date = new DateTime(g.Key, 1, 1),
                    TotalOrders = g.Count(),
                    TotalAmount = g.Sum(o => o.TotalAmount)
                })
                .OrderByDescending(x => x.Date)
                .ToListAsync();

            return data;
        }
    }
}
