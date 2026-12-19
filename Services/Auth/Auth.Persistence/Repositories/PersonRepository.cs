using Auth.Domain.Persons;
using Auth.Persistence.Data;
using Blocks.EntityFrameworkCore;
using System.Data.Entity;

namespace Auth.Persistence.Repositories;

public class PersonRepository(AuthDbContext context) : Repository<AuthDbContext, Person>(context)
{
    public async Task<Person?> GetByUserIdAsync(int userId, CancellationToken cancellationToken = default)
        => await Query().Include(e => e.User).SingleOrDefaultAsync(p => p.UserId == userId, cancellationToken);

    public async Task<Person?> GetByEmailAsync(string email, CancellationToken cancellationToken = default)
        => await Query().Include(e => e.User).SingleOrDefaultAsync(p => p.Email.NormailzedEmail == email.ToUpperInvariant(), cancellationToken);

    protected override IQueryable<Person> Query()
        => base.Query().Include(e => e.User);
}
