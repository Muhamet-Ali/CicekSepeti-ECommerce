# CicekSepeti — CLAUDE.md

Her oturumda önce bu dosyayı oku. Varsayım yapma, emin olmadığın her büyük adımda kullanıcıya sor.

---

## Proje Özeti

- **Ad:** CicekSepeti
- **Tür:** ASP.NET Core MVC e-ticaret sitesi (çiçek satış platformu)
- **Ders:** İleri Veritabanı (okul projesi)
- **Dil:** Arayüz ve mesajlar Türkçe, kod (değişken/metod/sınıf) İngilizce

---

## Teknoloji Yığını

| Katman | Teknoloji |
|---|---|
| Framework | ASP.NET Core MVC (.NET 8) |
| ORM | Entity Framework Core — Code First |
| Veritabanı | Oracle XE (lokal) |
| Oracle Provider | `Oracle.EntityFrameworkCore` |
| Auth | **ASP.NET Core Identity** — Admin girişi + kullanıcı kayıt/giriş. Sipariş yine misafir olarak da verilebilir. |
| UI | Tailwind CSS |
| View Engine | Razor Views (.cshtml, server-side) |
| Validation | Data Annotations (Required, StringLength, Phone vb.) |
| Naming | İngilizce (PascalCase sınıf/metod, camelCase değişken) |

---

## Klasör Yapısı

```
CicekSepeti/
├── Areas/
│   └── Admin/
│       ├── Controllers/
│       └── Views/
├── Controllers/
├── DTOs/
│   ├── Category/
│   ├── Order/
│   └── Product/
├── Interfaces/
│   ├── Repositories/
│   └── Services/
├── Models/
├── Repositories/        ← IRepository implementasyonları
├── Services/            ← IService implementasyonları
├── Views/
└── wwwroot/
    └── uploads/
        └── products/    ← ürün görselleri buraya kaydedilir
```

---

## Mimari

```
Controller → IService → IRepository → DbContext → Oracle XE
```

| Katman | Sorumluluk |
|---|---|
| Controller | İsteği al, servisi çağır, view'a DTO gönder. İş mantığı yazma. |
| Service | İş kuralları burada. Repository'yi çağırır, DTO dönüşümü yapar. |
| Repository | Sadece DB CRUD. EF Core sorguları burada. |
| DTO | Entity doğrudan view'a gitmez, her zaman DTO kullan. |
| Model | EF Core entity. Sadece veritabanı yapısını temsil eder. |

---

## Modüller ve Entity'ler

### Product
```csharp
public class Product
{
    public int Id { get; set; }
    public string Name { get; set; }
    public string Description { get; set; }
    public decimal Price { get; set; }
    public int Stock { get; set; }
    public string ImageUrl { get; set; }  // /uploads/products/guid.jpg
    public bool IsActive { get; set; }
    public DateTime CreatedAt { get; set; }
    public int CategoryId { get; set; }
    public Category Category { get; set; }
}
```

### Category
```csharp
public class Category
{
    public int Id { get; set; }
    public string Name { get; set; }
    public string Slug { get; set; }
    public bool IsActive { get; set; }
    public ICollection<Product> Products { get; set; }
}
```

### Order — üyeye bağlı veya misafir
Sipariş bir kullanıcıya (`UserId`) bağlanabilir; misafir siparişte `UserId` null kalır.
Görüntülemede üye email'i gösterilir (misafirde "Misafir"). Kullanıcı silinince
siparişler korunur, FK `SET NULL` ile `UserId` boşalır.
```csharp
public class Order
{
    public int Id { get; set; }
    public string CustomerName { get; set; }   // Ad (zorunlu)
    public string CustomerPhone { get; set; }  // Telefon (zorunlu)
    public string ShippingAddress { get; set; }// Adres (zorunlu)
    public DateTime OrderDate { get; set; }
    public decimal TotalPrice { get; set; }
    public OrderStatus Status { get; set; }
    public string? UserId { get; set; }            // AspNetUsers.Id (nullable FK)
    public ApplicationUser? User { get; set; }
    public ICollection<OrderItem> OrderItems { get; set; }
}
```

### OrderItem
```csharp
public class OrderItem
{
    public int Id { get; set; }
    public int OrderId { get; set; }
    public Order Order { get; set; }
    public int ProductId { get; set; }
    public Product Product { get; set; }
    public int Quantity { get; set; }
    public decimal UnitPrice { get; set; }
}
```

### OrderStatus (Enum)
```csharp
public enum OrderStatus
{
    Beklemede,
    Hazirlaniyor,
    Kargoda,
    Teslim Edildi,
    Iptal
}
```

