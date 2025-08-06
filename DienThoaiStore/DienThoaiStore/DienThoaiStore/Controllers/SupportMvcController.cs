using DienThoaiStore.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using Microsoft.EntityFrameworkCore;

public class SupportMvcController : Controller
{
    private readonly ApplicationDbContext _context;

    public SupportMvcController(ApplicationDbContext context)
    {
        _context = context;
    }

    [Authorize]
    public async Task<IActionResult> MyQuestions()
    {
        var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        var questions = await _context.SupportQuestions
            .Where(q => q.UserID == userId)
            .OrderByDescending(q => q.CreatedAt)
            .ToListAsync();

        return View(questions);
    }

    [HttpGet]
    public IActionResult Ask()
    {
        return View();
    }
}
