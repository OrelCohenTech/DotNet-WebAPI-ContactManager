using Microsoft.EntityFrameworkCore;
using MegaTec_Task.Models;

namespace MegaTec_Task.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }
        public DbSet<Person> People { get; set; }

        // הוספת הפונקציה הזו מבטיחה שה-Migration ימצא את ה-Connection String
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
                optionsBuilder.UseSqlServer("Server=(localdb)\\mssqllocaldb;Database=MegaTec_PersonDB;Trusted_Connection=True;MultipleActiveResultSets=true");
            }
        }
    }
}