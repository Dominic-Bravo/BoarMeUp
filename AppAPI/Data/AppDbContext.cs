using AppAPI.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace AppAPI.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions dbContextOptions) : base(dbContextOptions) { }

        public DbSet<Product> Products { get; set; }
    }
}
