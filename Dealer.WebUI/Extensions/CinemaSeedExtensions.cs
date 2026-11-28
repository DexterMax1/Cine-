using System.Threading.Tasks;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;
using Dealer.Infrastructure.Data;

namespace Dealer.WebUI.Extensions
{
    // Ejecuta la inicialización de catálogos y datos base al arrancar la aplicación
    public static class CinemaSeedExtensions
    {
        public static async Task UseCinemaSeedAsync(this WebApplication app)
        {
            using var scope = app.Services.CreateScope();
            var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();

            await DbSeeder.SeedAsync(context);
        }
    }
}