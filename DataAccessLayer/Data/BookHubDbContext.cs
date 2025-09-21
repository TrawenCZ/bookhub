using DataAccessLayer.Entities;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;

namespace DataAccessLayer.Data;

public class BookHubDbContext : IdentityDbContext
{
    public BookHubDbContext(DbContextOptions<BookHubDbContext> options)
        : base(options)
    {
        ChangeTracker.StateChanged += AddTimestamps;
        ChangeTracker.Tracked += AddTimestamps;
    }

    public DbSet<User> Users { get; set; }
    public DbSet<Rating> Ratings { get; set; }
    public DbSet<Order> Orders { get; set; }
    public DbSet<OrderItem> OrderItems { get; set; }
    public DbSet<Book> Books { get; set; }
    public DbSet<Publisher> Publishers { get; set; }
    public DbSet<Genre> Genres { get; set; }
    public DbSet<Image> Images { get; set; }
    public DbSet<Author> Authors { get; set; }
    public DbSet<AuditLog> AuditLogs { get; set; }
    public DbSet<LocalIdentityUser> IdentityUsers { get; set; }
    public DbSet<GiftCard> GiftCards { get; set; }
    public DbSet<GiftCardCode> GiftCardCodes { get; set; }

    // https://docs.microsoft.com/en-us/ef/core/modeling/
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // Setup the delete method for all of the entities using reflexion
        foreach (
            var relationship in modelBuilder
                .Model.GetEntityTypes()
                .SelectMany(e => e.GetForeignKeys())
        )
            relationship.DeleteBehavior = DeleteBehavior.SetNull;

        modelBuilder
            .Entity<Book>()
            .HasMany(b => b.Genres)
            .WithMany()
            .UsingEntity<GenreAssignment>();

        modelBuilder
            .Entity<Author>()
            .HasMany(a => a.BooksWritten)
            .WithMany(b => b.Authors)
            .UsingEntity<Authorship>();

        modelBuilder
            .Entity<User>()
            .HasMany(u => u.WishlistedBooks)
            .WithMany()
            .UsingEntity<WishlistItem>();

        modelBuilder.Entity<User>().HasMany(p => p.CartItems).WithMany().UsingEntity<CartItem>();

        // Filtered index (database-enforced) so that each book can only have one primary genre
        modelBuilder
            .Entity<GenreAssignment>()
            .HasIndex(e => new { e.BookId, e.IsPrimary })
            .IsUnique()
            .HasFilter("\"IsPrimary\" = true");

        modelBuilder.Seed();

        base.OnModelCreating(modelBuilder);
    }

    private void AddTimestamps(object? sender, EntityEntryEventArgs e)
    {
        if (e.Entry.Entity is not BaseEntity)
        {
            return;
        }

        var now = DateTime.UtcNow;

        if (e.Entry.State == EntityState.Added)
        {
            ((BaseEntity)e.Entry.Entity).CreatedAt = now;
            ((BaseEntity)e.Entry.Entity).UpdatedAt = now;
        }

        if (e.Entry.State == EntityState.Modified)
        {
            ((BaseEntity)e.Entry.Entity).UpdatedAt = now;
        }
    }
}
