using Auth.Domain.Users.Enums;
using Auth.Domain.Users.ValueObjects;
using Blocks.Domain.Enities;
using Microsoft.AspNetCore.Identity;

namespace Auth.Domain.Users;

public partial class User : IdentityUser<int>, IEntity
{
    public required string FirstName { get; init; }
    public required string LastName { get; init; }

    public string FullName => $"{FirstName} {LastName}";

    public required Gender Gender { get; set; }
    public HonorificTitle? Honorific { get; set; }

    public ProfessionalProfile? ProfessionalProfile { get; set; }

    public string? PictureUrl { get; set; } = null!;

    public DateTime RegistrationDate { get; set; } = DateTime.UtcNow;
    public DateTime LastLogin { get; set; }

    private List<UserRole> _userRoles = new();

    public IReadOnlyList<UserRole> UserRoles => _userRoles.AsReadOnly();

    private List<RefreshToken> _refreshTokens = new();

    public IReadOnlyList<RefreshToken> RefreshTokens => _refreshTokens.AsReadOnly();
}
