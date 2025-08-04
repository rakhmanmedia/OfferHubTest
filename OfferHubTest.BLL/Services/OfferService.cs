using AutoMapper;
using Microsoft.Extensions.Logging;
using OfferHubTest.BLL.Interfaces;
using OfferHubTest.DAL.Interfaces;
using OfferHubTest.DTO.DTOs;
using OfferHubTest.Entities.Entities;
using OfferHubTest.Shared.Responses;
using OfferHubTest.Shared.Services;

namespace OfferHubTest.BLL.Services
{
    /// <summary>
    /// Сервис для управления офферами. 
    /// </summary>
    public class OfferService : BaseService<IOfferService>, IOfferService
    {
        private readonly IOfferRepository _offerRepository;

        public OfferService(ILogger<IOfferService> logger, IOfferRepository offerRepository, IMapper mapper) : base (logger, mapper) { 
            _offerRepository = offerRepository ?? throw new ArgumentNullException(nameof(offerRepository));
        }

        /// <summary>
        /// Создаёт новый оффер на основе переданного DTO.
        /// </summary>
        /// <param name="dto">DTO с данными оффера для создания</param>
        /// <returns>Созданный оффер в виде DTO</returns>
        public Task<BaseResponse<OfferDTO.Read>> AddAsync(OfferDTO.Create dto) =>
            ExecuteSafeAsync(async () => {
                var newOffer = _mapper.Map<Offer>(dto);

                await _offerRepository.AddAsync(newOffer);
                await _offerRepository.SaveChangesAsync();

                return _mapper.Map<OfferDTO.Read>(newOffer);
            }, "Создание записи", nameof(AddAsync));

        /// <summary>
        /// Получает список всех офферов с привязкой к поставщикам.
        /// </summary>
        /// <returns>Объект со списоком DTO с полной информацией об офферах и количеством</returns>
        public Task<BaseResponse<OfferSearchResult>> GetAllAsync() =>
            ExecuteSafeAsync(async () => {
                var offers = await _offerRepository.GetAllAsync<OfferDTO.Read>();
                return new OfferSearchResult
                {
                    Offers = offers,
                    TotalCount = offers.Count()
                };
            }, "Чтение записей", nameof(GetAllAsync));

        /// <summary>
        /// Выполняет поиск офферов по заданным фильтрам.
        /// </summary>
        /// <param name="filter">Фильтр поиска (марка, модель, поставщик)</param>
        /// <returns>бъект со списоком найденных офферов и количеством</returns>
        public Task<BaseResponse<OfferSearchResult>> SearchAsync(OfferSearchFilter filter) =>
            ExecuteSafeAsync(async () => {
                var offers = _mapper.Map<IEnumerable<OfferDTO.Read>>(await _offerRepository.SearchAsync(filter));
                return new OfferSearchResult { 
                    Offers = offers,
                    TotalCount = offers.Count()
                };
            } , "Поиск записей", nameof(SearchAsync));
    }
}
