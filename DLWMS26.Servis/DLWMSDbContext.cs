using DLWMS26.Data.Models;

using Microsoft.EntityFrameworkCore;

using System.Configuration;

namespace DLWMS26.Servis
{
    public class DLWMSDbContext : DbContext
    {
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {            
            optionsBuilder.UseSqlite(ConfigurationManager.ConnectionStrings["DLWMS26"].ConnectionString);
        }

        public DbSet<Predmet> Predmeti { get; set; }
    }
}
