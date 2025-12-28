using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using MovieRazorPages.Data;
using MovieRazorPages.Models;

namespace MovieRazorPages.Pages
{
    public class IndexModel : PageModel
    {
        private readonly ApplicationDbContext _context;

        public IndexModel(ApplicationDbContext context)
        {
            _context = context;
        }

        public IList<Movie> Movies { get; set; } = default!;

        public async Task OnGetAsync()
        {
            Movies = await _context.Movies
                .OrderBy(m => m.Id)
                .ToListAsync();
        }
    }
}
