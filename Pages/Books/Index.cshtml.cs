using Bagacean_Paul_Mihai_Lab3.Data;
using Bagacean_Paul_Mihai_Lab3.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace Bagacean_Paul_Mihai_Lab3.Pages.Books;

public class IndexModel(LibraryContext db) : PageModel
{
    public List<Book> Items { get; set; } = [];

    [BindProperty(SupportsGet = true)]
    public int? AuthorID { get; set; }
    public SelectList Authors { get; set; } = default!;

    public async Task OnGetAsync()
    {
        var query = db.Book.Include(b => b.Author).Include(b => b.Publisher).AsNoTracking();
        Authors = new SelectList(await db.Authors.OrderBy(a => a.LastName).ToListAsync(), "ID", "FullName");
        if (AuthorID.HasValue)
            query = query.Where(b => b.AuthorID == AuthorID);
        Items = await query.OrderBy(x => x.Title).ToListAsync();
    }
}