### Cart — session tabanlı (DB'ye kaydedilmez)
Sepet Oracle'a yazılmaz, kullanıcı session'ında tutulur.
```csharp
public class CartItem  // session'da saklanır
{
    public int ProductId { get; set; }
    public string ProductName { get; set; }
    public decimal UnitPrice { get; set; }
    public int Quantity { get; set; }
    public string ImageUrl { get; set; }
}
```

---

## DTO Kuralları

Her entity için 4 DTO:

| DTO | Kullanım |
|---|---|
| `XxxListDto` | Listeleme sayfası (hafif) |
| `XxxDetailDto` | Tek kayıt detayı |
| `XxxCreateDto` | Form POST — Id yok |
| `XxxUpdateDto` | Güncelleme — Id var |

Sipariş oluştururken kullanılacak DTO:
```csharp
public class OrderCreateDto
{
    [Required(ErrorMessage = "Ad zorunludur")]
    public string CustomerName { get; set; }

    [Required(ErrorMessage = "Telefon zorunludur")]
    [Phone(ErrorMessage = "Geçerli bir telefon giriniz")]
    public string CustomerPhone { get; set; }

    [Required(ErrorMessage = "Adres zorunludur")]
    public string ShippingAddress { get; set; }

    public List<CartItem> CartItems { get; set; }
}
```

---

## Interface Kuralları

```csharp
// Interfaces/Repositories/IProductRepository.cs
public interface IProductRepository
{
    Task<List<Product>> GetAllAsync();
    Task<Product?> GetByIdAsync(int id);
    Task<List<Product>> GetByCategoryAsync(int categoryId);
    Task AddAsync(Product product);
    Task UpdateAsync(Product product);
    Task DeleteAsync(int id);
}

// Interfaces/Services/IProductService.cs
public interface IProductService
{
    Task<List<ProductListDto>> GetAllProductsAsync();
    Task<ProductDetailDto?> GetProductByIdAsync(int id);
    Task<List<ProductListDto>> GetProductsByCategoryAsync(int categoryId);
    Task CreateProductAsync(ProductCreateDto dto);
    Task UpdateProductAsync(ProductUpdateDto dto);
    Task DeleteProductAsync(int id);
}
```

---

## Görsel Yükleme

- DTO'da `IFormFile? ImageFile` kullanılır
- Dosya işlemi **Service** katmanında yapılır, Controller'da değil
- Kaydedilir: `wwwroot/uploads/products/{Guid}.{ext}`

```csharp
private async Task<string> SaveImageAsync(IFormFile file)
{
    var path = Path.Combine(_env.WebRootPath, "uploads", "products");
    Directory.CreateDirectory(path);
    var fileName = $"{Guid.NewGuid()}{Path.GetExtension(file.FileName)}";
    using var stream = new FileStream(Path.Combine(path, fileName), FileMode.Create);
    await file.CopyToAsync(stream);
    return $"/uploads/products/{fileName}";
}
```

---

## Admin Paneli

- Tek rol: `Admin`
- Tüm admin controller'larına ekle:
```csharp
[Area("Admin")]
[Authorize(Roles = "Admin")]
public class ProductController : Controller { }
```
- Ayrı layout: `Areas/Admin/Views/Shared/_AdminLayout.cshtml`
- **Auth: ASP.NET Core Identity** (`ApplicationUser : IdentityUser`, `IdentityRole`)
  - Giriş **e-posta + şifre** ile (`SignInManager.PasswordSignInAsync`)
  - Admin kullanıcı + `Admin` rolü açılışta `Data/DbSeeder` ile seed edilir (`appsettings → AdminCredentials`)
  - Varsayılan admin: `admin@ciceksepeti.com / admin123`
  - Oracle uyumu: `AppDbContext.OnModelCreating`'de tüm `bool` kolonlar `NUMBER(1)`'e, sınırsız string'ler 256'ya sabitlenir
  - Kullanıcı (müşteri) kayıt/giriş/çıkış: `IAccountService` / `AccountService`
  - **Kullanıcı yönetimi (admin):** `IUserAdminService` / `UserAdminService` + `Admin/UserController`
    - Kullanıcıları listele, sil (Admin rolündeki silinemez), kullanıcının siparişlerini gör
  - **Müşteri "Siparişlerim":** `Controllers/OrderController` (`[Authorize]`, sahiplik kontrolü)
  - `LoginPath = /Account/Login` (müşteri girişi varsayılan); admin girişi `/Admin/Account/Login`

---

## Oracle Notları

- `nvarchar(max)` Oracle'da desteklenmez → migration'da string kolonlara explicit uzunluk ver
- Bağlantı string'i:
```json
"ConnectionStrings": {
  "OracleConnection": "User Id=ciceksepeti;Password=sifre;Data Source=localhost:1521/XEPDB1;"
}
```
- Migration komutları:
```bash
dotnet ef migrations add InitialCreate
dotnet ef database update
```

---

## Program.cs — DI Kayıtları

