// File: Controllers/BannersAPIController.cs

using DienThoaiStore.Data;
using DienThoaiStore.Models; // Namespace chứa model Banner
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace DienThoaiStore.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BannersAPIController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public BannersAPIController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: /api/BannersAPI
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Banner>>> GetBanners()
        {
            // Chỉ lấy các banner đang được kích hoạt (IsActive = true)
            var activeBanners = await _context.Banners
                .Where(b => b.IsActive)
                .ToListAsync();

            return Ok(activeBanners);
        }
    }
}