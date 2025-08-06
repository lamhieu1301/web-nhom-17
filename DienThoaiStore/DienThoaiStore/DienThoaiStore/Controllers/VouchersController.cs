using DienThoaiStore.Data;
using DienThoaiStore.DTOs;
using DienThoaiStore.Models;
using DienThoaiStore.Models.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace DienThoaiStore.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class VouchersController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public VouchersController(ApplicationDbContext context)
        {
            _context = context;
        }

        // ======================= ADMIN =========================

        [HttpGet]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<IEnumerable<VoucherDto>>> GetVouchers()
        {
            return await _context.Vouchers.Include(v => v.Promotion)
                .Select(v => new VoucherDto
                {
                    VoucherID = v.VoucherID,
                    Code = v.Code,
                    PromotionID = v.PromotionID,
                    PromotionName = v.Promotion.PromotionName,
                    Quantity = v.Quantity,
                    IsActive = v.IsActive,
                    DiscountType = v.Promotion.DiscountType.ToString(),
                    DiscountValue = v.Promotion.DiscountValue,
                    MinOrderAmount = v.Promotion.MinOrderAmount,
                    StartDate = v.Promotion.StartDate,
                    EndDate = v.Promotion.EndDate
                }).ToListAsync();
        }

        [HttpGet("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<VoucherDto>> GetVoucher(int id)
        {
            var voucher = await _context.Vouchers.Include(v => v.Promotion).FirstOrDefaultAsync(v => v.VoucherID == id);
            if (voucher == null) return NotFound();

            return new VoucherDto
            {
                VoucherID = voucher.VoucherID,
                Code = voucher.Code,
                PromotionID = voucher.PromotionID,
                PromotionName = voucher.Promotion.PromotionName,
                Quantity = voucher.Quantity,
                IsActive = voucher.IsActive,
                DiscountType = voucher.Promotion.DiscountType.ToString(),
                DiscountValue = voucher.Promotion.DiscountValue,
                MinOrderAmount = voucher.Promotion.MinOrderAmount,
                StartDate = voucher.Promotion.StartDate,
                EndDate = voucher.Promotion.EndDate
            };
        }

        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<VoucherDto>> PostVoucher(VoucherCreateDto voucherDto)
        {
            if (await _context.Vouchers.AnyAsync(v => v.Code == voucherDto.Code))
                return BadRequest("Mã voucher này đã tồn tại.");

            if (!await _context.Promotions.AnyAsync(p => p.PromotionID == voucherDto.PromotionID))
                return BadRequest("Chương trình khuyến mãi không tồn tại.");

            var voucher = new Voucher
            {
                Code = voucherDto.Code,
                PromotionID = voucherDto.PromotionID,
                Quantity = voucherDto.Quantity,
                IsActive = voucherDto.IsActive
            };

            _context.Vouchers.Add(voucher);
            await _context.SaveChangesAsync();

            var result = await _context.Vouchers.Include(v => v.Promotion).FirstAsync(v => v.VoucherID == voucher.VoucherID);

            return CreatedAtAction(nameof(GetVoucher), new { id = result.VoucherID }, new VoucherDto
            {
                VoucherID = result.VoucherID,
                Code = result.Code,
                PromotionID = result.PromotionID,
                PromotionName = result.Promotion.PromotionName,
                Quantity = result.Quantity,
                IsActive = result.IsActive,
                DiscountType = result.Promotion.DiscountType.ToString(),
                DiscountValue = result.Promotion.DiscountValue,
                MinOrderAmount = result.Promotion.MinOrderAmount,
                StartDate = result.Promotion.StartDate,
                EndDate = result.Promotion.EndDate
            });
        }

        [HttpPut("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> PutVoucher(int id, VoucherCreateDto voucherDto)
        {
            var voucher = await _context.Vouchers.FindAsync(id);
            if (voucher == null) return NotFound();

            voucher.Code = voucherDto.Code;
            voucher.PromotionID = voucherDto.PromotionID;
            voucher.Quantity = voucherDto.Quantity;
            voucher.IsActive = voucherDto.IsActive;

            await _context.SaveChangesAsync();
            return NoContent();
        }

        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> DeleteVoucher(int id)
        {
            var voucher = await _context.Vouchers.FindAsync(id);
            if (voucher == null) return NotFound();

            _context.Vouchers.Remove(voucher);
            await _context.SaveChangesAsync();
            return NoContent();
        }

        // ======================= APPLY =========================

        [HttpPost("apply")]
        [AllowAnonymous]
        public async Task<ActionResult<VoucherApplyResponseDto>> ApplyVoucher(VoucherApplyRequestDto dto)
        {
            var voucher = await _context.Vouchers.Include(v => v.Promotion)
                .FirstOrDefaultAsync(v => v.Code == dto.VoucherCode && v.IsActive);

            if (voucher == null)
                return NotFound(new { message = "Voucher không tồn tại hoặc đã hết hạn." });

            var promo = voucher.Promotion;
            if (promo == null || !promo.StatusPromotion)
                return BadRequest(new { message = "Chương trình khuyến mãi không hợp lệ." });

            var today = DateTime.Now;
            if ((promo.StartDate.HasValue && promo.StartDate > today) ||
                (promo.EndDate.HasValue && promo.EndDate < today))
                return BadRequest(new { message = "Chương trình khuyến mãi đã hết hạn." });

            if (promo.MinOrderAmount.HasValue && dto.OrderTotal < promo.MinOrderAmount.Value)
                return BadRequest(new { message = $"Đơn hàng phải từ {promo.MinOrderAmount:N0}đ để áp dụng mã." });

            if (voucher.Quantity <= 0)
                return BadRequest(new { message = "Voucher đã được sử dụng hết." });

            decimal discount = promo.DiscountType switch
            {
                DiscountType.Percentage => dto.OrderTotal * promo.DiscountValue / 100,
                DiscountType.FixedAmount => promo.DiscountValue,
                _ => 0
            };

            if (discount > dto.OrderTotal)
                discount = dto.OrderTotal;

            return Ok(new VoucherApplyResponseDto
            {
                IsValid = true,
                Message = "Áp dụng mã thành công",
                DiscountAmount = discount,
                PromotionName = promo.PromotionName,
                VoucherId = voucher.VoucherID
            });
        }

        // ======================= SUGGEST =========================

        // ✅ Gợi ý mã giảm giá phù hợp theo orderTotal
        [HttpGet("available")]
        public async Task<IActionResult> GetAvailableVouchers([FromQuery] decimal orderTotal)
        {
            var userId = GetCurrentUserId();
            if (userId == null) return Unauthorized();

            var userVouchers = await _context.UserVouchers
                .Include(uv => uv.Voucher)
                    .ThenInclude(v => v.Promotion)
                .Where(uv => uv.UserID == userId && !uv.IsUsed && uv.Voucher.IsActive)
                .Select(uv => new
                {
                    uv.Voucher.VoucherID,
                    uv.Voucher.Code,
                    uv.Voucher.Promotion.PromotionName,
                    uv.Voucher.Promotion.Description,
                    uv.Voucher.Promotion.DiscountType,
                    uv.Voucher.Promotion.DiscountValue,
                    uv.Voucher.Promotion.MinOrderAmount
                })
                .ToListAsync();

            var validVouchers = userVouchers
                .Where(v => v.MinOrderAmount == null || orderTotal >= v.MinOrderAmount.Value)
                .ToList();

            return Ok(validVouchers);
        }

        private int? GetCurrentUserId()
        {
            var userIdString = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (int.TryParse(userIdString, out int userId)) return userId;
            return null;
        }
        // ======================= PUBLIC ALL AVAILABLE =========================
        // ✅ API cho phép mọi người xem tất cả các voucher đang còn hạn
        [HttpGet("all-available")]
        [AllowAnonymous]
        public async Task<IActionResult> GetAllAvailableVouchers()
        {
            var now = DateTime.Now;

            var vouchers = await _context.Vouchers
                .Include(v => v.Promotion)
                .Where(v =>
                    v.IsActive &&
                    v.Promotion.StatusPromotion == true &&
                    (v.Promotion.StartDate == null || v.Promotion.StartDate <= now) &&
                    (v.Promotion.EndDate == null || v.Promotion.EndDate >= now)
                )
                .Select(v => new
                {
                    v.VoucherID,
                    v.Code,
                    v.Promotion.PromotionName,
                    v.Promotion.Description,
                    v.Promotion.DiscountType,
                    v.Promotion.DiscountValue,
                    v.Promotion.MinOrderAmount
                })
                .ToListAsync();

            return Ok(vouchers);
        }



        [HttpGet("validate")]
        [AllowAnonymous]
        public async Task<ActionResult<VoucherApplyResponseDto>> Validate(string code, decimal total)
        {
            var dto = new VoucherApplyRequestDto
            {
                VoucherCode = code,
                OrderTotal = total
            };
            return await ApplyVoucher(dto);
        }
        

    }
}
