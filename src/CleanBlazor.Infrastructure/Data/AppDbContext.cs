using Microsoft.EntityFrameworkCore;
using CleanBlazor.Domain.Entities;

namespace CleanBlazor.Infrastructure.Data;

/// <summary>EF Core database context.</summary>
public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    /// <summary>Gets the categories.</summary>
    public DbSet<TodoCategory> Categories => Set<TodoCategory>();

    /// <summary>Gets the to-do items.</summary>
    public DbSet<TodoItem> TodoItems => Set<TodoItem>();
}
