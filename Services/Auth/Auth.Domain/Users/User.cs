using Auth.Domain.Persons;
using Blocks.Domain.Enities;
using Microsoft.AspNetCore.Identity;

namespace Auth.Domain.Users;

public partial class User : IdentityUser<int>, IEntity
{
    public DateTime RegistrationDate { get; set; } = DateTime.UtcNow;
    public DateTime LastLogin { get; set; }

    public int PersonId { get; set; }
    public Person Person { get; set; } = default!;

    private List<UserRole> _userRoles = new();

    public IReadOnlyList<UserRole> UserRoles => _userRoles.AsReadOnly();

    private List<RefreshToken> _refreshTokens = new();

    public IReadOnlyList<RefreshToken> RefreshTokens => _refreshTokens.AsReadOnly();
}
