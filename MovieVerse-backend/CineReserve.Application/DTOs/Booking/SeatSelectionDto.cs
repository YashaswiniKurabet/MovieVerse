using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CineReserve.Application.DTOs.Booking;

public class SeatSelectionDto
{
    public string RowNumber { get; set; } = string.Empty;

    public int SeatNumber { get; set; }
}
