using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CineReserve.Application.DTOs.Movie;
using CineReserve.Application.Interfaces;
using CineReserve.Domain.Entities;
using CineReserve.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace CineReserve.Infrastructure.Services;

public class MovieService : IMovieService
{
    private readonly AppDbContext _context;

    public MovieService(AppDbContext context)
    {
        _context = context;
    }

    public async Task AddMovieAsync(CreateMovieDto dto)
    {
        var movie = new Movie
        {
            Title = dto.Title,
            Genre = dto.Genre,
            DurationMinutes = dto.DurationMinutes,
            PosterUrl = dto.PosterUrl
        };

        _context.Movies.Add(movie);

        await _context.SaveChangesAsync();
    }

    public async Task<List<MovieResponseDto>> GetAllMoviesAsync()
    {
        return await _context.Movies
            .Select(x => new MovieResponseDto
            {
                Id = x.Id,
                Title = x.Title,
                Genre = x.Genre,
                DurationMinutes = x.DurationMinutes,
                PosterUrl = x.PosterUrl
            })
            .ToListAsync();
    }
}