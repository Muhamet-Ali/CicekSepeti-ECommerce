using CicekSepeti.DTOs.Admin;

namespace CicekSepeti.Interfaces.Services
{
    // Admin tarafı kullanıcı yönetimi (listele / sil / tekil getir)
    public interface IUserAdminService
    {
        Task<List<UserListDto>> GetAllAsync();
        Task<UserListDto?> GetByIdAsync(string userId);

        // Başarılı (true, null); aksi halde (false, "mesaj")
        Task<(bool Success, string? ErrorMessage)> DeleteAsync(string userId);
    }
}
