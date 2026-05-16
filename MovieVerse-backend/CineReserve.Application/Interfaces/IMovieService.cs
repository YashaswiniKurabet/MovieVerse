using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CineReserve.Application.DTOs.Movie;

namespace CineReserve.Application.Interfaces;

public interface IMovieService
{
    Task AddMovieAsync(CreateMovieDto dto);

    Task<List<MovieResponseDto>> GetAllMoviesAsync();
}