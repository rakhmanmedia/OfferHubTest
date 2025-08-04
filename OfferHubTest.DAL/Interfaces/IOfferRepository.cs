using OfferHubTest.DTO.DTOs;
using OfferHubTest.Entities.Entities;
using OfferHubTest.Shared.Interfaces;

namespace OfferHubTest.DAL.Interfaces
{
    public interface IOfferRepository : IBaseRepository<Offer>
    {
        Task<IEnumerable<Offer>> SearchAsync(OfferSearchFilter filter);
    }
}
