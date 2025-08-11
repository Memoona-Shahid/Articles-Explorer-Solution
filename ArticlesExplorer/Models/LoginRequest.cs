namespace ArticlesExplorer.Models
{
    public class LoginRequest
    {
        public string? Username { get; set; }
        public string? PasswordHash { get; set; }
        public string? Token { get; set; }
    }
}
