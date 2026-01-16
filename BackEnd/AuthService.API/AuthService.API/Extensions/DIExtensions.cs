using AuthService.Domain.Auth.Application.Services;
using AuthService.Domain.Auth.Infrastructure.Security;

namespace AuthService.API.Extensions
{
    public static class DIExtensions
    {
        public static IServiceCollection Addconfigurations( this IServiceCollection services)
        {
            services.AddTransient<IJwtTokenService, JwtTokenService>();
            return services;
        }
    }
}
