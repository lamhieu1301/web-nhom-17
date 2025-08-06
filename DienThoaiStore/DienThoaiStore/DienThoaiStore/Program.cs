using DienThoaiStore.Data;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

//-------------------------------------------------
// 1. Cấu hình các dịch vụ (Services)
//-------------------------------------------------

// Thêm dịch vụ cho Controller và View. Đây là nền tảng cho cả MVC và API.
builder.Services.AddControllersWithViews()
    .AddJsonOptions(options =>
    {
        // Bỏ qua các tham chiếu vòng tròn khi serialize JSON
        options.JsonSerializerOptions.ReferenceHandler = System.Text.Json.Serialization.ReferenceHandler.IgnoreCycles;
    });

// Cấu hình kết nối đến SQL Server Database
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseLazyLoadingProxies().UseSqlServer(connectionString));
builder.Services.AddHttpContextAccessor();
// Cấu hình dịch vụ Xác thực bằng JWT Bearer
builder.Services.AddAuthentication(options =>
{
    // Cơ chế xác thực mặc định là Cookie, dùng cho các trang MVC
    options.DefaultScheme = "Cookies";
    options.DefaultChallengeScheme = "Cookies";
})
.AddCookie("Cookies", options =>
{
    options.LoginPath = "/Account/Login";
    options.AccessDeniedPath = "/Account/AccessDenied";
    // XÓA các dòng ExpireTimeSpan và SlidingExpiration
    // Hoặc có thể để rõ ràng hơn bằng cách set ExpireTimeSpan là null, nhưng xóa đi là đủ
})
.AddJwtBearer("Bearer", options => // Đặt tên rõ ràng cho scheme là "Bearer"
{
    // Cấu hình cho JWT Bearer không thay đổi
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuer = true,
        ValidateAudience = true,
        ValidateLifetime = true,
        ValidateIssuerSigningKey = true,
        ValidIssuer = builder.Configuration["Jwt:Issuer"],
        ValidAudience = builder.Configuration["Jwt:Audience"],
        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(builder.Configuration["Jwt:Key"]))
    };
});


// =========================================================
// === CẬP NHẬT: Thêm dịch vụ cho Giỏ hàng (Session) ===
// =========================================================
builder.Services.AddDistributedMemoryCache(); // Bắt buộc phải có để Session hoạt động

builder.Services.AddSession(options =>
{
    // Cấu hình thời gian chờ cho Session, ví dụ 30 phút
    options.IdleTimeout = TimeSpan.FromMinutes(30);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true; // Đảm bảo cookie session hoạt động
});


//-------------------------------------------------
// 2. Xây dựng ứng dụng và cấu hình Pipeline (Middleware)
//-------------------------------------------------

var app = builder.Build();

// Cấu hình pipeline cho môi trường Development và Production
if (app.Environment.IsDevelopment())
{
    // Bật trang báo lỗi chi tiết cho lập trình viên
    app.UseDeveloperExceptionPage();
}
else
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

// Các middleware quan trọng
app.UseHttpsRedirection();
app.UseStaticFiles(); // Phục vụ file css, js, hình ảnh... từ wwwroot

app.UseRouting(); // Bật cơ chế định tuyến (routing)

// Cần gọi UseAuthentication() TRƯỚC UseAuthorization()
app.UseAuthentication();
app.UseAuthorization();


// =============================================================
// === CẬP NHẬT: Bật middleware cho Session                   ===
// === Middleware này PHẢI được gọi SAU UseRouting và TRƯỚC Map... ===
// =============================================================
app.UseSession();


//-------------------------------------------------
// 3. Định nghĩa các Endpoints và Routes
//-------------------------------------------------

// Dòng này rất QUAN TRỌNG: Tự động tìm và map tất cả các API controller
// có attribute [ApiController] trong project, bao gồm cả các API trong Area.
app.MapControllers();

// Định nghĩa route cho khu vực (Area) Admin
// Pattern này sẽ khớp với các URL như /Admin, /Admin/Products, /Admin/Products/Edit/5
app.MapControllerRoute(
    name: "Admin",
    pattern: "{area:exists}/{controller=Dashboard}/{action=Index}/{id?}");

// Định nghĩa route mặc định cho các trang public của người dùng
// Sẽ khớp với các URL như /, /Home/Privacy, /Account/Login
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");
app.MapControllerRoute(
    name: "support",
    pattern: "Support/{action=Ask}/{id?}",
    defaults: new { controller = "SupportMvc" });
app.MapControllerRoute(
    name: "areas",
    pattern: "{area:exists}/{controller=Dashboard}/{action=Index}/{id?}");
app.MapControllerRoute(
    name: "support-mvc",
    pattern: "Support/{action=Ask}/{id?}",
    defaults: new { controller = "SupportMvc" });
app.MapControllerRoute(
    name: "areas",
    pattern: "{area:exists}/{controller=Dashboard}/{action=Index}/{id?}");
app.MapControllerRoute(
    name: "payment",
    pattern: "Payment/{action=PaymentCallback}/{id?}",
    defaults: new { controller = "Payment" });


//-------------------------------------------------
// 4. Chạy ứng dụng
//-------------------------------------------------

app.Run();