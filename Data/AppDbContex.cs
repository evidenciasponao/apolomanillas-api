using Microsoft.EntityFrameworkCore;
using ApoloManillas.API.Models;

namespace ApoloManillas.API.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Product> Products { get; set; }
    public DbSet<User> Users { get; set; }
}