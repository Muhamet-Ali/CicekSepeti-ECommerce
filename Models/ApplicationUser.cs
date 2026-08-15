using Microsoft.AspNetCore.Identity;

namespace CicekSepeti.Models
{
    /// <summary>
    /// ASP.NET Core Identity kullanicisi.
    /// Giris email VEYA telefon + sifre ile yapilir.
    /// IdentityUser zaten Email, PhoneNumber, UserName, PasswordHash alanlarini icerir.
    /// </summary>
    public class ApplicationUser : IdentityUser
    {
        public ICollection<Favorite> Favorites { get; set; } = new List<Favorite>();
    }
}
