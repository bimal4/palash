using Microsoft.Extensions.DependencyInjection;
using PalashEnterprise.Application.Interfaces.Repositories.Product;
using PalashEnterprise.Application.Interfaces.Repositories.Supplier;
using PalashEnterprise.Application.Interfaces.Repositories.User;
using PalashEnterprise.Persistence.Context;
using PalashEnterprise.Persistence.Dapper;
using PalashEnterprise.Persistence.Repositories;
using PalashEnterprise.Persistence.Repositories.Product;
using PalashEnterprise.Persistence.Repositories.Supplier;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace PalashEnterprise.Persistence.DependencyInjection
{
    public static class ServiceRegistration
    {
        public static IServiceCollection AddPersistence(this IServiceCollection services)
        {
            services.AddScoped<DbContext>();

            services.AddScoped<IDapperHelper, DapperHelper>();

            services.AddScoped<IUserRepository, UserRepository>();
            services.AddScoped<ICategoryRepository, CategoryRepository>();
            services.AddScoped<ISupplierRepository, SupplierRepository>();
            return services;
        }
    }
}
