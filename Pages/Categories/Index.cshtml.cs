using Bagacean_Paul_Mihai_Lab3.Data;
using Bagacean_Paul_Mihai_Lab3.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace Bagacean_Paul_Mihai_Lab3.Pages.Categories;

public class IndexModel(LibraryContext db) : PageModel
{
    public List<Category> Items { get; set; } = [];

    public async Task OnGetAsync()
    {
        var query = db.Category.AsNoTracking();
        Items = await query.OrderBy(x => x.CategoryName).ToListAsync();
    }
}
