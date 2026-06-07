using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using ATCMovieBlog.Models;
using ATCMovieBlog.Data;

namespace ATCMovieBlog.Pages.CastPages;

public class DeleteModel : PageModel
{
    private readonly ApplicationDbContext _context;

    public DeleteModel(ApplicationDbContext context)
    {
        _context = context;
    }

    [BindProperty]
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

    public async Task<IActionResult> OnPostAsync(System.Guid? id)
    {
        if (id is null)
        {
            return NotFound();
        }

        var cast = await _context.Cast.FindAsync(id);
        if (cast != null)
        {
            Cast = cast;
            _context.Cast.Remove(Cast);
            await _context.SaveChangesAsync();
        }

        return RedirectToPage("./Index");
    }
}
