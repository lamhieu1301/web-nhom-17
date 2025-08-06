using DienThoaiStore.Data;
using DienThoaiStore.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using Microsoft.EntityFrameworkCore;
namespace DienThoaiStore.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SupportController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public SupportController(ApplicationDbContext context)
        {
            _context = context;
        }

        // ✅ 1. Người dùng gửi câu hỏi
        [HttpPost("ask")]
        [Authorize]
        public async Task<IActionResult> Ask([FromBody] string question)
        {
            var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

            var q = new SupportQuestion
            {
                UserID = userId,
                Title = "Câu hỏi từ người dùng", // hoặc để trống nếu bạn không cần
                Content = question
            };


            _context.SupportQuestions.Add(q);
            await _context.SaveChangesAsync();

            return Ok(new { message = "Câu hỏi đã được gửi." });
        }

        // ✅ 2. Admin trả lời câu hỏi
        [HttpPost("answer/{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Answer(int id, [FromBody] string answer)
        {
            var q = await _context.SupportQuestions.FindAsync(id);
            if (q == null) return NotFound();

            q.Answer = answer;
            q.AnsweredAt = DateTime.Now;

            await _context.SaveChangesAsync();
            return Ok(new { message = "Đã trả lời câu hỏi." });
        }

        // ✅ 3. Admin xem danh sách câu hỏi chưa trả lời
        [HttpGet("unanswered")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> GetUnanswered()
        {
            var result = await _context.SupportQuestions
                .Where(q => q.Answer == null)
                .OrderByDescending(q => q.CreatedAt)
                .ToListAsync();

            return Ok(result);
        }

        // ✅ 4. Người dùng xem tất cả câu hỏi đã gửi và trả lời
        [HttpGet("my-questions")]
        [Authorize]
        public async Task<IActionResult> MyQuestions()
        {
            var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

            var result = await _context.SupportQuestions
                .Where(q => q.UserID == userId)
                .OrderByDescending(q => q.CreatedAt)
                .ToListAsync();

            return Ok(result);
        }
    }

}
