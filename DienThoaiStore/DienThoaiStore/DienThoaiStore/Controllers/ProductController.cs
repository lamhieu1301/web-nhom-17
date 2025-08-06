using DienThoaiStore.Data;
using DienThoaiStore.DTOs;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Linq; // Thêm namespace này để dùng .Where()
using System.Threading.Tasks;

namespace DienThoaiStore.Controllers // Thêm namespace cho controller
{
    public class ProductController : Controller
    {
        private readonly ApplicationDbContext _context;

        public ProductController(ApplicationDbContext context)
        {
            _context = context;
        }

        //=========================================================
        //  ACTION MỚI: Hiển thị sản phẩm theo danh mục
        //=========================================================
        //  URL: /Product/Index hoặc /Product?categoryId=1
        public async Task<IActionResult> Index(int? categoryId)
        {
            // Bắt đầu câu truy vấn, chưa thực thi ngay
            var productsQuery = _context.Products
                .Include(p => p.ProductVariants)
                .AsQueryable();

            if (categoryId.HasValue && categoryId > 0)
            {
                // Nếu có categoryId được cung cấp, lọc sản phẩm theo category đó
                productsQuery = productsQuery.Where(p => p.CategoryID == categoryId.Value);

                // Lấy tên của category để hiển thị làm tiêu đề trang
                var category = await _context.Categories.FindAsync(categoryId.Value);
                ViewData["Title"] = category?.CategoryName ?? "Sản phẩm"; // Nếu không tìm thấy, dùng "Sản phẩm"
            }
            else
            {
                // Nếu không có categoryId, hiển thị tất cả sản phẩm
                ViewData["Title"] = "Tất cả sản phẩm";
            }

            // Thực thi câu truy vấn và lấy danh sách sản phẩm
            var products = await productsQuery.ToListAsync();

            // Truyền danh sách sản phẩm đã lọc vào View "/Views/Product/Index.cshtml"
            return View(products);
        }

        //=========================================================
        //  ACTION CŨ: Xem chi tiết một sản phẩm (giữ nguyên)
        //=========================================================
        //  URL: /Product/Detail/5
        public async Task<IActionResult> Detail(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var product = await _context.Products
                .Include(p => p.Brand)
                .Include(p => p.ProductVariants)
                .FirstOrDefaultAsync(p => p.ProductID == id);

            if (product == null)
            {
                return NotFound();
            }

            return View(product); // Trả về View "/Views/Product/Detail.cshtml"
        }
        public async Task<IActionResult> Search(string term)
        {
            ViewData["SearchTerm"] = term;

            var products = await _context.Products
                .Include(p => p.Brand)
                .Include(p => p.ProductVariants)
                .Where(p => p.ProductName.Contains(term) || p.Brand.BrandName.Contains(term))
                .Select(p => new ProductSummaryDto
                {
                    ProductID = p.ProductID,
                    ProductName = p.ProductName,
                    ImageProduct = p.ImageProduct,
                    BrandName = p.Brand.BrandName,
                    StartingPrice = p.ProductVariants.Any() ? p.ProductVariants.Min(v => v.Price) : 0
                })
                .ToListAsync();

            return View("Index", products); // Tái sử dụng view Index
        }

    }
}