using AutoMapper;
using Microsoft.Extensions.Logging;
using OfferHubTest.BLL.Interfaces;
using OfferHubTest.DAL.Interfaces;
using OfferHubTest.DTO.DTOs;
using OfferHubTest.Shared.Responses;
using OfferHubTest.Shared.Services;

namespace OfferHubTest.BLL.Services
{
    /// <summary>
    /// Сервис для управления поставщиками. 
    /// </summary>
    public class SupplierService : BaseService<ISupplierService>, ISupplierService
    {
        private readonly ISupplierRepository _supplierRepository;

        public SupplierService(ILogger<ISupplierService> logger, IMapper mapper, ISupplierRepository supplierRepository) : base(logger, mapper)
        {
            _supplierRepository = supplierRepository ?? throw new ArgumentNullException(nameof(supplierRepository));
        }

        /// <summary>
        /// Возвращает топ-3 популярных поставщика по количеству офферов.
        /// </summary>
        /// <returns>Список поставщиков с количеством офферов</returns>
        public Task<BaseResponse<IEnumerable<SupplierDTO.Read>>> GetPopularAsync() =>
            ExecuteSafeAsync(async () => _mapper.Map<IEnumerable<SupplierDTO.Read>>(await _supplierRepository.GetPopularAsync()), "Чтение популярных записей", nameof(GetPopularAsync));
    }
}
