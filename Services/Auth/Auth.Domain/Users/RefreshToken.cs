namespace Auth.Domain.Users;

public class RefreshToken
{
    public int UserId { get; set; }
    public required string Token { get; init; }
    public DateTime CreatedOn { get; init; }
    public required string CreatedByIp { get; init; }
    public DateTime ExpiresOn { get; init; }
    public DateTime? RevokedOn { get; set; }
}
