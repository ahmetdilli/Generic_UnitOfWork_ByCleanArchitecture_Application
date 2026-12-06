using GenericUnitOfWork.Application.Interfaces.Repositories;
using Infra.Persistence.Context;
using Infra.Persistence.Repositories;
using Infra.Persistence.UnitOfWorks;
using Microsoft.Extensions.DependencyInjection;

namespace Infra.Persistence.Extensions
{
    public static class AddPersistenceRegisteredExtension
    {
        public static IServiceCollection AddPersistenceRegistered(this IServiceCollection services)
        {
            services.AddScoped(typeof(IGenericRepository<>), typeof(GenericRepository<>));

            services.AddScoped<IUnitOfWork, UnitOfWork>();

            //services.AddScoped<IProductRepository, ProductRepository>();

            return services;
        }
    }
}
