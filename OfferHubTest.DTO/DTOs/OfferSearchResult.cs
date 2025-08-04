namespace OfferHubTest.DTO.DTOs
{
    public class OfferSearchResult
    {
        public IEnumerable<OfferDTO.Read>? Offers { get; set; }
        public int TotalCount { get; set; }
    }
}
