using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CineReserve.Application.DTOs.Showtime;
using CineReserve.Application.Interfaces;
using CineReserve.Domain.Entities;
using CineReserve.Infrastructure.Data;

namespace CineReserve.Infrastructure.Services;

public class ShowtimeService : IShowtimeService
{
    private readonly AppDbContext _context;

    public ShowtimeService(AppDbContext context)
    {
        _context = context;
    }

    public async Task AddShowtimeAsync(CreateShowtimeDto dto)
    {
        var showtime = new Showtime
        {
            MovieId = dto.MovieId,
            ShowDateTime = dto.ShowDateTime,
            BasePrice = dto.BasePrice
        };

        _context.Showtimes.Add(showtime);

        await _context.SaveChangesAsync();
    }
}
