using AutoMapper;
using Microsoft.EntityFrameworkCore;
using OfferHubTest.DAL.Interfaces;
using OfferHubTest.DTO.DTOs;
using OfferHubTest.Entities.Entities;
using OfferHubTest.Entities.Interfaces;
using OfferHubTest.Shared.Repositories;

namespace OfferHubTest.DAL.Repositories
{
    /// <summary>
    /// Репозиторий для работы с сущностями "Оффер".
    /// </summary>
    public class OfferRepository : BaseRepository<Offer>, IOfferRepository
    {
        public OfferRepository(IOfferDbContext offerDbContext, IMapper mapper) : base(offerDbContext, mapper) { 
        }

        /// <summary>
        /// Выполняет фильтрацию офферов по нескольким критериям:
        /// марка, модель и имя поставщика.
        /// </summary>
        /// <param name="filter">Фильтр, содержащий параметры поиска</param>
        /// <returns>Список офферов, удовлетворяющих условиям фильтра</returns>
        public async Task<IEnumerable<Offer>> SearchAsync(OfferSearchFilter filter)
        {
            var baseQuery = _offerDbContext.Offers
                .Include(_ => _.Supplier)
                .AsQueryable();

            var totalCount = baseQuery.Count();

            if (!string.IsNullOrWhiteSpace(filter.Brand))
                baseQuery = baseQuery.Where(_ => _.Brand.ToLower().Contains(filter.Brand.ToLower()));

            if (!string.IsNullOrWhiteSpace(filter.Model))
                baseQuery = baseQuery.Where(_ => _.Model.ToLower().Contains(filter.Model.ToLower()));

            if (!string.IsNullOrWhiteSpace(filter.SupplierName))
                baseQuery = baseQuery.Where(_ => _.Supplier.Name.ToLower().Contains(filter.SupplierName.ToLower()));

            return await baseQuery.ToListAsync();
        }
    }
}
