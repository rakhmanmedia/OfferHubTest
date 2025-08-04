using OfferHubTest.Entities.Entities;
using OfferHubTest.Shared.Interfaces;

namespace OfferHubTest.DAL.Interfaces
{
    public interface ISupplierRepository : IBaseRepository<Supplier>
    {
        public Task<IEnumerable<Supplier>> GetPopularAsync();
    }
}
