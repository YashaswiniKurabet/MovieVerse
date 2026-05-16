using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
namespace CineReserve.Domain.Entities;

public class TicketDetail
{
    public int Id { get; set; }

    public int BookingId { get; set; }

    public int ShowtimeId { get; set; }

    public string RowNumber { get; set; } = string.Empty;

    public int SeatNumber { get; set; }

    public decimal Price { get; set; }

    public Booking? Booking { get; set; }

    public Showtime? Showtime { get; set; }
}