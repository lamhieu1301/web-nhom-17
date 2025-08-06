using DienThoaiStore.Data;
using DienThoaiStore.DTOs;
using DienThoaiStore.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;

// Route được định nghĩa ở đây để gắn chặt với sản phẩm
[Route("api/products/{productId}/comments")]
[ApiController]
public class CommentsController : ControllerBase
{
    private readonly ApplicationDbContext _context;

    public CommentsController(ApplicationDbContext context)
    {
        _context = context;
    }

    // GET: api/products/1/comments
    [HttpGet]
    public async Task<ActionResult<IEnumerable<CommentDto>>> GetCommentsForProduct(int productId)
    {
        var comments = await _context.Comments
            .Where(c => c.ProductID == productId)
            .Include(c => c.User) // Lấy thông tin User để có UserName
            .OrderByDescending(c => c.DateComment)
            .Select(c => new CommentDto
            {
                CommentID = c.CommentID,
                ProductID = c.ProductID,
                UserID = c.UserID,
                UserName = c.User.UserName,
                DescriptionComment = c.DescriptionComment,
                DateComment = c.DateComment,
                Rating = c.Rating
            })
            .ToListAsync();

        return Ok(comments);
    }

    // POST: api/products/1/comments
    [HttpPost]
    [Authorize] // Chỉ người dùng đã đăng nhập mới được bình luận
    public async Task<ActionResult<CommentDto>> PostComment(int productId, CommentCreateDto commentDto)
    {
        var userId = GetCurrentUserId();
        if (userId == null) return Unauthorized();

        // Kiểm tra xem sản phẩm có tồn tại không
        if (!await _context.Products.AnyAsync(p => p.ProductID == productId))
        {
            return NotFound("Sản phẩm không tồn tại.");
        }

        // (Nâng cao) Kiểm tra xem user đã mua sản phẩm này chưa
        // bool hasPurchased = await _context.OrderDetails
        //     .AnyAsync(od => od.ProductVariant.ProductID == productId && od.Order.UserID == userId && od.Order.StatusOrder == "Đã giao");
        // if(!hasPurchased) return Forbid("Bạn cần mua sản phẩm này để có thể đánh giá.");

        var comment = new Comment
        {
            ProductID = productId,
            UserID = userId.Value,
            DescriptionComment = commentDto.DescriptionComment,
            Rating = commentDto.Rating,
            DateComment = DateTime.Now
        };

        _context.Comments.Add(comment);
        await _context.SaveChangesAsync();

        // Lấy lại thông tin đầy đủ để trả về
        var user = await _context.Users.FindAsync(userId.Value);
        var resultDto = new CommentDto
        {
            CommentID = comment.CommentID,
            ProductID = comment.ProductID,
            UserID = comment.UserID,
            UserName = user.UserName,
            DescriptionComment = comment.DescriptionComment,
            DateComment = comment.DateComment,
            Rating = comment.Rating
        };

        return CreatedAtAction(nameof(GetCommentsForProduct), new { productId = productId }, resultDto);
    }

    private int? GetCurrentUserId()
    {
        var userIdString = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? User.FindFirstValue(System.IdentityModel.Tokens.Jwt.JwtRegisteredClaimNames.Sub);
        if (int.TryParse(userIdString, out int userId))
        {
            return userId;
        }
        return null;
    }
}