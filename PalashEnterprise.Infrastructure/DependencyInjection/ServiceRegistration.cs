using Microsoft.Extensions.DependencyInjection;
using PalashEnterprise.Application.Interfaces.Services.Common;
using PalashEnterprise.Infrastructure.FileStorage;

namespace PalashEnterprise.Infrastructure.DependencyInjection
{
    public static class ServiceRegistration
    {
        public static IServiceCollection AddInfrastructure(this IServiceCollection services)
        {
            services.AddScoped<IFileStorageService, FileStorageService>();
            return services;
        }
    }
}
