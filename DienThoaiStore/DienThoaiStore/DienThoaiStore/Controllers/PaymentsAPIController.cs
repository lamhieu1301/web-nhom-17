using DienThoaiStore.Data;
using DienThoaiStore.DTOs;
using DienThoaiStore.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DienThoaiStore.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize] // Chỉ người dùng đã đăng nhập (admin) mới có quyền gọi
    public class PaymentsAPIController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public PaymentsAPIController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: api/PaymentsAPI
        [HttpGet]
        public async Task<ActionResult<IEnumerable<PaymentDto>>> GetPayments()
        {
            return await _context.Payments
                .Select(p => new PaymentDto
                {
                    PaymentID = p.PaymentID,
                    PaymentName = p.PaymentName
                }).ToListAsync();
        }

        // GET: api/PaymentsAPI/5
        [HttpGet("{id}")]
        public async Task<ActionResult<PaymentDto>> GetPayment(int id)
        {
            var payment = await _context.Payments.FindAsync(id);
            if (payment == null)
            {
                return NotFound();
            }

            return new PaymentDto
            {
                PaymentID = payment.PaymentID,
                PaymentName = payment.PaymentName
            };
        }

        // POST: api/PaymentsAPI
        [HttpPost]
        public async Task<IActionResult> PostPayment([FromBody] PaymentDto dto)
        {
            if (string.IsNullOrWhiteSpace(dto.PaymentName))
            {
                return BadRequest("Tên phương thức thanh toán không hợp lệ.");
            }

            var payment = new Payment
            {
                PaymentName = dto.PaymentName
            };

            _context.Payments.Add(payment);
            await _context.SaveChangesAsync();

            return Ok(new { message = "Đã thêm phương thức thanh toán." });
        }

        // PUT: api/PaymentsAPI/5
        [HttpPut("{id}")]
        public async Task<IActionResult> PutPayment(int id, [FromBody] PaymentDto dto)
        {
            if (id != dto.PaymentID)
            {
                return BadRequest("ID không khớp.");
            }

            var payment = await _context.Payments.FindAsync(id);
            if (payment == null)
            {
                return NotFound();
            }

            payment.PaymentName = dto.PaymentName;
            await _context.SaveChangesAsync();

            return Ok(new { message = "Cập nhật thành công." });
        }

        // DELETE: api/PaymentsAPI/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeletePayment(int id)
        {
            var payment = await _context.Payments.FindAsync(id);
            if (payment == null)
            {
                return NotFound();
            }

            _context.Payments.Remove(payment);
            await _context.SaveChangesAsync();

            return Ok(new { message = "Đã xoá phương thức thanh toán." });
        }
    }
}
