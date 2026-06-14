using ABCPharmacy.Domain.Repositories;
using ABCPharmacy.Infrastructure.Persistence;
using ABCPharmacy.Infrastructure.Repositories;
using Microsoft.Extensions.DependencyInjection;

namespace ABCPharmacy.Infrastructure;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services)
    {
        services.AddSingleton<JsonFileStorage>();

        services.AddScoped<IMedicineRepository, MedicineRepository>();

        services.AddScoped<ISaleRepository, SaleRepository>();

        return services;
    }
}