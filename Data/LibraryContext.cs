using Bagacean_Paul_Mihai_Lab3.Models;
using Microsoft.EntityFrameworkCore;

namespace Bagacean_Paul_Mihai_Lab3.Data;

public class LibraryContext(DbContextOptions<LibraryContext> options) : DbContext(options)
{
    public DbSet<Book> Book => Set<Book>();
    public DbSet<Publisher> Publisher => Set<Publisher>();
    public DbSet<Authors> Authors => Set<Authors>();

    protected override void OnModelCreating(ModelBuilder model)
    {
        model.Entity<Book>().HasOne(b => b.Publisher).WithMany(p => p.Books)
            .HasForeignKey(b => b.PublisherID).OnDelete(DeleteBehavior.Restrict);
        model.Entity<Publisher>().HasData(
            new Publisher { ID = 1, PublisherName = "Humanitas" },
            new Publisher { ID = 2, PublisherName = "Nemira" },
            new Publisher { ID = 3, PublisherName = "Arthur" });
        model.Entity<Book>().HasOne(b => b.Author).WithMany(a => a.Books)
            .HasForeignKey(b => b.AuthorID).OnDelete(DeleteBehavior.Restrict);
        model.Entity<Authors>().HasData(
            new Authors { ID = 1, FirstName = "Mircea", LastName = "Cărtărescu" },
            new Authors { ID = 2, FirstName = "Frank", LastName = "Herbert" });
        model.Entity<Book>().HasData(
            new Book { ID = 1, Title = "Solenoid", PublisherID = 1, Price = 79.90m,
                PublishingDate = new DateTime(2015, 11, 18), AuthorID = 1 },
            new Book { ID = 2, Title = "Dune", PublisherID = 2, Price = 69.99m,
                PublishingDate = new DateTime(2021, 10, 1), AuthorID = 2 });
    }
}
