using Chapter.Application.Auth;
using Chapter.Application.Books;
using Chapter.Infrastructure.Data;
using Chapter.Infrastructure.Security;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace Chapter.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddChapterInfrastructure(
        this IServiceCollection services,
        string connectionString)
    {
        services.AddDbContext<ChapterDbContext>(options => options.UseSqlServer(connectionString));
        services.AddScoped<IBookRepository, BookRepository>();
        services.AddScoped<IUserRepository, UserRepository>();
        services.AddScoped<IPasswordService, IdentityPasswordService>();
        return services;
    }
}
