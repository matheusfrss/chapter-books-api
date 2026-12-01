namespace Chapter.Domain;

public sealed class AppUser
{
    private AppUser() { }

    public AppUser(string email, string passwordHash, bool isAdmin = false)
    {
        Email = NormalizeEmail(email);
        PasswordHash = passwordHash;
        IsAdmin = isAdmin;
        CreatedAtUtc = DateTimeOffset.UtcNow;
    }

    public int Id { get; private set; }
    public string Email { get; private set; } = string.Empty;
    public string PasswordHash { get; private set; } = string.Empty;
    public bool IsAdmin { get; private set; }
    public DateTimeOffset CreatedAtUtc { get; private set; }

    public void SetPasswordHash(string passwordHash) => PasswordHash = passwordHash;

    public static string NormalizeEmail(string email) => email.Trim().ToLowerInvariant();
}
