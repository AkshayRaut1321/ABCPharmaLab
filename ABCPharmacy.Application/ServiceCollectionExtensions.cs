using ABCPharmacy.Application.Interfaces;
using ABCPharmacy.Application.Services;
using Microsoft.Extensions.DependencyInjection;

namespace ABCPharmacy.Application;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddScoped<IMedicineService, MedicineService>();

        services.AddScoped<ISaleService, SaleService>();

        return services;
    }
}