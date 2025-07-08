public class AuthenticatedResponse
{
    public AuthenticatedResponse(string tokenString)
    {
        Token = tokenString;
    }

    public string? Token { get; set; }
}