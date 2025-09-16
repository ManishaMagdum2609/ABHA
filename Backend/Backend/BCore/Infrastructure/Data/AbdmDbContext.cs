using Backend.Core.Domain.Model;
using Microsoft.EntityFrameworkCore;

namespace Backend.Infrastructure.Data
{
    public class AbdmDbContext : DbContext
    {
        public AbdmDbContext(DbContextOptions<AbdmDbContext> options) : base(options) { }

        public DbSet<CoreParameters> Core_Parameters { get; set; }
    }
}
