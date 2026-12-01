using Chapter.Domain;
using Microsoft.EntityFrameworkCore;

namespace Chapter.Infrastructure.Data;

public sealed class ChapterDbContext(DbContextOptions<ChapterDbContext> options) : DbContext(options)
{
    public DbSet<Book> Books => Set<Book>();
    public DbSet<AppUser> Users => Set<AppUser>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Book>(entity =>
        {
            entity.ToTable("Books");
            entity.HasKey(book => book.Id);
            entity.Property(book => book.Title).HasMaxLength(200).IsRequired();
            entity.Property(book => book.Author).HasMaxLength(160).IsRequired();
            entity.Property(book => book.Isbn).HasMaxLength(20);
            entity.Property(book => book.Genre).HasMaxLength(100);
            entity.Property(book => book.Description).HasMaxLength(4000);
            entity.Property(book => book.CreatedAtUtc).HasColumnType("datetimeoffset(7)");
            entity.Property(book => book.UpdatedAtUtc).HasColumnType("datetimeoffset(7)");
            entity.HasIndex(book => book.Isbn).IsUnique().HasFilter("[Isbn] IS NOT NULL");
        });

        modelBuilder.Entity<AppUser>(entity =>
        {
            entity.ToTable("Users");
            entity.HasKey(user => user.Id);
            entity.Property(user => user.Email).HasMaxLength(254).IsRequired();
            entity.Property(user => user.PasswordHash).HasMaxLength(500).IsRequired();
            entity.Property(user => user.CreatedAtUtc).HasColumnType("datetimeoffset(7)");
            entity.HasIndex(user => user.Email).IsUnique();
        });
    }
}