```csharp
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseOracle(builder.Configuration.GetConnectionString("OracleConnection")));

// Session (sepet için)
builder.Services.AddSession();
builder.Services.AddHttpContextAccessor();

// Her interface/implementasyon çifti buraya
builder.Services.AddScoped<IProductRepository, ProductRepository>();
builder.Services.AddScoped<IProductService, ProductService>();
builder.Services.AddScoped<ICategoryRepository, CategoryRepository>();
builder.Services.AddScoped<ICategoryService, CategoryService>();
builder.Services.AddScoped<IOrderRepository, OrderRepository>();
builder.Services.AddScoped<IOrderService, OrderService>();

// ...
app.UseSession(); // middleware'e de ekle
```

---

## Kodlama Kuralları

1. Tüm servis ve repository metodları `async Task<T>` döndürür
2. Entity doğrudan view'a gitmez — her zaman DTO kullan
3. İş mantığı Controller'da olmaz — Service katmanına taşı
4. Validation DTO sınıflarında Data Annotations ile yapılır
5. Arayüzdeki tüm yazılar, mesajlar, etiketler Türkçe olacak
6. Emin olmadığın büyük adımlarda kullanıcıya sor, varsayım yapma

---

## Yeni Entity Eklerken Sıra

```
1. Models/          → Entity sınıfı
2. DTOs/            → ListDto, DetailDto, CreateDto, UpdateDto
3. Interfaces/Repositories/ → IXxxRepository
4. Interfaces/Services/     → IXxxService
5. Repositories/    → XxxRepository : IXxxRepository
6. Services/        → XxxService : IXxxService
7. Controllers/     → XxxController
8. Views/Xxx/       → Index, Detail, Create, Edit
9. Program.cs       → DI kaydı ekle
```

---

## TODO

- [ ] Models yazılacak (Product, Category, Order, OrderItem)
- [ ] AppDbContext oluşturulacak
- [ ] Migration çalıştırılacak
- [ ] Repository implementasyonları yazılacak
- [ ] Service implementasyonları yazılacak
- [ ] Session tabanlı sepet kurulacak
- [ ] Admin girişi (cookie auth) kurulacak
- [ ] Tailwind CSS eklenecek (CDN)
- [ ] Görsel yükleme test edilecek



---

## Oracle Veritabanı Gereksinimleri (Ödev Zorunlulukları)

### Constraint'ler
- Her tabloda PRIMARY KEY
- Foreign Key: OrderItem→Order, OrderItem→Product, Product→Category
- Unique Key: `Products.Name` unique olmalı
- Check Constraint:
  - `Product.Price > 0`
  - `Product.Stock >= 0`
  - `Order.Status IN ('Beklemede','Hazirlaniyor','Kargoda','TeslimEdildi','Iptal')`

### Sequence + Trigger (ID otomatik artsın)
Her tablo için ayrı sequence ve before insert trigger:
- `SEQ_PRODUCT_ID` + `TRG_PRODUCT_ID`
- `SEQ_CATEGORY_ID` + `TRG_CATEGORY_ID`
- `SEQ_ORDER_ID` + `TRG_ORDER_ID`
- `SEQ_ORDERITEM_ID` + `TRG_ORDERITEM_ID`

### Prosedürler (min. 3, en az 1 ref cursor)
- `SP_SIPARIS_EKLE(p_ad, p_telefon, p_adres)` — yeni sipariş oluştur
- `SP_URUN_LISTELE(p_cursor OUT SYS_REFCURSOR)` — ref cursor ile ürün listele
- `SP_STOK_GUNCELLE(p_urun_id, p_miktar)` — stok güncelle

### Fonksiyonlar (min. 3)
- `FN_GUNLUK_CIRO(p_tarih DATE) RETURN NUMBER`
- `FN_KATEGORI_URUN_SAYISI(p_kategori_id NUMBER) RETURN NUMBER`
- `FN_SIPARIS_TUTARI(p_siparis_id NUMBER) RETURN NUMBER`

### Trigger'lar (min. 3)
- `TRG_STOK_DUSU` — OrderItem eklendikçe Product.Stock azalt
- `TRG_SIPARIS_LOG` — Sipariş durumu değişince SiparisLog tablosuna yaz
- `TRG_FIYAT_KONTROL` — Product fiyatı 0'ın altına düşmesin

### View'lar (min. 3)
- `VW_URUNLER` — Products + Categories JOIN (kategori adı görünsün)
- `VW_SIPARISLER` — Orders + OrderItems + Products (okunabilir sipariş detayı)
- `VW_GUNLUK_OZET` — Tarihe göre sipariş sayısı ve toplam ciro

### Log Tablosu (trigger için gerekli)
- `SiparisLog(Id, OrderId, EskiDurum, YeniDurum, DegisimTarihi)`