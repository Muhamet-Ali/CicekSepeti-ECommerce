using CicekSepeti.Data;
using CicekSepeti.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// MVC
builder.Services.AddControllersWithViews();

// EF Core + Oracle
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseOracle(builder.Configuration.GetConnectionString("OracleConnection")));

// Session (sepet icin) + HttpContext erisimi
builder.Services.AddSession();
builder.Services.AddHttpContextAccessor();

// Repository + Service kayitlari
builder.Services.AddScoped<CicekSepeti.Interfaces.Repositories.ICategoryRepository, CicekSepeti.Repositories.CategoryRepository>();
builder.Services.AddScoped<CicekSepeti.Interfaces.Services.ICategoryService, CicekSepeti.Services.CategoryService>();
builder.Services.AddScoped<CicekSepeti.Interfaces.Repositories.IProductRepository, CicekSepeti.Repositories.ProductRepository>();
builder.Services.AddScoped<CicekSepeti.Interfaces.Services.IProductService, CicekSepeti.Services.ProductService>();
builder.Services.AddScoped<CicekSepeti.Interfaces.Repositories.IOrderRepository, CicekSepeti.Repositories.OrderRepository>();
builder.Services.AddScoped<CicekSepeti.Interfaces.Services.IOrderService, CicekSepeti.Services.OrderService>();
builder.Services.AddScoped<CicekSepeti.Interfaces.Services.IAccountService, CicekSepeti.Services.AccountService>();
builder.Services.AddScoped<CicekSepeti.Interfaces.Services.IUserAdminService, CicekSepeti.Services.UserAdminService>();
builder.Services.AddScoped<CicekSepeti.Interfaces.Repositories.ICouponRepository, CicekSepeti.Repositories.CouponRepository>();
builder.Services.AddScoped<CicekSepeti.Interfaces.Services.ICouponService, CicekSepeti.Services.CouponService>();
builder.Services.AddScoped<CicekSepeti.Interfaces.Services.ICartService, CicekSepeti.Services.CartService>();
builder.Services.AddScoped<CicekSepeti.Interfaces.Repositories.IFavoriteRepository, CicekSepeti.Repositories.FavoriteRepository>();
builder.Services.AddScoped<CicekSepeti.Interfaces.Services.IFavoriteService, CicekSepeti.Services.FavoriteService>();

// ASP.NET Core Identity (kullanici + rol yonetimi, Oracle uzerinde)
builder.Services.AddIdentity<ApplicationUser, IdentityRole>(options =>
    {
        // Okul projesi: sifre kurallari gevsek tutuldu
        options.Password.RequireDigit = false;
        options.Password.RequireUppercase = false;
        options.Password.RequireLowercase = false;
        options.Password.RequireNonAlphanumeric = false;
        options.Password.RequiredLength = 4;

        // Ayni email ile birden fazla kayit olmasin
        options.User.RequireUniqueEmail = true;

        // Email onayi olmadan giris yapilabilsin
        options.SignIn.RequireConfirmedAccount = false;
    })
    .AddEntityFrameworkStores<AppDbContext>()
    .AddDefaultTokenProviders();

// Identity cookie yollari (admin giris/cikis)
builder.Services.ConfigureApplicationCookie(options =>
{
    options.LoginPath = "/Account/Login";          // musteri girisi (varsayilan)
    options.LogoutPath = "/Account/Logout";
    options.AccessDeniedPath = "/Account/Login";
    options.ExpireTimeSpan = TimeSpan.FromHours(8);
    options.SlidingExpiration = true;
});

var app = builder.Build();

// Acilista Admin rolu + admin kullaniciyi olustur (seed)
using (var scope = app.Services.CreateScope())
{
    await CicekSepeti.Data.DbSeeder.SeedAdminAsync(scope.ServiceProvider);
    await CicekSepeti.Data.DbSeeder.SeedCouponsAsync(scope.ServiceProvider);
}

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseSession();
app.UseAuthentication();
app.UseAuthorization();

app.MapControllerRoute(
    name: "areas",
    pattern: "{area:exists}/{controller=Home}/{action=Index}/{id?}");

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
