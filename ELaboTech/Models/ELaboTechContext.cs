using Microsoft.EntityFrameworkCore;

namespace ELaboTech.Models
{
    public class ELaboTechContext : DbContext
    {
        public DbSet<CalculateResult> CalculateResults => Set<CalculateResult>();

        public ELaboTechContext() : base()
        {
            Database.EnsureCreated();
        }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlite("Data Source=elabotech.db");
        }
    }
}