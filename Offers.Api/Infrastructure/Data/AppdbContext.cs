using Microsoft.EntityFrameworkCore;
using Offers.Api.Domain.Entities;

namespace Offers.Api.Infrastructure.Data
{
    public class AppdbContext : DbContext
    {
        
        public AppdbContext(DbContextOptions<AppdbContext> options) : base(options) { }
        public DbSet<Offer> Offers { get; set; }
        public DbSet<Section> Sections { get; set; }

    }
}
