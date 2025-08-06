using DienThoaiStore.Data;
using DienThoaiStore.DTOs; // Giả sử bạn có DTOs
using DienThoaiStore.Models;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;

namespace DienThoaiStore.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly ApplicationDbContext _context;
        private readonly IConfiguration _configuration;

        public AuthController(ApplicationDbContext context, IConfiguration configuration)
        {
            _context = context;
            _configuration = configuration;
        }

        // Action POST /api/auth/login và register giữ nguyên vì đã tốt
        // ... (Giữ nguyên code Register và Login của bạn)

        //===========================================================
        // === SỬA LẠI ACTION "me" CHO ĐƠN GIẢN VÀ ĐÚNG YÊU CẦU ===
        //===========================================================
        // GET: api/Auth/me
        [HttpGet("me")]
        public async Task<IActionResult> GetCurrentUser()
        {
            // Cách 1: Ưu tiên kiểm tra cookie xác thực trước (cho web MVC)
            if (User.Identity?.IsAuthenticated ?? false)
            {
                // Lấy thông tin từ các claim đã được tạo khi đăng nhập
                var userDto = new
                {
                    UserName = User.FindFirstValue(ClaimTypes.Name),
                    FullName = User.FindFirstValue(ClaimTypes.GivenName),
                    RoleName = User.FindFirstValue(ClaimTypes.Role)
                };
                return Ok(userDto);
            }

            // Nếu không có cookie, thử kiểm tra Bearer token (cho mobile app hoặc SPA sau này)
            // (Đoạn code này chỉ để tham khảo, vì hiện tại web đang dùng cookie)

            return Unauthorized(); // Nếu không có bất kỳ hình thức xác thực nào, từ chối
        }


        #region Các Action khác không thay đổi
        // POST: api/auth/register
        [HttpPost("register")]
        public async Task<IActionResult> Register(RegisterDto registerDto)
        {
            if (await _context.Users.AnyAsync(u => u.UserName == registerDto.UserName))
            {
                return BadRequest("Tên đăng nhập đã tồn tại.");
            }
            if (await _context.Users.AnyAsync(u => u.Email == registerDto.Email))
            {
                return BadRequest("Email đã được sử dụng.");
            }
            var customerRole = await _context.Roles.FirstOrDefaultAsync(r => r.RoleName == "Customer");
            if (customerRole == null)
            {
                return StatusCode(500, "Lỗi hệ thống: Không tìm thấy vai trò Customer.");
            }
            var user = new User
            {
                UserName = registerDto.UserName,
                Email = registerDto.Email,
                FullName = registerDto.FullName,
                Phone = registerDto.Phone,
                Pass = BCrypt.Net.BCrypt.HashPassword(registerDto.Password),
                RoleID = customerRole.RoleID
            };
            _context.Users.Add(user);
            await _context.SaveChangesAsync();
            return Ok(new { message = "Đăng ký thành công!" });
        }

        // POST: api/auth/login
        [HttpPost("login")]
        public async Task<IActionResult> Login(LoginDto loginDto)
        {
            var user = await _context.Users.Include(u => u.Role).FirstOrDefaultAsync(u => u.UserName == loginDto.UserName);
            if (user == null || !BCrypt.Net.BCrypt.Verify(loginDto.Password, user.Pass))
            {
                return Unauthorized("Tên đăng nhập hoặc mật khẩu không chính xác.");
            }

            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, user.UserID.ToString()),
                new Claim(ClaimTypes.Name, user.UserName),
                new Claim(ClaimTypes.GivenName, user.FullName ?? ""),
                new Claim(ClaimTypes.Role, user.Role?.RoleName ?? "Customer") // An toàn hơn nếu Role bị null
            };
            var claimsIdentity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
            var authProperties = new AuthenticationProperties { IsPersistent = true, ExpiresUtc = DateTimeOffset.UtcNow.AddDays(30) };

            // Đăng nhập cho MVC bằng cookie
            await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, new ClaimsPrincipal(claimsIdentity), authProperties);

            // Vẫn tạo JWT cho client nếu cần
            var jwtToken = GenerateJwtToken(user);

            return Ok(new
            {
                message = "Đăng nhập thành công",
                token = jwtToken,
                user = new
                {
                    userName = user.UserName,
                    fullName = user.FullName,
                    email = user.Email
                }
            });
        }

        private string GenerateJwtToken(User user)
        {
            var tokenHandler = new JwtSecurityTokenHandler();
            var key = Encoding.ASCII.GetBytes(_configuration["Jwt:Key"]);
            var claims = new List<Claim>
            {
                new Claim(JwtRegisteredClaimNames.Sub, user.UserID.ToString()),
                new Claim(JwtRegisteredClaimNames.Name, user.UserName),
                new Claim(JwtRegisteredClaimNames.Email, user.Email),
                new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
                new Claim(ClaimTypes.Role, user.Role?.RoleName ?? "Customer")
            };
            var tokenDescriptor = new SecurityTokenDescriptor
            {
                Subject = new ClaimsIdentity(claims),
                Expires = DateTime.UtcNow.AddHours(8),
                Issuer = _configuration["Jwt:Issuer"],
                Audience = _configuration["Jwt:Audience"],
                SigningCredentials = new SigningCredentials(new SymmetricSecurityKey(key), SecurityAlgorithms.HmacSha256Signature)
            };
            var token = tokenHandler.CreateToken(tokenDescriptor);
            return tokenHandler.WriteToken(token);
        }
        #endregion
    }
}