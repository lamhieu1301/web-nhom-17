using DienThoaiStore.Data;
using DienThoaiStore.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

[Area("Admin")]
public class CommentManagementController : Controller
{
    private readonly ApplicationDbContext _context;
    public CommentManagementController(ApplicationDbContext context)
    {
        _context = context;
    }

    public IActionResult Index()
    {
        return View(); // Nếu dùng API, bạn có thể chỉ render HTML rồi fetch API sau
    }
}
