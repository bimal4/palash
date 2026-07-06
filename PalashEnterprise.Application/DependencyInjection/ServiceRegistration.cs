using Microsoft.Extensions.DependencyInjection;
using PalashEnterprise.Application.Interfaces.Services.Product;
using PalashEnterprise.Application.Interfaces.Services.Supplier;
using PalashEnterprise.Application.Interfaces.Services.User;
using PalashEnterprise.Application.Services.Product;
using PalashEnterprise.Application.Services.Supplier;
using PalashEnterprise.Application.Services.User;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PalashEnterprise.Application.DependencyInjection
{
    public static class ServiceRegistration
    {
        public static IServiceCollection AddApplication(this IServiceCollection services)
        {
            services.AddScoped<IUserService, UserService>();
            services.AddScoped<ICategory, CategoryService>();
            services.AddScoped<ISupplierService, SupplierService>();
            return services;
        }
    }
}
