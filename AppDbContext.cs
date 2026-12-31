using Microsoft.EntityFrameworkCore;

namespace CsvToDbApp
{
    public class AppDbContext : DbContext
    {
        public DbSet<Person> Persons { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer(DatabaseSettings.ConnectionString);
        }
    }
}