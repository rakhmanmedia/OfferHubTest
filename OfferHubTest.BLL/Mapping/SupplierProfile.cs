using AutoMapper;
using OfferHubTest.DTO.DTOs;
using OfferHubTest.Entities.Entities;

namespace OfferHubTest.BLL.Mapping
{
    public class SupplierProfile : Profile
    {
        public SupplierProfile()
        {
            CreateMap<Supplier, SupplierDTO.Read>()
                .ForMember(dest => dest.OffersCount,
                           opt => opt.MapFrom(src => src.Offers.Count()));
        }
    }
}
