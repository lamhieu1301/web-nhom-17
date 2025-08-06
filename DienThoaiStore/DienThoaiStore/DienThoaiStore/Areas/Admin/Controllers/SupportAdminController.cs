using DienThoaiStore.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;
using System;

namespace DienThoaiStore.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin")]
    public class SupportAdminController : Controller
    {
        private readonly ApplicationDbContext _context;

        public SupportAdminController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Unanswered()
        {
            var questions = await _context.SupportQuestions
                .Where(q => q.Answer == null)
                .OrderByDescending(q => q.CreatedAt)
                .ToListAsync();

            return View(questions);
        }

        [HttpGet]
        public async Task<IActionResult> Answer(int id)
        {
            var question = await _context.SupportQuestions.FindAsync(id);
            if (question == null) return NotFound();

            return View(question);
        }

        [HttpPost]
        public async Task<IActionResult> Answer(int id, string answer)
        {
            var question = await _context.SupportQuestions.FindAsync(id);
            if (question == null) return NotFound();

            question.Answer = answer;
            question.AnsweredAt = DateTime.Now;

            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Unanswered));
        }
    }
}
