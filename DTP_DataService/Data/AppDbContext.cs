using DTP_DataService.Models;
using Microsoft.EntityFrameworkCore;

namespace DTP_DataService.Data
{
    public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
    {
        public DbSet<LOB> LOBs { get; set; }

    }
}
