using System;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Dealer.Aplication.DTOs;
using Dealer.Aplication.Interfaces;

namespace Dealer.WebUI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    // Expone endpoints de cartelera/tarifas y de catálogos del cine
    public class CinemaController : ControllerBase
    {
        private readonly ICinemaService _cinemaService;
        private readonly ICinemaCatalogService _catalogService;

        public CinemaController(ICinemaService cinemaService, ICinemaCatalogService catalogService)
        {
            _cinemaService = cinemaService;
            _catalogService = catalogService;
        }

        // --- CARTELERA Y TARIFAS ---
        [HttpGet("showtimes")]
        public async Task<IActionResult> GetAllShowtimes() =>
            Ok(await _cinemaService.GetAllShowtimesAsync());

        [HttpGet("showtimes/movie/{title}")]
        public async Task<IActionResult> GetByMovieTitle(string title) =>
            Ok(await _cinemaService.GetByMovieTitleAsync(title));

        [HttpGet("showtimes/genre/{genre}")]
        public async Task<IActionResult> GetByGenre(string genre) =>
            Ok(await _cinemaService.GetByGenreAsync(genre));

        [HttpGet("showtimes/cinema/{cinemaName}")]
        public async Task<IActionResult> GetByCinemaName(string cinemaName) =>
            Ok(await _cinemaService.GetByCinemaNameAsync(cinemaName));

        [HttpGet("tariffs/{cinemaName}")]
        public async Task<IActionResult> GetTariffsByCinema(string cinemaName) =>
            Ok(await _cinemaService.GetTariffsByCinemaAsync(cinemaName));

        [HttpPost("tariffs")]
        public async Task<IActionResult> CreateTariff([FromBody] CreateTariffDto dto) =>
            Ok(await _cinemaService.CreateTariffAsync(dto));

        [HttpPost("showtimes")]
        public async Task<IActionResult> CreateShowtime([FromBody] CreateShowtimeDto dto) =>
            Ok(await _cinemaService.CreateShowtimeAsync(dto));

        // --- CATÁLOGOS Y ENTIDADES BASE ---
        [HttpGet("cinemas")]
        public async Task<IActionResult> GetAllCinemas() =>
            Ok(await _catalogService.GetAllCinemasAsync());

        [HttpPost("cinemas")]
        public async Task<IActionResult> CreateCinema([FromBody] CreateCinemaDto dto) =>
            Ok(await _catalogService.CreateCinemaAsync(dto));

        [HttpGet("room-types")]
        public async Task<IActionResult> GetAllRoomTypes() =>
            Ok(await _catalogService.GetAllRoomTypesAsync());

        [HttpPost("room-types")]
        public async Task<IActionResult> CreateRoomType([FromBody] CreateRoomTypeDto dto) =>
            Ok(await _catalogService.CreateRoomTypeAsync(dto));

        [HttpGet("cinemas/{cinemaId:guid}/rooms")]
        public async Task<IActionResult> GetRoomsByCinema(Guid cinemaId) =>
            Ok(await _catalogService.GetRoomsByCinemaAsync(cinemaId));

        [HttpPost("rooms")]
        public async Task<IActionResult> CreateRoom([FromBody] CreateRoomDto dto) =>
            Ok(await _catalogService.CreateRoomAsync(dto));

        [HttpGet("sessions")]
        public async Task<IActionResult> GetAllSessions() =>
            Ok(await _catalogService.GetAllSessionsAsync());

        [HttpGet("day-types")]
        public async Task<IActionResult> GetAllDayTypes() =>
            Ok(await _catalogService.GetAllDayTypesAsync());

        [HttpGet("actors")]
        public async Task<IActionResult> GetAllActors() =>
            Ok(await _catalogService.GetAllActorsAsync());

        [HttpPost("actors")]
        public async Task<IActionResult> CreateActor([FromBody] CreateActorDto dto) =>
            Ok(await _catalogService.CreateActorAsync(dto));

        [HttpGet("movies")]
        public async Task<IActionResult> GetAllMovies() =>
            Ok(await _catalogService.GetAllMoviesAsync());

        [HttpPost("movies")]
        public async Task<IActionResult> CreateMovie([FromBody] CreateMovieDto dto) =>
            Ok(await _catalogService.CreateMovieAsync(dto));
    }
}