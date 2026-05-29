using ApiSeriesAWSProxy.Models;
using Microsoft.EntityFrameworkCore;

namespace ApiSeriesAWSProxy.Data
{
    public class SeriesDbContext : DbContext
    {
        public SeriesDbContext(DbContextOptions<SeriesDbContext> options) : base(options) { }
        public DbSet<Serie> Series { get; set; }
    }
}
