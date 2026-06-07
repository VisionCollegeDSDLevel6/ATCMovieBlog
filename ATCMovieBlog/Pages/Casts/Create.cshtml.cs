using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using ATCMovieBlog.Models;
using ATCMovieBlog.Data;

namespace ATCMovieBlog.Pages.CastPages;

public class CreateModel : PageModel
{
    private readonly ApplicationDbContext _context;

    public CreateModel(ApplicationDbContext context)
    {
        _context = context;
    }

    public SelectList MovieList { get; set; } = default!;

    public IActionResult OnGet()
    {
        MovieList = new SelectList(_context.Movie, "Id", "Title");
        return Page();
    }

    [BindProperty]
    public Cast Cast { get; set; } = default!;

    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid)
        {
            MovieList = new SelectList(_context.Movie, "Id", "Title");
            return Page();
        }

        _context.Cast.Add(Cast);
        await _context.SaveChangesAsync();

        return RedirectToPage("./Index");
    }
}