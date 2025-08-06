using DienThoaiStore.Data;
using DienThoaiStore.DTOs;
using DienThoaiStore.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace DienThoaiStore.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CommentsApiController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public CommentsApiController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public IActionResult GetAll(string? search = null)
        {
            var comments = _context.Comments
                .Include(c => c.Product)
                .Include(c => c.User)
                .OrderByDescending(c => c.DateComment)
                .AsQueryable();

            if (!string.IsNullOrEmpty(search))
            {
                comments = comments.Where(c =>
                    c.DescriptionComment.Contains(search) ||
                    c.Product.ProductName.Contains(search) ||
                    c.User.FullName.Contains(search));
            }

            var result = comments.Select(c => new
            {
                c.CommentID,
                ProductName = c.Product.ProductName,
                UserName = c.User.FullName,
                c.DescriptionComment,
                c.Rating,
                Date = c.DateComment.ToString("dd/MM/yyyy HH:mm")
            });

            return Ok(result);
        }
        [HttpGet("by-product/{productId}")]
        public IActionResult GetByProduct(int productId)
        {
            var comments = _context.Comments
                .Include(c => c.User)
                .Where(c => c.ProductID == productId)
                .OrderByDescending(c => c.DateComment)
                .Select(c => new
                {
                    c.DescriptionComment,
                    c.Rating,
                    UserName = c.User.FullName,
                    Date = c.DateComment.ToString("dd/MM/yyyy HH:mm")
                }).ToList();

            return Ok(comments);
        }
        [HttpPost]
        [Authorize]
        public IActionResult PostComment([FromBody] CommentCreateDto dto)
        {
            var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier).Value);

            var comment = new Comment
            {
                ProductID = dto.ProductID,
                UserID = userId,
                DescriptionComment = dto.DescriptionComment,
                Rating = dto.Rating,
                DateComment = DateTime.Now
            };

            _context.Comments.Add(comment);
            _context.SaveChanges();

            return Ok(new { message = "Gửi bình luận thành công!" });
        }

    }
}
