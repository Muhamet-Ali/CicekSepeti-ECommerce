using CicekSepeti.DTOs.Account;
using CicekSepeti.Interfaces.Services;
using CicekSepeti.Models;
using Microsoft.AspNetCore.Identity;

namespace CicekSepeti.Services
{
    public class AccountService : IAccountService
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly SignInManager<ApplicationUser> _signInManager;

        public AccountService(
            UserManager<ApplicationUser> userManager,
            SignInManager<ApplicationUser> signInManager)
        {
            _userManager = userManager;
            _signInManager = signInManager;
        }

        public async Task<AuthResultDto> RegisterAsync(UserRegisterDto dto)
        {
            // Ayni e-posta ile kayit var mi?
            var existing = await _userManager.FindByEmailAsync(dto.Email);
            if (existing != null)
            {
                return AuthResultDto.Fail("Bu e-posta zaten kayitli.");
            }

            var user = new ApplicationUser
            {
                UserName = dto.Email,
                Email = dto.Email,
                EmailConfirmed = true // okul projesi: e-posta onayi yok
            };

            var result = await _userManager.CreateAsync(user, dto.Password);
            if (!result.Succeeded)
            {
                return AuthResultDto.Fail(result.Errors.Select(e => e.Description).ToArray());
            }

            // Kayittan sonra otomatik giris yap
            await _signInManager.SignInAsync(user, isPersistent: false);
            return AuthResultDto.Success();
        }

        public async Task<AuthResultDto> LoginAsync(UserLoginDto dto)
        {
            var user = await _userManager.FindByEmailAsync(dto.Email);
            if (user == null)
            {
                return AuthResultDto.Fail("E-posta veya sifre hatali.");
            }

            var result = await _signInManager.PasswordSignInAsync(
                user.UserName!, dto.Password, dto.RememberMe, lockoutOnFailure: false);

            if (!result.Succeeded)
            {
                return AuthResultDto.Fail("E-posta veya sifre hatali.");
            }

            return AuthResultDto.Success();
        }

        public async Task LogoutAsync()
        {
            await _signInManager.SignOutAsync();
        }
    }
}
