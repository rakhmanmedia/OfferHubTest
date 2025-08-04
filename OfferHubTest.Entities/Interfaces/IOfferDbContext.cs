using Microsoft.EntityFrameworkCore;
using OfferHubTest.Entities.Entities;

namespace OfferHubTest.Entities.Interfaces
{
    public interface IOfferDbContext
    {
        public DbSet<Offer> Offers { get; set; }
        public DbSet<Supplier> Suppliers { get; set; }
        public Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
        public DbSet<T> Set<T>() where T : class;
    }
}
