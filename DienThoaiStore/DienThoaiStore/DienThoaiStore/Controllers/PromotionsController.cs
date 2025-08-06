using DienThoaiStore.Data;
using DienThoaiStore.DTOs;
using DienThoaiStore.Models;
using DienThoaiStore.Models.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace DienThoaiStore.Controllers
{
    [Route("api/promotions")]
    [ApiController]
    [Authorize(Roles = "Admin")]
    public class PromotionsController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public PromotionsController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<PromotionDto>>> GetPromotions()
        {
            return await _context.Promotions
                .Select(p => new PromotionDto
                {
                    PromotionID = p.PromotionID,
                    PromotionName = p.PromotionName,
                    DiscountType = p.DiscountType.ToString(),
                    DiscountValue = p.DiscountValue,
                    MinOrderAmount = p.MinOrderAmount,
                    StartDate = p.StartDate,
                    EndDate = p.EndDate,
                    Description = p.Description,
                    StatusPromotion = p.StatusPromotion
                })
                .ToListAsync();
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<PromotionDto>> GetPromotion(int id)
        {
            var p = await _context.Promotions.FindAsync(id);
            if (p == null) return NotFound();

            return new PromotionDto
            {
                PromotionID = p.PromotionID,
                PromotionName = p.PromotionName,
                DiscountType = p.DiscountType.ToString(),
                DiscountValue = p.DiscountValue,
                MinOrderAmount = p.MinOrderAmount,
                StartDate = p.StartDate,
                EndDate = p.EndDate,
                Description = p.Description,
                StatusPromotion = p.StatusPromotion
            };
        }

        [HttpPost]
        public async Task<ActionResult<PromotionDto>> PostPromotion(PromotionCreateDto dto)
        {
            var promo = new Promotion
            {
                PromotionName = dto.PromotionName,
                DiscountType = Enum.Parse<DiscountType>(dto.DiscountType),
                DiscountValue = dto.DiscountValue,
                MinOrderAmount = dto.MinOrderAmount,
                StartDate = dto.StartDate,
                EndDate = dto.EndDate,
                Description = dto.Description,
                StatusPromotion = dto.StatusPromotion
            };

            _context.Promotions.Add(promo);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetPromotion), new { id = promo.PromotionID }, new PromotionDto
            {
                PromotionID = promo.PromotionID,
                PromotionName = promo.PromotionName,
                DiscountType = promo.DiscountType.ToString(),
                DiscountValue = promo.DiscountValue,
                MinOrderAmount = promo.MinOrderAmount,
                StartDate = promo.StartDate,
                EndDate = promo.EndDate,
                Description = promo.Description,
                StatusPromotion = promo.StatusPromotion
            });
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> PutPromotion(int id, PromotionCreateDto dto)
        {
            var p = await _context.Promotions.FindAsync(id);
            if (p == null) return NotFound();

            p.PromotionName = dto.PromotionName;
            p.DiscountType = Enum.Parse<DiscountType>(dto.DiscountType);
            p.DiscountValue = dto.DiscountValue;
            p.MinOrderAmount = dto.MinOrderAmount;
            p.StartDate = dto.StartDate;
            p.EndDate = dto.EndDate;
            p.Description = dto.Description;
            p.StatusPromotion = dto.StatusPromotion;

            await _context.SaveChangesAsync();
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeletePromotion(int id)
        {
            var p = await _context.Promotions.FindAsync(id);
            if (p == null) return NotFound();

            _context.Promotions.Remove(p);
            await _context.SaveChangesAsync();
            return NoContent();
        }
    }
}
