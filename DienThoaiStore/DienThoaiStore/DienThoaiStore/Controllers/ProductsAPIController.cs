using DienThoaiStore.Data;
using DienThoaiStore.DTOs;
using DienThoaiStore.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using DienThoaiStore.Helpers;
using System.Text.Json;
using System;

namespace DienThoaiStore.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductsAPIController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public ProductsAPIController(ApplicationDbContext context)
        {
            _context = context;
        }

        // ======================= PHƯƠNG THỨC ĐÃ ĐƯỢC THÊM LẠI =======================
        // GET: api/ProductsAPI
        // Lấy danh sách sản phẩm với tìm kiếm, lọc, sắp xếp và phân trang
        [HttpGet]
        public async Task<ActionResult<IEnumerable<ProductSummaryDto>>> GetProducts(
            [FromQuery] string? searchTerm = null,
            [FromQuery] int? brandId = null,
            [FromQuery] int? categoryId = null,
            [FromQuery] string? sortBy = null,
            [FromQuery] int pageNumber = 1,
            [FromQuery] int pageSize = 10)
        {
            var query = _context.Products
                .Include(p => p.Brand)
                .Include(p => p.ProductVariants)
                .AsQueryable();

            // 1. Lọc (Filtering)
            if (brandId.HasValue)
            {
                query = query.Where(p => p.BrandID == brandId);
            }

            if (categoryId.HasValue)
            {
                query = query.Where(p => p.CategoryID == categoryId);
            }

            if (!string.IsNullOrEmpty(searchTerm))
            {
                var term = searchTerm.ToLower();
                query = query.Where(p => p.ProductName.ToLower().Contains(term)
                                       || p.Brand.BrandName.ToLower().Contains(term));
            }

            // 2. Sắp xếp (Sorting)
            query = sortBy?.ToLower() switch
            {
                "priceasc" => query.OrderBy(p => p.ProductVariants.Any() ? p.ProductVariants.Min(v => v.Price) : decimal.MaxValue),
                "pricedesc" => query.OrderByDescending(p => p.ProductVariants.Any() ? p.ProductVariants.Min(v => v.Price) : 0),
                _ => query.OrderByDescending(p => p.CreatedAt)
            };

            // 3. Chiếu sang DTO (Projection)
            var dtoQuery = query.Select(p => new ProductSummaryDto
            {
                ProductID = p.ProductID,
                ProductName = p.ProductName,
                ImageProduct = p.ImageProduct,
                BrandName = p.Brand.BrandName,
                StartingPrice = p.ProductVariants.Any() ? p.ProductVariants.Min(v => v.Price) : 0
            });

            // 4. Phân trang (Pagination)
            var pagedProducts = await PagedList<ProductSummaryDto>.CreateAsync(dtoQuery, pageNumber, pageSize);

            var paginationData = new
            {
                pagedProducts.TotalCount,
                pagedProducts.PageSize,
                pagedProducts.CurrentPage,
                pagedProducts.TotalPages,
                pagedProducts.HasNext,
                pagedProducts.HasPrevious
            };
            Response.Headers.Append("X-Pagination", JsonSerializer.Serialize(paginationData));

            return Ok(pagedProducts);
        }

        // ===========================================================================


        // GET: api/ProductsAPI/5
        // Lấy thông tin chi tiết của một sản phẩm
        [HttpGet("{id}")]
        public async Task<ActionResult<ProductDetailDto>> GetProduct(int id)
        {
            var product = await _context.Products
                .Include(p => p.Category)
                .Include(p => p.Brand)
                .Include(p => p.ProductVariants)
                .Include(p => p.ProductImages)
                .Select(p => new ProductDetailDto
                {
                    ProductID = p.ProductID,
                    ProductName = p.ProductName,
                    DescriptionProduct = p.DescriptionProduct,
                    ImageProduct = p.ImageProduct,
                    IsFeatured = p.IsFeatured,
                    CreatedAt = p.CreatedAt,
                    CategoryName = p.Category.CategoryName,
                    BrandName = p.Brand.BrandName,
                    Variants = p.ProductVariants.Select(v => new ProductVariantDto
                    {
                        VariantID = v.VariantID,
                        Color = v.Color,
                        Storage = v.Storage,
                        Price = v.Price,
                        Stock = v.Stock
                    }).ToList(),
                    Images = p.ProductImages.Select(i => new ProductImageDto
                    {
                        ImageID = i.ImageID,
                        ImageUrl = i.ImageUrl
                    }).ToList()
                })
                .FirstOrDefaultAsync(p => p.ProductID == id);

            if (product == null)
            {
                return NotFound();
            }

            return Ok(product);
        }

        // POST: api/ProductsAPI
        // Tạo một sản phẩm mới
        [HttpPost]
        [Authorize(AuthenticationSchemes = "Bearer", Roles = "Admin")] // Bảo vệ API này
        public async Task<ActionResult<ProductDetailDto>> PostProduct(ProductCreateDto productDto)
        {
            var product = new Product
            {
                ProductName = productDto.ProductName,
                DescriptionProduct = productDto.DescriptionProduct,
                ImageProduct = productDto.ImageProduct,
                IsFeatured = productDto.IsFeatured,
                CategoryID = productDto.CategoryID,
                BrandID = productDto.BrandID,
                CreatedAt = DateTime.Now
            };

            if (productDto.Variants != null)
            {
                product.ProductVariants = productDto.Variants.Select(v => new ProductVariant
                {
                    Color = v.Color,
                    Storage = v.Storage,
                    Price = v.Price,
                    Stock = v.Stock
                }).ToList();
            }

            _context.Products.Add(product);
            await _context.SaveChangesAsync();

            var createdProductDto = await GetProduct(product.ProductID);
            return CreatedAtAction(nameof(GetProduct), new { id = product.ProductID }, createdProductDto.Value);
        }


        // PUT: api/ProductsAPI/5
        // Cập nhật thông tin một sản phẩm
        [HttpPut("{id}")]
        [Authorize(AuthenticationSchemes = "Bearer", Roles = "Admin")] // Bảo vệ API này
        public async Task<IActionResult> PutProduct(int id, ProductCreateDto productDto)
        {
            var productInDb = await _context.Products
                                    .Include(p => p.ProductVariants)
                                    .FirstOrDefaultAsync(p => p.ProductID == id);

            if (productInDb == null)
            {
                return NotFound($"Không tìm thấy sản phẩm với ID = {id}");
            }

            productInDb.ProductName = productDto.ProductName;
            productInDb.DescriptionProduct = productDto.DescriptionProduct;
            productInDb.ImageProduct = productDto.ImageProduct;
            productInDb.IsFeatured = productDto.IsFeatured;
            productInDb.CategoryID = productDto.CategoryID;
            productInDb.BrandID = productDto.BrandID;

            var variantsToRemove = productInDb.ProductVariants
                .Where(vDb => !productDto.Variants.Any(vDto => vDto.VariantID == vDb.VariantID))
                .ToList();
            _context.ProductVariants.RemoveRange(variantsToRemove);

            foreach (var variantDto in productDto.Variants)
            {
                var variantInDb = productInDb.ProductVariants.FirstOrDefault(v => v.VariantID == variantDto.VariantID);
                if (variantInDb != null)
                {
                    variantInDb.Color = variantDto.Color;
                    variantInDb.Storage = variantDto.Storage;
                    variantInDb.Price = variantDto.Price;
                    variantInDb.Stock = variantDto.Stock;
                }
                else
                {
                    productInDb.ProductVariants.Add(new ProductVariant
                    {
                        Color = variantDto.Color,
                        Storage = variantDto.Storage,
                        Price = variantDto.Price,
                        Stock = variantDto.Stock
                    });
                }
            }

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!ProductExists(id))
                {
                    return NotFound();
                }
                else
                {
                    throw;
                }
            }

            return NoContent();
        }

        // DELETE: api/ProductsAPI/5
        // Xóa một sản phẩm
        [HttpDelete("{id}")]
        [Authorize(AuthenticationSchemes = "Bearer", Roles = "Admin")]
        public async Task<IActionResult> DeleteProduct(int id)
        {
            var product = await _context.Products.FindAsync(id);
            if (product == null)
            {
                return NotFound();
            }

            _context.Products.Remove(product);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private bool ProductExists(int id)
        {
            return _context.Products.Any(e => e.ProductID == id);
        }
        [HttpGet("featured")]
        [AllowAnonymous]
        public async Task<IActionResult> GetFeaturedProducts()
        {
            var products = await _context.Products
                .Include(p => p.Brand)
                .Include(p => p.ProductVariants)
                .Where(p => p.IsFeatured)
                .Select(p => new ProductSummaryDto
                {
                    ProductID = p.ProductID,
                    ProductName = p.ProductName,
                    ImageProduct = p.ImageProduct,
                    BrandName = p.Brand.BrandName,
                    StartingPrice = p.ProductVariants.Any() ? p.ProductVariants.Min(v => v.Price) : 0
                })
                .ToListAsync();

            return Ok(products);
        }
        [HttpGet("filter")]
        public async Task<IActionResult> FilterProducts(
            int? categoryId,
            int? brandId,
            decimal? minPrice,
            decimal? maxPrice,
            string? colors,
            string? storages)
        {
            var query = _context.Products
                .Include(p => p.Brand)
                .Include(p => p.ProductVariants)
                .AsQueryable();

            if (categoryId.HasValue && categoryId.Value > 0)
                query = query.Where(p => p.CategoryID == categoryId);

            if (brandId.HasValue)
                query = query.Where(p => p.BrandID == brandId);

            if (minPrice.HasValue)
                query = query.Where(p => p.ProductVariants.Any(v => v.Price >= minPrice));

            if (maxPrice.HasValue)
                query = query.Where(p => p.ProductVariants.Any(v => v.Price <= maxPrice));

            if (!string.IsNullOrEmpty(colors))
            {
                var colorList = colors.Split(',').Select(c => c.Trim().ToLower()).ToList();
                query = query.Where(p => p.ProductVariants.Any(v => colorList.Contains(v.Color.ToLower())));
            }

            if (!string.IsNullOrEmpty(storages))
            {
                var storageList = storages.Split(',').Select(s => s.Trim().ToLower()).ToList();
                query = query.Where(p => p.ProductVariants.Any(v => storageList.Contains(v.Storage.ToLower())));
            }

            var products = await query.Select(p => new ProductSummaryDto
            {
                ProductID = p.ProductID,
                ProductName = p.ProductName,
                ImageProduct = p.ImageProduct,
                BrandName = p.Brand.BrandName,
                StartingPrice = p.ProductVariants.Any() ? p.ProductVariants.Min(v => v.Price) : 0
            }).ToListAsync();

            return Ok(products);
        }

        [HttpGet("distinct-variants")]
        public async Task<IActionResult> GetDistinctVariantValues()
        {
            var variants = await _context.ProductVariants.ToListAsync();

            var colors = variants
                .Where(v => !string.IsNullOrEmpty(v.Color))
                .Select(v => v.Color.Trim())
                .Distinct()
                .OrderBy(c => c)
                .ToList();

            var storages = variants
                .Where(v => !string.IsNullOrEmpty(v.Storage))
                .Select(v => v.Storage.Trim())
                .Distinct()
                .OrderBy(s => s)
                .ToList();

            return Ok(new { colors, storages });
        }
        
        [HttpGet("suggest")]
        [AllowAnonymous]
        public async Task<IActionResult> Suggest([FromQuery] string term)
        {
            if (string.IsNullOrWhiteSpace(term))
                return Ok(new List<ProductSummaryDto>());

            term = term.ToLower();

            var suggestions = await _context.Products
                .Include(p => p.ProductVariants)
                .Where(p => p.ProductName.ToLower().Contains(term))
                .Select(p => new ProductSummaryDto
                {
                    ProductID = p.ProductID,
                    ProductName = p.ProductName,
                    ImageProduct = p.ImageProduct,
                    StartingPrice = p.ProductVariants.Any() ? p.ProductVariants.Min(v => v.Price) : 0
                })
                .Take(8)
                .ToListAsync();

            return Ok(suggestions);
        }


    }
}