using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using ATCMovieBlog.Models;
using ATCMovieBlog.Data;

namespace ATCMovieBlog.Pages.CastPages;

public class IndexModel : PageModel
{
    private readonly ApplicationDbContext _context;

    public IndexModel(ApplicationDbContext context)
    {
        _context = context;
    }

    public IList<Cast> Cast { get; set; } = default!;

    public async Task OnGetAsync()
    {
        Cast = await _context.Cast
            .Include(c => c.Movie)
            .ToListAsync();
    }
}