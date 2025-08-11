namespace ArticlesExplorer.Models
{
    public class SignUp
    {
    public string? Username { get; set; }
        public string? PasswordHash { get; set; }
        public string? token { get; set; } = string.Empty;
    }
}
