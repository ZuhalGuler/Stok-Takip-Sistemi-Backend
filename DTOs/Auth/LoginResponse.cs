namespace StokTakibi.API.DTOs.Auth
{
    public class LoginResponse
    {
        public bool Success { get; set; }

        public string Message { get; set; } = string.Empty;

        public string Token { get; set; } = string.Empty;

        public string Username { get; set; } = string.Empty;

        public string FullName { get; set; } = string.Empty;

        public int CompanyId { get; set; }

        public int RoleId { get; set; }
    }
}