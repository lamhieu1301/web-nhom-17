using DienThoaiStore.Data;
using DienThoaiStore.DTOs;
using DienThoaiStore.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace DienThoaiStore.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BrandsController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public BrandsController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: api/Brands
        [HttpGet]
        public async Task<ActionResult<IEnumerable<BrandDto>>> GetBrands()
        {
            return await _context.Brands
                .Select(b => new BrandDto
                {
                    BrandID = b.BrandID,
                    BrandName = b.BrandName,
                    LogoUrl = b.LogoUrl
                })
                .ToListAsync();
        }

        // GET: api/Brands/5
        [HttpGet("{id}")]
        public async Task<ActionResult<BrandDto>> GetBrand(int id)
        {
            var brand = await _context.Brands
                .Select(b => new BrandDto
                {
                    BrandID = b.BrandID,
                    BrandName = b.BrandName,
                    LogoUrl = b.LogoUrl
                })
                .FirstOrDefaultAsync(b => b.BrandID == id);

            if (brand == null)
            {
                return NotFound();
            }

            return brand;
        }

        // POST: api/Brands
        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<BrandDto>> PostBrand(BrandCreateDto brandDto)
        {
            var brand = new Brand
            {
                BrandName = brandDto.BrandName,
                LogoUrl = brandDto.LogoUrl
            };

            _context.Brands.Add(brand);
            await _context.SaveChangesAsync();

            var resultDto = new BrandDto
            {
                BrandID = brand.BrandID,
                BrandName = brand.BrandName,
                LogoUrl = brand.LogoUrl
            };

            return CreatedAtAction(nameof(GetBrand), new { id = brand.BrandID }, resultDto);
        }

        // PUT: api/Brands/5
        [HttpPut("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> PutBrand(int id, BrandCreateDto brandDto)
        {
            var brand = await _context.Brands.FindAsync(id);
            if (brand == null)
            {
                return NotFound();
            }

            brand.BrandName = brandDto.BrandName;
            brand.LogoUrl = brandDto.LogoUrl;

            await _context.SaveChangesAsync();
            return NoContent();
        }

        // DELETE: api/Brands/5
        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> DeleteBrand(int id)
        {
            var brand = await _context.Brands.FindAsync(id);
            if (brand == null)
            {
                return NotFound();
            }

            if (await _context.Products.AnyAsync(p => p.BrandID == id))
            {
                return BadRequest("Không thể xóa thương hiệu này vì vẫn còn sản phẩm thuộc về nó.");
            }

            _context.Brands.Remove(brand);
            await _context.SaveChangesAsync();
            return NoContent();
        }
    }
}