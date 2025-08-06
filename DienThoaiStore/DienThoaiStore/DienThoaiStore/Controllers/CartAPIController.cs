using DienThoaiStore.Data;
using DienThoaiStore.DTOs;
using DienThoaiStore.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;

namespace DienThoaiStore.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(AuthenticationSchemes = "Bearer")]
    public class CartAPIController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public CartAPIController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: api/cart
        // Lấy tất cả sản phẩm trong giỏ hàng của người dùng hiện tại
        [HttpGet]
        public async Task<ActionResult<IEnumerable<CartItemDto>>> GetCartItems()
        {
            var userId = GetCurrentUserId();
            if (userId == null) return Unauthorized();

            var cartItems = await _context.CartItems
                .Where(ci => ci.UserID == userId)
                .Include(ci => ci.ProductVariant)
                    .ThenInclude(pv => pv.Product) // Tải thông tin Product từ ProductVariant
                .Select(ci => new CartItemDto
                {
                    CartItemID = ci.CartItemID,
                    ProductID = ci.ProductVariant.ProductID,
                    VariantID = ci.VariantID,
                    ProductName = ci.ProductVariant.Product.ProductName,
                    ImageProduct = ci.ProductVariant.Product.ImageProduct,
                    Color = ci.ProductVariant.Color,
                    Storage = ci.ProductVariant.Storage,
                    Quantity = ci.Quantity,
                    Price = ci.ProductVariant.Price
                })
                .ToListAsync();

            return Ok(cartItems);
        }

        // POST: api/cart
        // Thêm một sản phẩm vào giỏ hàng
        [HttpPost]
        public async Task<IActionResult> AddToCart(AddItemToCartDto addItemDto)
        {
            var userId = GetCurrentUserId();
            if (userId == null) return Unauthorized();

            // Kiểm tra xem biến thể sản phẩm có tồn tại và còn hàng không
            var variant = await _context.ProductVariants.FindAsync(addItemDto.VariantID);
            if (variant == null)
            {
                return NotFound("Sản phẩm không tồn tại.");
            }
            if (variant.Stock < addItemDto.Quantity)
            {
                return BadRequest("Số lượng tồn kho không đủ.");
            }

            // Kiểm tra xem sản phẩm đã có trong giỏ hàng chưa
            var cartItem = await _context.CartItems
                .FirstOrDefaultAsync(ci => ci.UserID == userId && ci.VariantID == addItemDto.VariantID);

            if (cartItem != null)
            {
                // Nếu đã có, cộng dồn số lượng
                cartItem.Quantity += addItemDto.Quantity;
            }
            else
            {
                // Nếu chưa có, tạo mới
                cartItem = new CartItem
                {
                    UserID = userId.Value,
                    VariantID = addItemDto.VariantID,
                    Quantity = addItemDto.Quantity
                };
                _context.CartItems.Add(cartItem);
            }

            await _context.SaveChangesAsync();
            return Ok(new { message = "Thêm vào giỏ hàng thành công!" });
        }

        // PUT: api/cart/{variantId}
        // Cập nhật số lượng của một sản phẩm trong giỏ
        [HttpPut("{variantId}")]
        public async Task<IActionResult> UpdateCartItem(int variantId, [FromBody] int quantity)
        {
            if (quantity <= 0)
            {
                return BadRequest("Số lượng phải lớn hơn 0.");
            }

            var userId = GetCurrentUserId();
            if (userId == null) return Unauthorized();

            var cartItem = await _context.CartItems
                                     .Include(ci => ci.ProductVariant)
                                     .FirstOrDefaultAsync(ci => ci.UserID == userId && ci.VariantID == variantId);

            if (cartItem == null)
            {
                return NotFound("Sản phẩm không có trong giỏ hàng.");
            }

            if (cartItem.ProductVariant.Stock < quantity)
            {
                return BadRequest("Số lượng tồn kho không đủ.");
            }

            cartItem.Quantity = quantity;
            await _context.SaveChangesAsync();

            return NoContent();
        }


        // DELETE: api/cart/{variantId}
        // Xóa một sản phẩm khỏi giỏ hàng
        [HttpDelete("{variantId}")]
        public async Task<IActionResult> RemoveFromCart(int variantId)
        {
            var userId = GetCurrentUserId();
            if (userId == null) return Unauthorized();

            var cartItem = await _context.CartItems
                .FirstOrDefaultAsync(ci => ci.UserID == userId && ci.VariantID == variantId);

            if (cartItem == null)
            {
                return NotFound("Sản phẩm không có trong giỏ hàng.");
            }

            _context.CartItems.Remove(cartItem);
            await _context.SaveChangesAsync();
            return NoContent();
        }

        // Hàm tiện ích để lấy UserID từ token
        private int? GetCurrentUserId()
        {
            var userIdString = User.FindFirstValue(ClaimTypes.NameIdentifier); // Lấy ID từ claim 'sub' của JWT
            if (string.IsNullOrEmpty(userIdString))
            {
                // Fallback cho trường hợp claim là JwtRegisteredClaimNames.Sub
                userIdString = User.FindFirstValue(JwtRegisteredClaimNames.Sub);
            }

            if (int.TryParse(userIdString, out int userId))
            {
                return userId;
            }
            return null;
        }
    }
}