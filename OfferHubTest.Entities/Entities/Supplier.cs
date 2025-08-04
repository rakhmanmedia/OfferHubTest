using System.ComponentModel.DataAnnotations;

namespace OfferHubTest.Entities.Entities
{
    public class Supplier
    {
        [Key]
        public int Id { get; set; }

        public string Name { get; set; } = null!;

        public DateTime CreationDate { get; set; }

        public ICollection<Offer> Offers { get; set; } = new List<Offer>();
    }
}
