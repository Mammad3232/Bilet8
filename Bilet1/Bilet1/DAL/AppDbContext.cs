using Bilet1.Models;
using Microsoft.EntityFrameworkCore;

namespace Bilet1.DAL
{

    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions options) : base(options)
        {
        }

      public DbSet<Products>products { get; set; }
    }
}
