using Microsoft.AspNetCore.Mvc;
namespace DienThoaiStore.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BannersController : ControllerBase
    {
        [HttpGet]
        public IActionResult GetBanners()
        {
            var banners = new[]
            {
                new { imageUrl = "/images/banner1.jpg", title = "iPhone 15 Pro", redirectLink = "/Product/Detail/1" },
                new { imageUrl = "/images/banner2.jpg", title = "Galaxy S24 Ultra", redirectLink = "/Product/Detail/2" }
            };
            return Ok(banners);
        }
    }
}