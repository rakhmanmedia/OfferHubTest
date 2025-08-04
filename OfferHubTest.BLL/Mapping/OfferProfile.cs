using AutoMapper;
using OfferHubTest.DTO.DTOs;
using OfferHubTest.Entities.Entities;

namespace OfferHubTest.BLL.Mapping
{
    public class OfferProfile : Profile
    {
        public OfferProfile() {
            CreateMap<Offer, OfferDTO.Read>()
                .ReverseMap();

            CreateMap<OfferDTO.Create, Offer>();
        }
    }
}
