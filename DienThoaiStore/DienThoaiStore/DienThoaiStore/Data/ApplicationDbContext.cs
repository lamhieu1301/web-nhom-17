using Microsoft.EntityFrameworkCore;
using DienThoaiStore.Models; // Đảm bảo namespace này đúng với project của bạn

namespace DienThoaiStore.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
        }

        // Khai báo các DbSet tương ứng với các bảng
        // Tên của DbSet (ví dụ: Roles) sẽ được dùng làm tên bảng trong DB theo mặc định
        public DbSet<Role> Roles { get; set; }
        public DbSet<User> Users { get; set; }
        public DbSet<Brand> Brands { get; set; }
        public DbSet<Category> Categories { get; set; }
        public DbSet<Product> Products { get; set; }
        public DbSet<ProductVariant> ProductVariants { get; set; }
        public DbSet<ProductImage> ProductImages { get; set; }
        public DbSet<Banner> Banners { get; set; }
        public DbSet<Payment> Payments { get; set; }
        public DbSet<Delivery> Deliveries { get; set; }
        public DbSet<Promotion> Promotions { get; set; }
        public DbSet<Order> Orders { get; set; }
        public DbSet<OrderDetail> OrderDetails { get; set; }
        public DbSet<CartItem> CartItems { get; set; }
        public DbSet<Comment> Comments { get; set; }
        public DbSet<Voucher> Vouchers { get; set; }
        public DbSet<UserVoucher> UserVouchers { get; set; }
        public DbSet<SupportQuestion> SupportQuestions { get; set; }
        // Ghi đè phương thức OnModelCreating để cấu hình nâng cao (Fluent API)
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Cấu hình các ràng buộc UNIQUE
            modelBuilder.Entity<Role>().HasIndex(r => r.RoleName).IsUnique();
            modelBuilder.Entity<User>().HasIndex(u => u.UserName).IsUnique();
            modelBuilder.Entity<User>().HasIndex(u => u.Email).IsUnique();
            modelBuilder.Entity<User>().HasIndex(u => u.Phone).IsUnique().HasFilter("[Phone] IS NOT NULL"); // Chỉ áp dụng unique cho các giá trị không null
            modelBuilder.Entity<Brand>().HasIndex(b => b.BrandName).IsUnique();
            modelBuilder.Entity<Category>().HasIndex(c => c.CategoryName).IsUnique();
            modelBuilder.Entity<Voucher>().HasIndex(v => v.Code).IsUnique();

            // Cấu hình ON DELETE CASCADE rõ ràng cho các mối quan hệ quan trọng
            // EF Core thường tự suy ra điều này, nhưng khai báo rõ ràng sẽ dễ đọc hơn
            modelBuilder.Entity<ProductVariant>()
                .HasOne(pv => pv.Product)
                .WithMany(p => p.ProductVariants)
                .HasForeignKey(pv => pv.ProductID)
                .OnDelete(DeleteBehavior.Cascade); // Khi xóa Product, các Variant liên quan cũng bị xóa

            modelBuilder.Entity<ProductImage>()
                .HasOne(pi => pi.Product)
                .WithMany(p => p.ProductImages)
                .HasForeignKey(pi => pi.ProductID)
                .OnDelete(DeleteBehavior.Cascade);

            // Cấu hình giá trị mặc định cho các cột ngày tháng bằng SQL function
            modelBuilder.Entity<User>().Property(u => u.CreatedAt).HasDefaultValueSql("GETDATE()");
            modelBuilder.Entity<Product>().Property(p => p.CreatedAt).HasDefaultValueSql("GETDATE()");
            modelBuilder.Entity<Order>().Property(o => o.OrderDate).HasDefaultValueSql("GETDATE()");
            modelBuilder.Entity<CartItem>().Property(ci => ci.AddedDate).HasDefaultValueSql("GETDATE()");
            modelBuilder.Entity<Comment>().Property(c => c.DateComment).HasDefaultValueSql("GETDATE()");

            // Thêm dữ liệu mẫu (Seed Data) cho các bảng cốt lõi
            // Dữ liệu này sẽ được thêm vào DB khi bạn chạy migration lần đầu
            modelBuilder.Entity<Role>().HasData(
                new Role { RoleID = 1, RoleName = "Admin" },
                new Role { RoleID = 2, RoleName = "Customer" }
            );

            modelBuilder.Entity<Payment>().HasData(
                new Payment { PaymentID = 1, PaymentName = "Thanh toán khi nhận hàng (COD)" },
                new Payment { PaymentID = 2, PaymentName = "Chuyển khoản ngân hàng" },
                new Payment { PaymentID = 3, PaymentName = "Thanh toán qua ví MoMo" }
            );

            modelBuilder.Entity<Delivery>().HasData(
                new Delivery { DeliveryID = 1, DeliveryName = "Giao hàng tiêu chuẩn", DeliveryCost = 30000 },
                new Delivery { DeliveryID = 2, DeliveryName = "Giao hàng nhanh", DeliveryCost = 50000 }
            );
        }
    }
}