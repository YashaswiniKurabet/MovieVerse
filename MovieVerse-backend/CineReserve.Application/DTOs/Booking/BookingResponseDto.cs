using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CineReserve.Application.DTOs.Booking;

public class BookingResponseDto
{
    public string BookingReference { get; set; } = string.Empty;

    public decimal TotalAmount { get; set; }

    public List<string> Seats { get; set; } = new();
}