using Articles.Abstractions.Enums;
using Auth.Domain.Users;

namespace Auth.API.Features.Users.CreateUser;

public class CreateUserCommand : IUserCreationInfo
{
    public required string Email { get; init; }
    public required string FirstName { get; init; }
    public required string LastName { get; init; }

    public required Gender Gender { get; init; }

    public required Honorific? Honorific { get; init; }

    public required string? PhoneNumber { get; init; }
    public required string? PictureUrl { get; init; }
    public required string? CompanyName { get; init; }
    public required string? Position { get; init; }
    public required string? Affiliation { get; init; }
    public required IReadOnlyList<UserRoleDto> UserRoles { get; init; } = [];

    IReadOnlyList<IUserRole> IUserCreationInfo.UserRoles => UserRoles;
}



public record UserRoleDto(
    UserRoleType Type,
    DateTime? StartDate,
    DateTime? ExpiringDate) : IUserRole;

public record CreateUserResponse(
    string Email,
    int UserId,
    string Token);