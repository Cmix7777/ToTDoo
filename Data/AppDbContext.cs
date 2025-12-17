using Microsoft.EntityFrameworkCore;
using ToDOo.Models;

namespace ToDOo.Data;

public class AppDbContext : DbContext
{
    public DbSet<TodoItem> TodoItems => Set<TodoItem>();

    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    protected override void OnModelCreating(ModelBuilder builder)
    {
        builder.Entity<TodoItem>(e =>
        {
            e.Property(p => p.Title).IsRequired().HasMaxLength(200);
            e.HasIndex(p => p.CreatedUtc);
        });
    }
}

