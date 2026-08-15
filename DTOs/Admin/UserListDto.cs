namespace CicekSepeti.DTOs.Admin
{
    // Admin kullanici yonetimi listesi icin
    public class UserListDto
    {
        public string Id { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public bool IsAdmin { get; set; }
        public int OrderCount { get; set; }
    }
}
