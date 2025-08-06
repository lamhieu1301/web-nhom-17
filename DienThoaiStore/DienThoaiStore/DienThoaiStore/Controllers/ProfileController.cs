using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DienThoaiStore.Controllers
{
    // Controllers/ProfileController.cs
    [Authorize]
    public class ProfileController : Controller
    {
        public IActionResult Index() => View(); // Thông tin cá nhân
        public IActionResult ChangePassword() => View(); // Đổi mật khẩu
    }

}
