using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using CineReserve.Application.DTOs.Booking;

namespace CineReserve.Application.Interfaces;

public interface IBookingService
{
    Task<BookingResponseDto> BookSeatsAsync(
        int userId,
        CreateBookingDto dto);
}