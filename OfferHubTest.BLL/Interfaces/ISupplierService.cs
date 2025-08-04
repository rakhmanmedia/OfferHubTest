using OfferHubTest.DTO.DTOs;
using OfferHubTest.Shared.Responses;

namespace OfferHubTest.BLL.Interfaces
{
    public interface ISupplierService
    {
        Task<BaseResponse<IEnumerable<SupplierDTO.Read>>> GetPopularAsync();
    }
}
