// File: Areas/Admin/Controllers/UserManagementController.cs
using DienThoaiStore.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;

[Area("Admin")]
[Authorize(Roles = "Admin")]
public class UserManagementController : Controller
{
    private readonly ApplicationDbContext _context;

    public UserManagementController(ApplicationDbContext context)
    {
        _context = context;
    }

    // READ: Trả về trang danh sách
    public IActionResult Index()
    {
        return View();
    }

    // UPDATE: Trả về trang chỉnh sửa
    public async Task<IActionResult> Edit(int id)
    {
        // Lấy danh sách Roles để tạo dropdown
        ViewBag.Roles = new SelectList(await _context.Roles.ToListAsync(), "RoleID", "RoleName");
        ViewBag.UserId = id;
        return View();
    }
}