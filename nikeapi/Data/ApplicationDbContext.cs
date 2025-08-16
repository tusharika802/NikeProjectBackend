using Microsoft.EntityFrameworkCore;
using nikeapi.Models;

namespace nikeapi.Data
{
  public class ApplicationDbContext : DbContext
  {
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {

    }
    public DbSet<Product>Products { get; set; }
  }
}
