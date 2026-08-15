using CicekSepeti.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace CicekSepeti.Data
{
    /// <summary>
    /// Uygulama acilisinda "Admin" rolunu ve varsayilan admin kullanicisini olusturur.
    /// Bilgiler appsettings.json -> AdminCredentials bolumunden okunur.
    /// </summary>
    //public static class DbSeeder
    //{
    //    public const string AdminRole = "Admin";

    //    public static async Task SeedAdminAsync(IServiceProvider services)
    //    {
    //        var roleManager = services.GetRequiredService<RoleManager<IdentityRole>>();
    //        var userManager = services.GetRequiredService<UserManager<ApplicationUser>>();
    //        var configuration = services.GetRequiredService<IConfiguration>();

    //        // 1) Admin rolu yoksa olustur
    //        if (!await roleManager.RoleExistsAsync(AdminRole))
    //        {
    //            await roleManager.CreateAsync(new IdentityRole(AdminRole));
    //        }

    //        // 2) Admin kullanici yoksa olustur
    //        var email = configuration["AdminCredentials:Email"] ?? "admin@ciceksepeti.com";
    //        var password = configuration["AdminCredentials:Password"] ?? "admin123";

    //        var adminUser = await userManager.FindByEmailAsync(email);
    //        if (adminUser == null)
    //        {
    //            adminUser = new ApplicationUser
    //            {
    //                UserName = email,
    //                Email = email,
    //                EmailConfirmed = true
    //            };

    //            var result = await userManager.CreateAsync(adminUser, password);
    //            if (result.Succeeded)
    //            {
    //                await userManager.AddToRoleAsync(adminUser, AdminRole);
    //            }
    //            else
    //            {
    //                var errors = string.Join("; ", result.Errors.Select(e => e.Description));
    //                throw new Exception($"Admin kullanici olusturulamadi: {errors}");
    //            }
    //        }
    //    }

    //    /// <summary>
    //    /// Test icin birkac ornek kupon ekler. Tablo zaten doluysa hicbir sey yapmaz (idempotent).
    //    /// </summary>
    //    public static async Task SeedCouponsAsync(IServiceProvider services)
    //    {
    //        var context = services.GetRequiredService<AppDbContext>();

    //        // Zaten kupon varsa tekrar ekleme (Oracle: AnyAsync yerine CountAsync)
    //        if (await context.Coupons.CountAsync() > 0)
    //            return;

    //        var coupons = new List<Coupon>
    //        {
    //            new Coupon
    //            {
    //                Code = "BAHAR20",
    //                DiscountPercentage = 20,
    //                StartDate = new DateTime(2026, 3, 1),
    //                EndDate = new DateTime(2026, 6, 30),
    //                IsActive = true
    //            },
    //            new Coupon
    //            {
    //                Code = "YENIUYE10",
    //                DiscountPercentage = 10,
    //                StartDate = new DateTime(2026, 1, 1),
    //                EndDate = new DateTime(2026, 12, 31),
    //                IsActive = true
    //            },
    //            new Coupon
    //            {
    //                Code = "SEVGILILER25",
    //                DiscountPercentage = 25,
    //                StartDate = new DateTime(2026, 2, 1),
    //                EndDate = new DateTime(2026, 2, 20),
    //                IsActive = true
    //            },
    //            new Coupon
    //            {
    //                Code = "KIS50",
    //                DiscountPercentage = 50,
    //                StartDate = new DateTime(2025, 12, 1),
    //                EndDate = new DateTime(2026, 2, 28),
    //                IsActive = false
    //            }
    //        };

    //        await context.Coupons.AddRangeAsync(coupons);
    //        await context.SaveChangesAsync();
    //    }
    //}

}
