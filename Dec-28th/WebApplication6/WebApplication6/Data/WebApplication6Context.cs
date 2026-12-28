using Microsoft.EntityFrameworkCore;

public class WebApplication6Context(DbContextOptions<WebApplication6Context> options) : DbContext(options)
{
    public DbSet<WebApplication6.Models.Employee> Employee { get; set; } = default!;
}
