using Bagacean_Paul_Mihai_Lab3.Data;
using Bagacean_Paul_Mihai_Lab3.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace Bagacean_Paul_Mihai_Lab3.Pages.Authors;

public class DetailsModel(LibraryContext db) : PageModel
{
    public Models.Authors Item { get; set; } = new();

    public async Task<IActionResult> OnGetAsync(int id)
    {
        var item = await db.Authors.AsNoTracking().FirstOrDefaultAsync(x => x.ID == id);
        if (item == null) return NotFound();
        Item = item;
        return Page();
    }
}
