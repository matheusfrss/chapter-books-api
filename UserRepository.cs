using Chapter.Application.Auth;
using Chapter.Domain;
using Microsoft.EntityFrameworkCore;

namespace Chapter.Infrastructure.Data;

public sealed class UserRepository(ChapterDbContext db) : IUserRepository
{
    public Task<AppUser?> GetByEmailAsync(string email, CancellationToken cancellationToken) =>
        db.Users.SingleOrDefaultAsync(user => user.Email == email, cancellationToken);

    public async Task AddAsync(AppUser user, CancellationToken cancellationToken)
    {
        db.Users.Add(user);
        try
        {
            await db.SaveChangesAsync(cancellationToken);
        }
        catch (Exception exception) when (SqlServerConstraint.IsUniqueViolation(exception))
        {
            throw new DuplicateEmailException();
        }
    }
}
