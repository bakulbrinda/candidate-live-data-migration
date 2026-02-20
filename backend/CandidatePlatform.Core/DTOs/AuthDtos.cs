namespace CandidatePlatform.Core.DTOs;

public class LoginRequestDto
{
    public string Email { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
}

public class LoginResponseDto
{
    public string Token { get; set; } = string.Empty;
    public long UserId { get; set; }
    public string UserName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public long CustomerId { get; set; }
    public long AccountType { get; set; }
    public int IsCompletionTimeFlagEnabled { get; set; }
    public int IsWindowsViolationEnabled { get; set; }
    public DateTime ExpiresAt { get; set; }
}
