using System.Text.Json.Serialization;

public class LoginResponse
{
    [JsonPropertyName("token")] // System.Text.Json
    public string? Token { get; set; }

    [JsonPropertyName("refreshToken")]
    public string? RefreshToken { get; set; }
}
