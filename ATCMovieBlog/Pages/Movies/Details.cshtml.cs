using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using ATCMovieBlog.Models;
using ATCMovieBlog.Data;
using ATCMovieBlog.DTOs;
using ATCMovieBlog.Services;

namespace ATCMovieBlog.Pages.MoviePages;

public class DetailsModel : PageModel
{
    private readonly ApplicationDbContext _context;
    private readonly MovieApiService _movieApiService;

    public DetailsModel(
        ApplicationDbContext context,
        MovieApiService movieApiService)
    {
        _context = context;
        _movieApiService = movieApiService;
    }

    public Movie Movie { get; set; } = default!;

    public MovieApiDto? ApiMovie { get; set; }

    public async Task<IActionResult> OnGetAsync(Guid? id)
    {
        if (id is null)
        {
            return NotFound();
        }

        var movie = await _context.Movie
            .Include(m => m.Casts)
            .FirstOrDefaultAsync(m => m.Id == id);

        if (movie is null)
        {
            return NotFound();
        }
        else
        {
            Movie = movie;
        }

        if (Movie.Title != null)
        {
            ApiMovie = await _movieApiService
                .GetMovieAsync(Movie.Title);
        }

        return Page();
    }
}