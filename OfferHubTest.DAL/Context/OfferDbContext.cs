using Microsoft.EntityFrameworkCore;
using OfferHubTest.Entities.Entities;
using OfferHubTest.Entities.Interfaces;

namespace OfferHubTest.DAL.Context
{
    public class OfferDbContext(DbContextOptions<OfferDbContext> options) : DbContext(options), IOfferDbContext
    {
        public DbSet<Offer> Offers {  get; set; }
        public DbSet<Supplier> Suppliers { get; set; }
    }
}
