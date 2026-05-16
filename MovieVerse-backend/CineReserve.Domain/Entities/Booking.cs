using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
namespace CineReserve.Domain.Entities;

public class Booking
{
    public int Id { get; set; }

    public int UserId { get; set; }

    public string BookingReference { get; set; } = string.Empty;

    public decimal TotalAmount { get; set; }

    public DateTime BookingTime { get; set; }

    public User? User { get; set; }

    public ICollection<TicketDetail>? TicketDetails { get; set; }
}