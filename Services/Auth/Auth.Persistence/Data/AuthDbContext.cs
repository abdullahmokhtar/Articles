using Auth.Domain.Persons;
using Auth.Domain.Roles;
using Auth.Domain.Users;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace Auth.Persistence.Data;

public class AuthDbContext(DbContextOptions<AuthDbContext> options) : IdentityDbContext<User, Role, int>(options)
{
    public DbSet<Person> Persons { get; set; }
    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        builder.ApplyConfigurationsFromAssembly(typeof(AuthDbContext).Assembly);
    }
}
