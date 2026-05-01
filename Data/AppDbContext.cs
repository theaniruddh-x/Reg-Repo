using Microsoft.EntityFrameworkCore;
using RegAPI.Models;

namespace RegAPI.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<User> Users { get; set; }

        public DbSet<Credit> Credits { get; set; }
    }
}