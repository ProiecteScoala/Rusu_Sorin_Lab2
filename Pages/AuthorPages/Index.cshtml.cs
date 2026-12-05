using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Rusu_Sorin_Lab2.Models;

namespace Rusu_Sorin_Lab2.Pages.AuthorPages;

public class IndexModel : PageModel
{
    private readonly Rusu_Sorin_Lab2Context _context;

    public IndexModel(Rusu_Sorin_Lab2Context context)
    {
        _context = context;
    }

    public IList<Author> Author { get; set; } = default!;

    public async Task OnGetAsync()
    {
        Author = await _context.Author.ToListAsync();
    }
}
