using Chapter.Domain;

namespace Chapter.Application.Auth;

public sealed class AuthService(
    IUserRepository users,
    IPasswordService passwords,
    ITokenService tokens) : IAuthService
{
    public async Task<AuthResponse> RegisterAsync(RegisterRequest request, CancellationToken cancellationToken)
    {
        var email = AppUser.NormalizeEmail(request.Email);
        if (await users.GetByEmailAsync(email, cancellationToken) is not null)
            throw new DuplicateEmailException();

        var user = new AppUser(email, string.Empty);
        user.SetPasswordHash(passwords.Hash(user, request.Password));
        await users.AddAsync(user, cancellationToken);
        return tokens.CreateToken(new TokenUser(user.Id, user.Email, user.IsAdmin));
    }

    public async Task<AuthResponse?> LoginAsync(LoginRequest request, CancellationToken cancellationToken)
    {
        var email = AppUser.NormalizeEmail(request.Email);
        var user = await users.GetByEmailAsync(email, cancellationToken);
        if (user is null || !passwords.Verify(user, request.Password))
            return null;

        return tokens.CreateToken(new TokenUser(user.Id, user.Email, user.IsAdmin));
    }

    public async Task EnsureAdminAsync(string email, string password, CancellationToken cancellationToken)
    {
        if (password.Length is < 12 or > 128)
            throw new ArgumentException("The seeded administrator password must contain between 12 and 128 characters.");

        var normalizedEmail = AppUser.NormalizeEmail(email);
        if (await users.GetByEmailAsync(normalizedEmail, cancellationToken) is not null)
            return;

        var user = new AppUser(normalizedEmail, string.Empty, isAdmin: true);
        user.SetPasswordHash(passwords.Hash(user, password));
        await users.AddAsync(user, cancellationToken);
    }
}

public sealed class DuplicateEmailException() : Exception("An account with this email already exists.");
