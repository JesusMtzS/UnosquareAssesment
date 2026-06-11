using Microsoft.EntityFrameworkCore;
using UnosquareAssesment.Models.Entities;

namespace UnosquareAssesment.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<Product> Products { get; set; }
    }
}
