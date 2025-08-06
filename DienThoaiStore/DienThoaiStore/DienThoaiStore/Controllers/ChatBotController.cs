using DienThoaiStore.Data;
using DienThoaiStore.DTOs;
using DienThoaiStore.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace DienThoaiStore.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ChatbotController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public ChatbotController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpPost("ask")]
        public async Task<IActionResult> ProcessQuestion([FromBody] ChatbotRequest request)
        {
            try
            {
                // Phân tích câu hỏi và xác định intent
                var intent = AnalyzeIntent(request.Question);
                
                switch (intent)
                {
                    case "search_product":
                        return await HandleProductSearch(request.Question);
                    
                    case "search_brand":
                        return await HandleBrandSearch(request.Question);
                    
                    case "price_range":
                        return await HandlePriceRangeSearch(request.Question);
                    
                    case "feature_request":
                        return await HandleFeatureSearch(request.Question);
                    
                    default:
                        return await HandleGeneralQuestion(request.Question);
                }
            }
            catch (Exception ex)
            {
                return StatusCode(500, new ChatbotResponse
                {
                    Message = "Xin lỗi, có lỗi xảy ra khi xử lý yêu cầu của bạn.",
                    Products = new List<ProductSummaryDto>()
                });
            }
        }

        private string AnalyzeIntent(string question)
        {
            question = question.ToLower();
            
            if (question.Contains("tìm") || question.Contains("kiếm") || question.Contains("mua"))
                return "search_product";
            
            if (question.Contains("hãng") || question.Contains("thương hiệu") || question.Contains("samsung") || question.Contains("iphone") || question.Contains("xiaomi"))
                return "search_brand";
            
            if (question.Contains("giá") || question.Contains("rẻ") || question.Contains("đắt") || question.Contains("tầm giá"))
                return "price_range";
            
            if (question.Contains("tính năng") || question.Contains("pin") || question.Contains("camera") || question.Contains("màn hình"))
                return "feature_request";
            
            return "general";
        }

        private async Task<IActionResult> HandleProductSearch(string question)
        {
            // Sử dụng API suggest có sẵn từ ProductsAPIController
            var products = await _context.Products
                .Include(p => p.Brand)
                .Include(p => p.ProductVariants)
                .Where(p => p.ProductName.ToLower().Contains(question.ToLower()))
                .Select(p => new ProductSummaryDto
                {
                    ProductID = p.ProductID,
                    ProductName = p.ProductName,
                    ImageProduct = p.ImageProduct,
                    BrandName = p.Brand.BrandName,
                    StartingPrice = p.ProductVariants.Any() ? p.ProductVariants.Min(v => v.Price) : 0
                })
                .Take(5)
                .ToListAsync();

            if (products.Any())
            {
                return Ok(new ChatbotResponse
                {
                    Message = $"Tìm thấy {products.Count} sản phẩm phù hợp:",
                    Products = products
                });
            }

            return Ok(new ChatbotResponse
            {
                Message = "Không tìm thấy sản phẩm phù hợp. Bạn có thể thử với từ khóa khác hoặc mô tả chi tiết hơn.",
                Products = new List<ProductSummaryDto>()
            });
        }

        private async Task<IActionResult> HandleBrandSearch(string question)
        {
            // Tìm brand phù hợp
            var brand = await _context.Brands
                .FirstOrDefaultAsync(b => question.ToLower().Contains(b.BrandName.ToLower()));
            
            if (brand == null)
            {
                return Ok(new ChatbotResponse
                {
                    Message = "Không tìm thấy hãng sản xuất phù hợp. Các hãng hiện có: Samsung, Apple, Xiaomi, Oppo...",
                    Products = new List<ProductSummaryDto>()
                });
            }

            // Lấy sản phẩm của brand
            var products = await _context.Products
                .Include(p => p.Brand)
                .Include(p => p.ProductVariants)
                .Where(p => p.BrandID == brand.BrandID)
                .Select(p => new ProductSummaryDto
                {
                    ProductID = p.ProductID,
                    ProductName = p.ProductName,
                    ImageProduct = p.ImageProduct,
                    BrandName = p.Brand.BrandName,
                    StartingPrice = p.ProductVariants.Any() ? p.ProductVariants.Min(v => v.Price) : 0
                })
                .Take(5)
                .ToListAsync();

            return Ok(new ChatbotResponse
            {
                Message = $"Dưới đây là các sản phẩm của {brand.BrandName}:",
                Products = products
            });
        }

        private async Task<IActionResult> HandlePriceRangeSearch(string question)
        {
            // Phân tích khoảng giá từ câu hỏi
            var priceRange = ExtractPriceRange(question);
            
            var products = await _context.Products
                .Include(p => p.Brand)
                .Include(p => p.ProductVariants)
                .Where(p => p.ProductVariants.Any(v => 
                    v.Price >= priceRange.Min && v.Price <= priceRange.Max))
                .Select(p => new ProductSummaryDto
                {
                    ProductID = p.ProductID,
                    ProductName = p.ProductName,
                    ImageProduct = p.ImageProduct,
                    BrandName = p.Brand.BrandName,
                    StartingPrice = p.ProductVariants.Any() ? p.ProductVariants.Min(v => v.Price) : 0
                })
                .Take(5)
                .ToListAsync();

            return Ok(new ChatbotResponse
            {
                Message = $"Các sản phẩm trong khoảng giá {priceRange.Min.ToString("N0")}đ - {priceRange.Max.ToString("N0")}đ:",
                Products = products
            });
        }

        private (decimal Min, decimal Max) ExtractPriceRange(string question)
        {
            // Mặc định nếu không xác định được giá
            decimal min = 0, max = 100000000;
            
            if (question.Contains("dưới") || question.Contains("<"))
            {
                var parts = question.Split(new[] { "dưới", "<" }, StringSplitOptions.RemoveEmptyEntries);
                if (parts.Length > 1 && decimal.TryParse(new string(parts[1].Where(c => char.IsDigit(c)).ToArray()), out decimal value))
                {
                    max = value;
                }
            }
            else if (question.Contains("trên") || question.Contains(">"))
            {
                var parts = question.Split(new[] { "trên", ">" }, StringSplitOptions.RemoveEmptyEntries);
                if (parts.Length > 1 && decimal.TryParse(new string(parts[1].Where(c => char.IsDigit(c)).ToArray()), out decimal value))
                {
                    min = value;
                }
            }
            else if (question.Contains("từ") && question.Contains("đến"))
            {
                // Xử lý trường hợp "từ X đến Y"
            }
            else if (question.Contains("tầm"))
            {
                // Xử lý trường hợp "tầm X triệu"
            }
            
            return (min, max);
        }

        private async Task<IActionResult> HandleFeatureSearch(string question)
        {
            // Tìm sản phẩm có tính năng phù hợp
            var products = await _context.Products
                .Include(p => p.Brand)
                .Include(p => p.ProductVariants)
                .Where(p => p.DescriptionProduct.ToLower().Contains(question.ToLower()) || 
                             p.ProductName.ToLower().Contains(question.ToLower()))
                .Select(p => new ProductSummaryDto
                {
                    ProductID = p.ProductID,
                    ProductName = p.ProductName,
                    ImageProduct = p.ImageProduct,
                    BrandName = p.Brand.BrandName,
                    StartingPrice = p.ProductVariants.Any() ? p.ProductVariants.Min(v => v.Price) : 0
                })
                .Take(5)
                .ToListAsync();

            return Ok(new ChatbotResponse
            {
                Message = $"Các sản phẩm có tính năng phù hợp:",
                Products = products
            });
        }

        private async Task<IActionResult> HandleGeneralQuestion(string question)
        {
            // Câu hỏi chung về cửa hàng, chính sách...
            if (question.Contains("giờ mở cửa") || question.Contains("mấy giờ mở cửa"))
            {
                return Ok(new ChatbotResponse
                {
                    Message = "Cửa hàng mở cửa từ 8:00 - 22:00 tất cả các ngày trong tuần.",
                    Products = new List<ProductSummaryDto>()
                });
            }
            
            if (question.Contains("địa chỉ") || question.Contains("ở đâu"))
            {
                return Ok(new ChatbotResponse
                {
                    Message = "Cửa hàng chúng tôi tại 123 Nguyễn Văn Linh, Quận 7, TP.HCM",
                    Products = new List<ProductSummaryDto>()
                });
            }
            
            // Mặc định
            return Ok(new ChatbotResponse
            {
                Message = "Xin lỗi, tôi không hiểu câu hỏi của bạn. Bạn có thể thử với các từ khóa về sản phẩm, hãng sản xuất hoặc khoảng giá.",
                Products = new List<ProductSummaryDto>()
            });
        }

        [HttpGet("brands")]
        public async Task<IActionResult> GetAllBrands()
        {
            var brands = await _context.Brands
                .Select(b => new { b.BrandID, b.BrandName })
                .ToListAsync();
            
            return Ok(brands);
        }
    }

    public class ChatbotRequest
    {
        public string Question { get; set; }
    }

    public class ChatbotResponse
    {
        public string Message { get; set; }
        public List<ProductSummaryDto> Products { get; set; }
    }
}