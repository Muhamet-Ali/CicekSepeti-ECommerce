using CicekSepeti.DTOs.Account;

namespace CicekSepeti.Interfaces.Services
{
    /// <summary>
    /// Normal kullanıcı (müşteri) kayıt / giriş / çıkış işlemleri.
    /// Identity'nin UserManager/SignInManager'ını sarmalar.
    /// </summary>
    public interface IAccountService
    {
        Task<AuthResultDto> RegisterAsync(UserRegisterDto dto);
        Task<AuthResultDto> LoginAsync(UserLoginDto dto);
        Task LogoutAsync();
    }
}
