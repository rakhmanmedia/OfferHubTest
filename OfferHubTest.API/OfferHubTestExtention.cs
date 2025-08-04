using OfferHubTest.BLL.Interfaces;
using OfferHubTest.BLL.Services;
using OfferHubTest.DAL.Context;
using OfferHubTest.DAL.Interfaces;
using OfferHubTest.DAL.Repositories;
using OfferHubTest.Entities.Interfaces;

namespace OfferHubTest.API
{
    public static class OfferHubTestExtention
    {
        public static void RegisterServices(this IServiceCollection services) {
            services.AddScoped<IOfferDbContext, OfferDbContext>();
            services.AddScoped<IOfferService, OfferService>();
            services.AddScoped<IOfferRepository, OfferRepository>();
            services.AddScoped<ISupplierService, SupplierService>();
            services.AddScoped<ISupplierRepository, SupplierRepository>();
        }
    }
}
