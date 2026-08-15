using CicekSepeti.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace CicekSepeti.Data
{
    // IdentityDbContext: AspNetUsers, AspNetRoles, AspNetUserRoles ... tablolarini otomatik ekler
    public class AppDbContext : IdentityDbContext<ApplicationUser>
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<Category> Categories => Set<Category>();
        public DbSet<Product> Products => Set<Product>();
        public DbSet<Order> Orders => Set<Order>();
        public DbSet<OrderItem> OrderItems => Set<OrderItem>();
        public DbSet<Coupon> Coupons => Set<Coupon>();
        public DbSet<CouponProduct> CouponProducts => Set<CouponProduct>();
        public DbSet<Favorite> Favorites => Set<Favorite>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Identity tablolarinin (AspNetUsers vb.) yapilandirmasi burada uygulanir
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Category>(entity =>
            {
                entity.Property(c => c.Name).IsRequired().HasMaxLength(150);
                entity.Property(c => c.Slug).IsRequired().HasMaxLength(150);
                entity.Property(c => c.IsActive).HasConversion<int>().HasColumnType("NUMBER(1)");
                entity.HasIndex(c => c.Slug).IsUnique();
            });

            modelBuilder.Entity<Product>(entity =>
            {
                entity.Property(p => p.Name).IsRequired().HasMaxLength(200);
                entity.Property(p => p.Description).HasMaxLength(2000);
                entity.Property(p => p.ImageUrl).HasMaxLength(500);
                entity.Property(p => p.Price).HasPrecision(18, 2);
                entity.Property(p => p.IsActive).HasConversion<int>().HasColumnType("NUMBER(1)");

                entity.HasOne(p => p.Category)
                      .WithMany(c => c.Products)
                      .HasForeignKey(p => p.CategoryId)
                      .OnDelete(DeleteBehavior.Restrict);
            });

            modelBuilder.Entity<Order>(entity =>
            {
                entity.Property(o => o.CustomerName).IsRequired().HasMaxLength(150);
                entity.Property(o => o.CustomerPhone).IsRequired().HasMaxLength(20);
                entity.Property(o => o.ShippingAddress).IsRequired().HasMaxLength(500);
                entity.Property(o => o.TotalPrice).HasPrecision(18, 2);
                entity.Property(o => o.Status).HasConversion<int>();

                // Siparisi veren kullanici (nullable FK -> AspNetUsers).
                // Kullanici silinince siparisler kalir, UserId null olur (SetNull).
                entity.HasOne(o => o.User)
                      .WithMany()
                      .HasForeignKey(o => o.UserId)
                      .OnDelete(DeleteBehavior.SetNull);
            });

            modelBuilder.Entity<Coupon>(entity =>
            {
                entity.Property(c => c.Code).IsRequired().HasMaxLength(50);
                entity.Property(c => c.IsActive).HasConversion<int>().HasColumnType("NUMBER(1)");

                // Kupon kodu benzersiz olmali (UNIQUE)
                entity.HasIndex(c => c.Code).IsUnique();

                // CHECK: indirim yuzdesi 1 ile 100 arasi olmali
                entity.ToTable(t => t.HasCheckConstraint(
                    "CK_Coupon_DiscountPercentage",
                    "\"DiscountPercentage\" BETWEEN 1 AND 100"));
            });

            modelBuilder.Entity<CouponProduct>(entity =>
            {
                // Birlesik PK: (CouponId, ProductId)
                entity.HasKey(cp => new { cp.CouponId, cp.ProductId });

                entity.HasOne(cp => cp.Coupon)
                      .WithMany(c => c.CouponProducts)
                      .HasForeignKey(cp => cp.CouponId)
                      .OnDelete(DeleteBehavior.Cascade);   // kupon silinince baglar silinir

                entity.HasOne(cp => cp.Product)
                      .WithMany(p => p.CouponProducts)
                      .HasForeignKey(cp => cp.ProductId)
                      .OnDelete(DeleteBehavior.Cascade);   // urun silinince baglar silinir
            });

            modelBuilder.Entity<Favorite>(entity =>
            {
                entity.Property(f => f.UserId).IsRequired().HasMaxLength(256);
                entity.HasIndex(f => new { f.UserId, f.ProductId }).IsUnique();

                entity.HasOne(f => f.User)
                      .WithMany(u => u.Favorites)
                      .HasForeignKey(f => f.UserId)
                      .OnDelete(DeleteBehavior.Cascade);

                entity.HasOne(f => f.Product)
                      .WithMany(p => p.Favorites)
                      .HasForeignKey(f => f.ProductId)
                      .OnDelete(DeleteBehavior.Cascade);
            });

            modelBuilder.Entity<OrderItem>(entity =>
            {
                entity.Property(oi => oi.UnitPrice).HasPrecision(18, 2);

                entity.HasOne(oi => oi.Order)
                      .WithMany(o => o.OrderItems)
                      .HasForeignKey(oi => oi.OrderId)
                      .OnDelete(DeleteBehavior.Cascade);

                entity.HasOne(oi => oi.Product)
                      .WithMany()
                      .HasForeignKey(oi => oi.ProductId)
                      .OnDelete(DeleteBehavior.Restrict);
            });

            // Oracle uyumu - tum tablolara (ozellikle Identity'nin AspNet* tablolari) uygulanir:
            foreach (var entityType in modelBuilder.Model.GetEntityTypes())
            {
                foreach (var property in entityType.GetProperties())
                {
                    // 1) Sinirsiz (nvarchar(max)) string Oracle'da desteklenmez ->
                    //    uzunluk verilmemis string kolonlara (PasswordHash, SecurityStamp, Id...) 256 siniri.
                    if (property.ClrType == typeof(string) && property.GetMaxLength() == null)
                    {
                        property.SetMaxLength(256);
                    }

                    // 2) Oracle tablo kolonunda BOOLEAN datatype yoktur (ORA-00902) ->
                    //    tum bool kolonlari NUMBER(1)'e cevir (Identity'nin EmailConfirmed vb. dahil).
                    if (property.ClrType == typeof(bool))
                    {
                        property.SetValueConverter(
                            new Microsoft.EntityFrameworkCore.Storage.ValueConversion.BoolToZeroOneConverter<int>());
                        property.SetColumnType("NUMBER(1)");
                    }
                }
            }
        }
    }
}
