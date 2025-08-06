using Microsoft.AspNetCore.Mvc;

namespace DienThoaiStore.Areas.Admin.Controllers
{
   
    [Route("api/[controller]")]
    [ApiController]
    public class ImagesController : ControllerBase
    {
        private readonly IWebHostEnvironment _env;

        public ImagesController(IWebHostEnvironment env)
        {
            _env = env;
        }

        [HttpGet("product-images")]
        public IActionResult GetProductImages()
        {
            var imageFolder = Path.Combine(_env.WebRootPath, "images", "products");

            if (!Directory.Exists(imageFolder))
                return NotFound("Thư mục ảnh không tồn tại.");

            var files = Directory.GetFiles(imageFolder)
                                 .Select(Path.GetFileName)
                                 .Where(f => f.EndsWith(".jpg") || f.EndsWith(".png") || f.EndsWith(".jpeg"))
                                 .ToList();

            return Ok(files); // trả về danh sách tên file
        }
    }
}
