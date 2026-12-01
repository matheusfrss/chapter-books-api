using Chapter.Application.Auth;
using Chapter.Application.Books;
using Microsoft.Extensions.DependencyInjection;

namespace Chapter.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddChapterApplication(this IServiceCollection services)
    {
        services.AddScoped<IBookService, BookService>();
        services.AddScoped<IAuthService, AuthService>();
        return services;
    }
}
