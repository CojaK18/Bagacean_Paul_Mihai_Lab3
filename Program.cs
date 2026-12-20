using Bagacean_Paul_Mihai_Lab3.Data;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddRazorPages();
builder.Services.AddDbContext<LibraryContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("Library")));

var app = builder.Build();
using (var scope = app.Services.CreateScope())
{
    await scope.ServiceProvider.GetRequiredService<LibraryContext>().Database.MigrateAsync();
}
app.UseStaticFiles();
app.MapGet("/", () => Results.Redirect("/Books"));
app.MapRazorPages();
app.Run();
