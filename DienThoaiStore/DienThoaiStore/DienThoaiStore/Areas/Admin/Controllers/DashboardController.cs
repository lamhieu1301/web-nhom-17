// File: Areas/Admin/Controllers/DashboardController.cs
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

[Area("Admin")] // Quan trọng: Khai báo Area
[Authorize(Roles = "Admin")] // Quan trọng: Chỉ ai có Role "Admin" mới vào được
public class DashboardController : Controller
{
    public IActionResult Index()
    {
        // Sau này bạn có thể thêm logic để lấy dữ liệu thống kê ở đây
        return View();
    }
}