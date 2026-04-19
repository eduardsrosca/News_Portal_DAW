using Lab06.Models;
using Microsoft.EntityFrameworkCore;

namespace Lab06.Data;

// PASUL 5 — AppDbContext este interfata cu SQL Server prin EF Core
// SaveChangesAsync genereaza comanda SQL: INSERT INTO Articles (...)
// si o trimite la baza de date Lab06_final
public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    public DbSet<Article> Articles { get; set; }
    public DbSet<Category> Categories { get; set; }
    public DbSet<User> Users { get; set; }
}
