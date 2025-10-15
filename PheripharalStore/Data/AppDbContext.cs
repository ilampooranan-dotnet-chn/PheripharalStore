using Microsoft.EntityFrameworkCore;
using PheripharalStore.Models;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<Peripheral> Peripherals { get; set; }
}