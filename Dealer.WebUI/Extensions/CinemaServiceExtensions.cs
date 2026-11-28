using Microsoft.Extensions.DependencyInjection;
using Dealer.Aplication.Interfaces;
using Dealer.Infrastructure.Services;

namespace Dealer.WebUI.Extensions
{
    // Registra los servicios del módulo de cine en el contenedor de inyección de dependencias
    public static class CinemaServiceExtensions
    {
        public static IServiceCollection AddCinemaModule(this IServiceCollection services)
        {
            services.AddScoped<ICinemaService, CinemaService>();
            services.AddScoped<ICinemaCatalogService, CinemaCatalogService>();

            return services;
        }
    }
}