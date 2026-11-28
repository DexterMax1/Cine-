using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Dealer.Aplication.DTOs;
using Dealer.Aplication.Interfaces;
using Dealer.Domain.Entity.Cine;
using Dealer.Infrastructure.Data;

namespace Dealer.Infrastructure.Services
{
    // Administra catálogos y entidades base del dominio de cine
    public class CinemaCatalogService : ICinemaCatalogService
    {
        private readonly AppDbContext _context;

        public CinemaCatalogService(AppDbContext context)
        {
            _context = context;
        }

        // --- CINES Y SALAS ---
        public async Task<Cinema> CreateCinemaAsync(CreateCinemaDto dto)
        {
            var cinema = new Cinema
            {
                Name = dto.Name,
                Street = dto.Street,
                Number = dto.Number,
                Phone = dto.Phone
            };

            _context.Cinemas.Add(cinema);
            await _context.SaveChangesAsync();
            return cinema;
        }

        public async Task<List<Cinema>> GetAllCinemasAsync()
        {
            return await _context.Cinemas
                .Where(c => !c.IsDeleted)
                .ToListAsync();
        }

        public async Task<RoomType> CreateRoomTypeAsync(CreateRoomTypeDto dto)
        {
            var roomType = new RoomType
            {
                Name = dto.Name,
                ExtraPrice = dto.ExtraPrice
            };

            _context.RoomTypes.Add(roomType);
            await _context.SaveChangesAsync();
            return roomType;
        }

        public async Task<List<RoomType>> GetAllRoomTypesAsync()
        {
            return await _context.RoomTypes
                .Where(rt => !rt.IsDeleted)
                .ToListAsync();
        }

        public async Task<Room> CreateRoomAsync(CreateRoomDto dto)
        {
            var room = new Room
            {
                CinemaId = dto.CinemaId,
                RoomTypeId = dto.RoomTypeId,
                Name = dto.Name,
                RoomNumber = dto.RoomNumber,
                Capacity = dto.Capacity
            };

            _context.Rooms.Add(room);
            await _context.SaveChangesAsync();
            return room;
        }

        public async Task<List<Room>> GetRoomsByCinemaAsync(Guid cinemaId)
        {
            return await _context.Rooms
                .Include(r => r.RoomType)
                .Where(r => r.CinemaId == cinemaId && !r.IsDeleted)
                .ToListAsync();
        }

        // --- CATÁLOGOS DE TANDA Y TIPO DE DÍA ---
        public async Task<List<ShowtimeSession>> GetAllSessionsAsync()
        {
            return await _context.ShowtimeSessions
                .Where(s => !s.IsDeleted)
                .ToListAsync();
        }

        public async Task<List<DayTypeEntity>> GetAllDayTypesAsync()
        {
            return await _context.DayTypes
                .Where(d => !d.IsDeleted)
                .ToListAsync();
        }

        // --- ACTORES Y PELÍCULAS ---
        public async Task<Actor> CreateActorAsync(CreateActorDto dto)
        {
            var actor = new Actor
            {
                Name = dto.Name,
                Nationality = dto.Nationality
            };

            _context.Actors.Add(actor);
            await _context.SaveChangesAsync();
            return actor;
        }

        public async Task<List<Actor>> GetAllActorsAsync()
        {
            return await _context.Actors
                .Where(a => !a.IsDeleted)
                .ToListAsync();
        }

        public async Task<Movie> CreateMovieAsync(CreateMovieDto dto)
        {
            var movie = new Movie
            {
                Name = dto.Title,
                Director = dto.Director,
                Genre = dto.Genre,
                Rating = dto.Classification,
                ReleaseDate = dto.ReleaseDate,
                IsPremiere = dto.IsPremiere,
                IsPopular = dto.IsPopular
            };

            foreach (var actorId in dto.ActorIds.Distinct())
            {
                movie.MovieActors.Add(new MovieActor
                {
                    ActorId = actorId,
                    Name = $"Relación {actorId}"
                });
            }

            _context.Movies.Add(movie);
            await _context.SaveChangesAsync();
            return movie;
        }

        public async Task<List<Movie>> GetAllMoviesAsync()
        {
            return await _context.Movies
                .Include(m => m.MovieActors)
                    .ThenInclude(ma => ma.Actor)
                .Where(m => !m.IsDeleted)
                .ToListAsync();
        }
    }
}