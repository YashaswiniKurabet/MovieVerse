using CineReserve.Application.DTOs.Movie;
using CineReserve.Application.DTOs.Showtime;
using CineReserve.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CineReserve.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AdminController : ControllerBase
{
    private readonly IMovieService _movieService;

    private readonly IShowtimeService _showtimeService;

    public AdminController(
        IMovieService movieService,
        IShowtimeService showtimeService)
    {
        _movieService = movieService;
        _showtimeService = showtimeService;
    }

    [Authorize(Roles = "Admin")]
    [HttpPost("movie")]
    public async Task<IActionResult> AddMovie(CreateMovieDto dto)
    {
        await _movieService.AddMovieAsync(dto);

        return Ok("Movie Added Successfully");
    }

    [Authorize(Roles = "Admin")]
    [HttpPost("showtime")]
    public async Task<IActionResult> AddShowtime(CreateShowtimeDto dto)
    {
        await _showtimeService.AddShowtimeAsync(dto);

        return Ok("Showtime Added Successfully");
    }
    [HttpGet("movies")]
    public async Task<IActionResult> GetMovies()
    {
        var movies = await _movieService.GetAllMoviesAsync();

        return Ok(movies);
    }
}