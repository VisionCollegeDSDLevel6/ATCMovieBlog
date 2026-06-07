using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using ATCMovieBlog.Models;
using ATCMovieBlog.Data;

namespace ATCMovieBlog.Pages.CastPages;

public class DetailsModel : PageModel
{
    private readonly ApplicationDbContext _context;
    public DetailsModel(ApplicationDbContext context)
    {
        _context = context;
    }

    public Cast Cast { get; set; } = default!;

    public async Task<IActionResult> OnGetAsync(System.Guid? id)
    {
        if (id is null)
        {
            return NotFound();
        }

        var cast = await _context.Cast.FirstOrDefaultAsync(m => m.Id == id);
        if (cast is null)
        {
            return NotFound();
        }
        else
        {
            Cast = cast;
        }

        return Page();
    }
}
