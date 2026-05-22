using Microsoft.EntityFrameworkCore;
using qr_kawach.Models;
using QrKawach.Models;

namespace QrKawach.Context
{
    public class DatabaseContext(DbContextOptions options) : DbContext(options)
    {
        public DbSet<RoleMaster> RoleMaster { get; internal set; }
        public DbSet<LoginMaster> LoginMaster { get; internal set; }
        public DbSet<RefreshToken> RefreshToken { get; internal set; }
        public DbSet<GenderMaster> GenderMaster { get; internal set; }
        public DbSet<CountryMaster> CountryMaster { get; internal set; }
        public DbSet<StateMaster> StateMaster { get; internal set; }
        public DbSet<CityMaster> CityMaster { get; internal set; }
        public DbSet<FAQMaster> FAQMaster { get; internal set; }
        public DbSet<CustomerReviewMaster> CustomerReviewMaster { get; internal set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.HasPostgresExtension("vector");
        }
    }
}
