using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
namespace CineReserve.Application.DTOs.Booking;

public class CreateBookingDto
{
    public int ShowtimeId { get; set; }

    public List<SeatSelectionDto> Seats { get; set; } = new();
}
