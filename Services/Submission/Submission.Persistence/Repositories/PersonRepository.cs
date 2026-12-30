using Microsoft.EntityFrameworkCore;
using Submission.Domain.Entities;
using Submission.Persistence.Data;

namespace Submission.Persistence.Repositories;

public class PersonRepository(SubmissionDbContext dbContext) : Repository<Person>(dbContext)
{
    public async Task<Person?> GetByUserIdAsync(int userId, CancellationToken cancellationToken)
        => await Entity.SingleOrDefaultAsync(p => p.UserId == userId, cancellationToken);
}
