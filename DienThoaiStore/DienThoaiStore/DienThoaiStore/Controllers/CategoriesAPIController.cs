// File: Controllers/CategoriesAPIController.cs
using DienThoaiStore.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;

[Route("api/[controller]")]
[ApiController]
public class CategoriesAPIController : ControllerBase
{
    private readonly ApplicationDbContext _context;
    public CategoriesAPIController(ApplicationDbContext context)
    {
        _context = context;
    }

    // GET: /api/CategoriesAPI
    [HttpGet]
    public async Task<IActionResult> GetCategories()
    {
        var categories = await _context.Categories.ToListAsync();
        return Ok(categories);
    }
}