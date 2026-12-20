using Bagacean_Paul_Mihai_Lab3.Data;
using Bagacean_Paul_Mihai_Lab3.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace Bagacean_Paul_Mihai_Lab3.Pages.Books;

public class EditModel(LibraryContext db) : PageModel
{
    public Book Item { get; set; } = new();

    private async Task LoadOptionsAsync()
    {
        ViewData["AuthorID"] = new SelectList(await db.Authors.OrderBy(a => a.LastName).ToListAsync(), "ID", "FullName");
        ViewData["PublisherID"] = new SelectList(await db.Publisher.OrderBy(p => p.PublisherName).ToListAsync(), "ID", "PublisherName");
    }

    public async Task<IActionResult> OnGetAsync(int id)
    {
        var item = await db.Book.Include(b => b.Author).Include(b => b.Publisher).AsNoTracking().FirstOrDefaultAsync(x => x.ID == id);
        if (item == null) return NotFound();
        Item = item;
        await LoadOptionsAsync();
        return Page();
    }

    public async Task<IActionResult> OnPostAsync(int id)
    {
        var item = await db.Book.FindAsync(id);
        if (item == null) return NotFound();
        Item = item;
        await TryUpdateModelAsync(Item, "Item", x => x.Title, x => x.AuthorID, x => x.PublisherID, x => x.PublishingDate, x => x.Price);
        if (!await db.Authors.AnyAsync(a => a.ID == Item.AuthorID))
            ModelState.AddModelError("Item.AuthorID", "Alege un autor existent.");
        if (!await db.Publisher.AnyAsync(p => p.ID == Item.PublisherID))
            ModelState.AddModelError("Item.PublisherID", "Alege o editură existentă.");
        if (decimal.Round(Item.Price, 2) != Item.Price)
            ModelState.AddModelError("Item.Price", "Folosește cel mult două zecimale.");
        if (!ModelState.IsValid)
        {
            await LoadOptionsAsync();
            return Page();
        }
        await db.SaveChangesAsync();
        return RedirectToPage("Index");
    }
}
