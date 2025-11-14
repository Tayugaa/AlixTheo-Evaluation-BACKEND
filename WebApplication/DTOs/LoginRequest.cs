namespace WebApplication.DTOs;

public class LoginRequest
{
    public string Nom { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
}