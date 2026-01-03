using Microsoft.EntityFrameworkCore;
using Pronia.Models;

namespace Pronia.Contexts
{
    public class AppDbContext:DbContext
    {
        public AppDbContext(DbContextOptions options):base(options)
        {

        }

        public DbSet<Slider> Sliders { get; set; }
        public DbSet<ServiceFeature> ServiceFeatures { get; set; }
    }
}
