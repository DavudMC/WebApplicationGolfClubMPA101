using System.Reflection;
using Microsoft.EntityFrameworkCore;
using WebApplicationGolfClubMPA101.Models;

namespace WebApplicationGolfClubMPA101.Contexts
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions options) : base(options)
        {
        }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());
            base.OnModelCreating(modelBuilder);
        }
        public DbSet<Event> Events { get; set; }
        public DbSet<Category> Categories { get; set; }
    }
}
