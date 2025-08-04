using AutoMapper;
using Microsoft.EntityFrameworkCore;
using OfferHubTest.DAL.Interfaces;
using OfferHubTest.Entities.Entities;
using OfferHubTest.Entities.Interfaces;
using OfferHubTest.Shared.Repositories;

namespace OfferHubTest.DAL.Repositories
{
    /// <summary>
    /// Репозиторий для работы с сущностями "Поставщик".
    /// </summary>
    public class SupplierRepository : BaseRepository<Supplier>, ISupplierRepository
    {
        public SupplierRepository(IOfferDbContext offerDbContext, IMapper mapper) : base(offerDbContext, mapper) {
        }

        /// <summary>
        /// Выполняет отбор 3-х популярных поставщиков по кол-ву офферов
        /// </summary>
        /// <returns>Список из 3-х популярных поставщиков</returns>
        public async Task<IEnumerable<Supplier>> GetPopularAsync() => 
            await _offerDbContext.Suppliers
                .Include(_ => _.Offers)
                .OrderByDescending(_ => _.Offers.Count())
                .Take(3)
                .ToListAsync();
    }
}
