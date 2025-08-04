namespace OfferHubTest.DTO.DTOs
{
    public static class OfferDTO
    {
        public class Create {
            public string Brand { get; set; } = null!;
            public string Model { get; set; } = null!;
            public int SupplierId {  get; set; }
        }
        
        public class Read
        {
            public int Id { get; set; }
            public string Brand { get; set; } = null!;
            public string Model { get; set; } = null!;
            public string SupplierName { get; set; } = null!;
            public DateTime RegistrationDate { get; set; }
        }
    }
}
