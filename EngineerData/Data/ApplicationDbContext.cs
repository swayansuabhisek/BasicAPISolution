using EngineerData.Models.Entities;
using Microsoft.EntityFrameworkCore;

namespace EngineerData.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
            
        }

        public DbSet<Engineer> Engineers { get; set; }
    }
}
