using Microsoft.EntityFrameworkCore;
using WebApplication5.Models;
public class WebApplication5Context(DbContextOptions<WebApplication5Context> options) : DbContext(options)
{
    public DbSet<WebApplication5.Models.Student> Student { get; set; } = default!;
    public DbSet<Course> Courses { get; set; } 

    public DbSet<Product> Product { get; set; } 

    public DbSet<Order> Order { get; set; }
}

