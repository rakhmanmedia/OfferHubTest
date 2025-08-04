namespace OfferHubTest.DTO.DTOs
{
    public static class SupplierDTO
    {
        public class Read
        {
            public int Id { get; set; }
            public string Name { get; set; } = null!;
            public DateTime CreationDate { get; set; }
            public int OffersCount { get; set; }
        }
    }
}
