using CineReserve.Application.DTOs.Booking;
using CineReserve.Application.Interfaces;
using CineReserve.Domain.Entities;
using CineReserve.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace CineReserve.Infrastructure.Services;

public class BookingService : IBookingService
{
    private readonly AppDbContext _context;

    public BookingService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<BookingResponseDto> BookSeatsAsync(
        int userId,
        CreateBookingDto dto)
    {
        using var transaction =
            await _context.Database.BeginTransactionAsync();

        var user =
            await _context.Users
            .FirstOrDefaultAsync(x => x.Id == userId);

        if (user == null)
            throw new Exception("User not found");

        var show =
            await _context.Showtimes
            .FirstOrDefaultAsync(x => x.Id == dto.ShowtimeId);

        if (show == null)
            throw new Exception("Showtime not found");

        decimal total = 0;

        foreach (var seat in dto.Seats)
        {
            bool alreadyBooked =
                await _context.TicketDetails.AnyAsync(x =>
                    x.ShowtimeId == dto.ShowtimeId &&
                    x.RowNumber == seat.RowNumber &&
                    x.SeatNumber == seat.SeatNumber);

            if (alreadyBooked)
                throw new Exception(
                    $"Seat {seat.RowNumber}-{seat.SeatNumber} already booked");

            total += show.BasePrice;
        }

        if (user.CreditBalance < total)
            throw new Exception("Insufficient balance");

        user.CreditBalance -= total;

        var booking = new Booking
        {
            UserId = userId,
            BookingReference =
                Guid.NewGuid().ToString().Substring(0, 8),
            BookingTime = DateTime.Now,
            TotalAmount = total
        };

        _context.Bookings.Add(booking);

        await _context.SaveChangesAsync();

        foreach (var seat in dto.Seats)
        {
            _context.TicketDetails.Add(new TicketDetail
            {
                BookingId = booking.Id,
                ShowtimeId = dto.ShowtimeId,
                RowNumber = seat.RowNumber,
                SeatNumber = seat.SeatNumber,
                Price = show.BasePrice
            });
        }

        await _context.SaveChangesAsync();

        await transaction.CommitAsync();

        return new BookingResponseDto
        {
            BookingReference = booking.BookingReference,
            TotalAmount = total,
            Seats = dto.Seats
                .Select(x =>
                    $"{x.RowNumber}-{x.SeatNumber}")
                .ToList()
        };
    }
}