using Chapter.Application.Auth;
using Chapter.Domain;
using Microsoft.AspNetCore.Identity;

namespace Chapter.Infrastructure.Security;

public sealed class IdentityPasswordService : IPasswordService
{
    private readonly PasswordHasher<AppUser> hasher = new();

    public string Hash(AppUser user, string password) =>
        hasher.HashPassword(user, password);

    public bool Verify(AppUser user, string password) =>
        hasher.VerifyHashedPassword(user, user.PasswordHash, password) is
            PasswordVerificationResult.Success or PasswordVerificationResult.SuccessRehashNeeded;
}
