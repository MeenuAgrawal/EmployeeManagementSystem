namespace UserService.Application.Responses;

public class LoginResponse
{
    public string Token { get; set; }
    public DateTime Expiration { get; set; }
    public string Email { get; set; }
    public List<string> Role { get; set; }
    public Guid UserId { get; set; }
    public string Name { get; set; }
    public bool Success { get; set; }
    public string Message { get; set; }
}
