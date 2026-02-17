using CandidatePlatform.Core.DTOs;

namespace CandidatePlatform.Core.Interfaces;

public interface IAuthRepository
{
    Task<UserRecord?> GetUserByEmailAsync(string email);
}

public class UserRecord
{
    public long UserId { get; set; }
    public long CustomerId { get; set; }
    public string UserName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string PasswordHash { get; set; } = string.Empty;
    public short RoleId { get; set; }
    public long AccountType { get; set; }
    public int Status { get; set; }
    public int IsCompletionTimeFlagEnabled { get; set; }
    public int IsWindowsViolationEnabled { get; set; }
}
