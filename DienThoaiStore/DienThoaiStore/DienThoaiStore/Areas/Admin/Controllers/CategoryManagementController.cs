using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

[Area("Admin")]
[Authorize(Roles = "Admin")]
public class CategoryManagementController : Controller
{
    public IActionResult Index() => View();
}