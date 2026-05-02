using BookStore.Models;
using Microsoft.EntityFrameworkCore;

namespace BookStore.Data;

public class AppDbContext : DbContext
{
    public DbSet<Author> Authors => Set<Author>();
    public DbSet<Book> Books => Set<Book>();
    public DbSet<Order> Orders => Set<Order>();
    public DbSet<OrderItem> OrderItems => Set<OrderItem>();
    public DbSet<User> Users => Set<User>();
    //public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { } 
    protected override void OnConfiguring(DbContextOptionsBuilder o)
        => o.UseSqlite("Data Source=todos.db");             
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Author>(entity =>
        {
            entity.Property(a => a.FullName)
            .IsRequired()
            .HasMaxLength(100);

            entity.Property(a => a.Description)
            .IsRequired()
            .HasMaxLength(500);
        });

        modelBuilder.Entity<Book>(entity =>
        {
            entity.Property(a => a.Title)
            .IsRequired()
            .HasMaxLength(100);

            entity.Property(a => a.Description)
            .IsRequired()
            .HasMaxLength(500);

            entity.Property(a => a.Price)
            .IsRequired();
            entity.ToTable(t => t.HasCheckConstraint("CheckPrice", "Price >= 0"));

            entity.Property(a => a.Quantity)
            .IsRequired();
            entity.ToTable(a => a.HasCheckConstraint("CheckQuantity", "Quantity >= 0"));
        });

        modelBuilder.Entity<Order>()
            .Property(a => a.Address)
            .IsRequired()
            .HasMaxLength(100);

        modelBuilder.Entity<OrderItem>()
            .ToTable(a => a.HasCheckConstraint("CheckQuantity", "Quantity >= 0"));

        modelBuilder.Entity<User>(entity =>
        {
            entity.Property(a => a.Name)
            .IsRequired()
            .HasMaxLength(50);

            entity.Property(a => a.LastName)
            .IsRequired()
            .HasMaxLength(50);

            entity.Property(a => a.Email)
            .IsRequired()
            .HasMaxLength(50);

            entity.Property(a => a.PasswordHash)
            .IsRequired();
        });

    }
}