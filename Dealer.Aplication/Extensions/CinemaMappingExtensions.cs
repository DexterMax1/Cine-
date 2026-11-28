using System.Collections.Generic;
using System.Linq;
using Dealer.Aplication.DTOs;
using Dealer.Domain.Entity.Cine;

namespace Dealer.Aplication.Extensions
{
    // Métodos de extensión reutilizables para proyectar tarifas y funciones a DTOs
    public static class CinemaMappingExtensions
    {
        public static TariffDto ToDto(this CinemaTariff tariff)
        {
            return new TariffDto(
                tariff.Name,
                tariff.DayType?.Name ?? string.Empty,
                tariff.ShowtimeSession?.Name,
                tariff.RoomType?.Name,
                tariff.Movie?.Name,
                tariff.IsPremiere,
                tariff.IsPopularMovie,
                tariff.Price
            );
        }

        public static ShowtimeDetailDto ToDetailDto(this MovieShowtime showtime, decimal estimatedPrice)
        {
            var actors = showtime.Movie?.MovieActors
                .Where(ma => !ma.IsDeleted && ma.Actor != null && !ma.Actor.IsDeleted)
                .Select(ma => ma.Actor!.Name)
                .Distinct()
                .ToList() ?? new List<string>();

            return new ShowtimeDetailDto(
                showtime.Cinema?.Name ?? string.Empty,
                showtime.Cinema?.Street ?? string.Empty,
                showtime.Cinema?.Number ?? string.Empty,
                showtime.Cinema?.Phone ?? string.Empty,
                showtime.Room?.RoomNumber ?? 0,
                showtime.Room?.RoomType?.Name ?? string.Empty,
                showtime.ShowtimeSession?.Name ?? string.Empty,
                showtime.DayType?.Name ?? string.Empty,
                showtime.ShowDate,
                showtime.Movie?.IsPremiere ?? false,
                showtime.Movie?.Name ?? string.Empty,
                showtime.Movie?.Director ?? string.Empty,
                showtime.Movie?.Genre ?? string.Empty,
                showtime.Movie?.Rating ?? string.Empty,
                showtime.Movie?.IsPopular ?? false,
                actors,
                showtime.Time,
                estimatedPrice
            );
        }
    }
}