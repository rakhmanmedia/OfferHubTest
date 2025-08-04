using OfferHubTest.DTO.DTOs;
using OfferHubTest.Shared.Responses;

namespace OfferHubTest.BLL.Interfaces
{
    public interface IOfferService
    {
        public Task<BaseResponse<OfferSearchResult>> GetAllAsync();
        public Task<BaseResponse<OfferSearchResult>> SearchAsync(OfferSearchFilter filter);
        public Task<BaseResponse<OfferDTO.Read>> AddAsync(OfferDTO.Create dto);
    }
}
