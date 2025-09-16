using Backend.Models;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Reflection.Emit;

namespace Backend.Infrastructure.Data
{
    public class AbdmDbContext : DbContext
    {
        public AbdmDbContext(DbContextOptions<AbdmDbContext> options) : base(options) { }

        public DbSet<Core_Paramters> Core_Parameters { get; set; }

        
    }
}

