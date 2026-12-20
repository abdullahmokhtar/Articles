using Articles.Abstractions.Enums;
using Auth.Domain.Persons;
using Auth.Domain.Users;
using Auth.Domain.Users.Events;
using Auth.Persistence.Data;
using Auth.Persistence.Repositories;
using Blocks.Exceptions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;

namespace Auth.API.Features.Users.CreateUser;

[Authorize(Roles = Role.USERADMIN)]
[HttpPost("users")]
public class CreateUserEndpoint(PersonRepository personRepository, AuthDbContext dbContext, UserManager<User> userManager) : Endpoint<CreateUserCommand, CreateUserResponse>
{
    public override async Task HandleAsync(CreateUserCommand req, CancellationToken ct)
    {
        var person = await personRepository.GetByEmailAsync(req.Email, ct);
        if(person?.User is not null)
            throw new BadRequestException($"User with email {req.Email} already exists.");

        await using var transaction = await dbContext.Database.BeginTransactionAsync(ct);

        if (person is null)
            person = await CreatePersonAsync(req, ct);

        var user = Domain.Users.User.Create(req);

        var result = await userManager.CreateAsync(user);

        if (!result.Succeeded)
        {
            var errorMessage = string.Join(" | ", result.Errors.Select(e => $"{e.Code}: {e.Description}"));
            throw new BadRequestException($"Unable to create user: {errorMessage}");
        }

        person.AssignUser(user);

        var resetPasswordToken = await userManager.GeneratePasswordResetTokenAsync(user);

        await personRepository.SaveChangesAsync(ct);

        await PublishAsync(new UserCreated(user, resetPasswordToken));

        await Send.OkAsync(new CreateUserResponse(user.Email, user.Id, resetPasswordToken));
    }

    private async Task<Person> CreatePersonAsync(CreateUserCommand req, CancellationToken ct)
    {
        var person = Person.Create(req);
        await personRepository.AddAsync(person);
        await personRepository.SaveChangesAsync(ct);
        return person;
    }
}
