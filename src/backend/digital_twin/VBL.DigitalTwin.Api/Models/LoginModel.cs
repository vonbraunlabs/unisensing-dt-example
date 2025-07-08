using System.Text.Json.Serialization;

public class LoginModel
{
    [JsonPropertyName("username")]
    public string? UserName { get; set; }
    [JsonPropertyName("password")]
    public string? Password { get; set; }
}