// File: Controllers/DeliveriesAPIController.cs

using DienThoaiStore.Data;
using DienThoaiStore.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace DienThoaiStore.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize] // Bắt buộc đăng nhập
    public class DeliveriesAPIController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public DeliveriesAPIController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<DeliveryDto>>> GetDeliveries()
        {
            var deliveries = await _context.Deliveries
                .Select(d => new DeliveryDto
                {
                    DeliveryID = d.DeliveryID,
                    DeliveryName = d.DeliveryName,
                    DeliveryCost = d.DeliveryCost
                })
                .ToListAsync();

            if (deliveries == null || !deliveries.Any())
            {
                return NotFound(new { message = "Không tìm thấy phương thức vận chuyển nào." });
            }

            return Ok(deliveries);
        }
        [HttpPost]
        public async Task<IActionResult> PostDelivery([FromBody] DeliveryDto dto)
        {
            if (dto == null || string.IsNullOrWhiteSpace(dto.DeliveryName)) return BadRequest();

            var delivery = new Delivery
            {
                DeliveryName = dto.DeliveryName,
                DeliveryCost = dto.DeliveryCost
            };

            _context.Deliveries.Add(delivery);
            await _context.SaveChangesAsync();

            return Ok(new { message = "Thêm thành công." });
        }

        // DELETE: api/DeliveriesAPI/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteDelivery(int id)
        {
            var delivery = await _context.Deliveries.FindAsync(id);
            if (delivery == null) return NotFound();

            _context.Deliveries.Remove(delivery);
            await _context.SaveChangesAsync();

            return Ok(new { message = "Đã xoá." });
        }
        // GET: api/DeliveriesAPI/5
        [HttpGet("{id}")]
        public async Task<ActionResult<DeliveryDto>> GetDelivery(int id)
        {
            var d = await _context.Deliveries.FindAsync(id);
            if (d == null) return NotFound();

            return new DeliveryDto
            {
                DeliveryID = d.DeliveryID,
                DeliveryName = d.DeliveryName,
                DeliveryCost = d.DeliveryCost
            };
        }
        // PUT: api/DeliveriesAPI/5
        [HttpPut("{id}")]
        public async Task<IActionResult> PutDelivery(int id, [FromBody] DeliveryDto dto)
        {
            if (id != dto.DeliveryID) return BadRequest();

            var delivery = await _context.Deliveries.FindAsync(id);
            if (delivery == null) return NotFound();

            delivery.DeliveryName = dto.DeliveryName;
            delivery.DeliveryCost = dto.DeliveryCost;

            await _context.SaveChangesAsync();
            return Ok(new { message = "Cập nhật thành công." });
        }

    }

}