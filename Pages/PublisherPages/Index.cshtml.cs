using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Rusu_Sorin_Lab2.Models;

namespace Rusu_Sorin_Lab2.Pages.PublisherPages;

public class IndexModel : PageModel
{
    private readonly Rusu_Sorin_Lab2Context _context;

    public IndexModel(Rusu_Sorin_Lab2Context context)
    {
        _context = context;
    }

    public IList<Publisher> Publisher { get; set; } = default!;

    public async Task OnGetAsync()
    {
        Publisher = await _context.Publisher.ToListAsync();
    }
}
