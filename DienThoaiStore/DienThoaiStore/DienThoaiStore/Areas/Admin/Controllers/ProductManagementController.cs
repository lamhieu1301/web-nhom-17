using DienThoaiStore.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace DienThoaiStore.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin")]
    public class ProductManagementController : Controller
    {
        private readonly ApplicationDbContext _context;

        public ProductManagementController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index(string searchString, int? brandId, decimal? minPrice, decimal? maxPrice)
        {
            // Lấy danh sách brands để hiển thị trong dropdown lọc
            ViewBag.Brands = new SelectList(await _context.Brands.ToListAsync(), "BrandID", "BrandName");

            // Truyền các giá trị filter hiện tại vào ViewBag để giữ lại khi reload
            ViewBag.CurrentSearch = searchString;
            ViewBag.CurrentBrandId = brandId;
            ViewBag.CurrentMinPrice = minPrice;
            ViewBag.CurrentMaxPrice = maxPrice;

            return View();
        }

        // GET: /Admin/ProductManagement/Create
        public async Task<IActionResult> Create()
        {
            ViewBag.Categories = new SelectList(await _context.Categories.ToListAsync(), "CategoryID", "CategoryName");
            ViewBag.Brands = new SelectList(await _context.Brands.ToListAsync(), "BrandID", "BrandName");
            return View();
        }

        public async Task<IActionResult> Edit(int id)
        {
            var product = await _context.Products.FindAsync(id);
            if (product == null)
            {
                return NotFound();
            }

            ViewBag.Categories = new SelectList(await _context.Categories.ToListAsync(), "CategoryID", "CategoryName");
            ViewBag.Brands = new SelectList(await _context.Brands.ToListAsync(), "BrandID", "BrandName");
            ViewBag.ProductId = id;

            return View();
        }
    }
}