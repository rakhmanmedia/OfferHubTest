using Microsoft.EntityFrameworkCore;
using OfferHubTest.DAL.Context;
using OfferHubTest.Entities.Entities;

namespace OfferHubTest.DAL.Infrastructure
{
    public static class DbInitializer
    {
        public static async Task InitializerAsync(OfferDbContext offerDbContext)
        {
            if (await offerDbContext.Offers.AnyAsync())
                return;

            var suppliers = new List<Supplier>
            {
                new Supplier { Name = "АвтоПоставка", CreationDate = DateTime.Now },
                new Supplier { Name = "МегаАвто", CreationDate = DateTime.Now },
                new Supplier { Name = "РусьАвто", CreationDate = DateTime.Now },
                new Supplier { Name = "АвтоДом", CreationDate = DateTime.Now },
                new Supplier { Name = "ТехИмпорт", CreationDate = DateTime.Now }
            };

            await offerDbContext.Suppliers.AddRangeAsync(suppliers);
            await offerDbContext.SaveChangesAsync();

            var offers = new List<Offer>
            {
                new Offer { Brand = "Toyota", Model = "Camry", SupplierId = suppliers[0].Id, RegistrationDate = DateTime.Now },
                new Offer { Brand = "Toyota", Model = "Corolla", SupplierId = suppliers[0].Id, RegistrationDate = DateTime.Now },
                new Offer { Brand = "BMW", Model = "X5", SupplierId = suppliers[1].Id, RegistrationDate = DateTime.Now },
                new Offer { Brand = "BMW", Model = "X3", SupplierId = suppliers[1].Id, RegistrationDate = DateTime.Now },
                new Offer { Brand = "Kia", Model = "Rio", SupplierId = suppliers[2].Id, RegistrationDate = DateTime.Now },
                new Offer { Brand = "Hyundai", Model = "Tucson", SupplierId = suppliers[2].Id, RegistrationDate = DateTime.Now },
                new Offer { Brand = "Ford", Model = "Focus", SupplierId = suppliers[3].Id, RegistrationDate = DateTime.Now },
                new Offer { Brand = "Ford", Model = "Mondeo", SupplierId = suppliers[3].Id, RegistrationDate = DateTime.Now },
                new Offer { Brand = "Volkswagen", Model = "Golf", SupplierId = suppliers[4].Id, RegistrationDate = DateTime.Now },
                new Offer { Brand = "Volkswagen", Model = "Passat", SupplierId = suppliers[4].Id, RegistrationDate = DateTime.Now },
                new Offer { Brand = "Audi", Model = "A4", SupplierId = suppliers[0].Id, RegistrationDate = DateTime.Now },
                new Offer { Brand = "Audi", Model = "A6", SupplierId = suppliers[0].Id, RegistrationDate = DateTime.Now },
                new Offer { Brand = "Skoda", Model = "Octavia", SupplierId = suppliers[1].Id, RegistrationDate = DateTime.Now },
                new Offer { Brand = "Skoda", Model = "Superb", SupplierId = suppliers[1].Id, RegistrationDate = DateTime.Now },
                new Offer { Brand = "Nissan", Model = "X-Trail", SupplierId = suppliers[2].Id, RegistrationDate = DateTime.Now }
            };

            await offerDbContext.Offers.AddRangeAsync(offers);
            await offerDbContext.SaveChangesAsync();
        }
    }
}
