using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using CineReserve.Application.DTOs.Showtime;

namespace CineReserve.Application.Interfaces;

public interface IShowtimeService
{
    Task AddShowtimeAsync(CreateShowtimeDto dto);
}
