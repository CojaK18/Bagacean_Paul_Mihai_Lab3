using Bagacean_Paul_Mihai_Lab3.Data;
using Bagacean_Paul_Mihai_Lab3.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace Bagacean_Paul_Mihai_Lab3.Pages.Books;

public class DeleteModel(LibraryContext db) : PageModel
{
    public Book Item { get; set; } = new();

    public async Task<IActionResult> OnGetAsync(int id)
    {
        var item = await db.Book.Include(b => b.Author).Include(b => b.Publisher)
            .Include(b => b.BookCategories).ThenInclude(link => link.Category).AsNoTracking().FirstOrDefaultAsync(x => x.ID == id);
        if (item == null) return NotFound();
        Item = item;
        return Page();
    }

    public async Task<IActionResult> OnPostAsync(int id)
    {
        var item = await db.Book.FindAsync(id);
        if (item == null) return NotFound();
        db.Book.Remove(item);
        await db.SaveChangesAsync();
        return RedirectToPage("Index");
    }
}
