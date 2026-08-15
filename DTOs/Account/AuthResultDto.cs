namespace CicekSepeti.DTOs.Account
{
    /// <summary>
    /// Kayit / giris islemlerinin sonucunu tasir.
    /// Controller yazildiginda ModelState'e doldurmak icin kullanilir.
    /// </summary>
    public class AuthResultDto
    {
        public bool Succeeded { get; set; }
        public List<string> Errors { get; set; } = new();

        public static AuthResultDto Success() => new() { Succeeded = true };

        public static AuthResultDto Fail(params string[] errors) =>
            new() { Succeeded = false, Errors = errors.ToList() };
    }
}
