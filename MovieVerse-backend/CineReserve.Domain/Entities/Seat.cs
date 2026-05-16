using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CineReserve.Domain.Entities;

public class Seat
{
    public int Id { get; set; }

    public string RowNumber { get; set; } = string.Empty;

    public int SeatNumber { get; set; }

    public bool IsVip { get; set; }
}