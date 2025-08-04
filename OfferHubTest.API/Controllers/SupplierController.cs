using Microsoft.AspNetCore.Mvc;
using OfferHubTest.BLL.Interfaces;
using OfferHubTest.Shared.Controllers;

namespace OfferHubTest.API.Controllers
{
    /// <summary>
    /// Контроллер для управления поставщиками.
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    public class SupplierController : BaseController<SupplierController>
    {
        private readonly ISupplierService _supplierService;
        public SupplierController(ILogger<SupplierController> logger, ISupplierService supplierService) : base(logger)
        {
            _supplierService = supplierService ?? throw new ArgumentNullException(nameof(supplierService));
        }

        /// <summary>
        /// Возвращает список популярных поставщиков.
        /// </summary>
        /// <returns>Коллекция поставщиков</returns>
        [HttpGet("get-popular-suppliers")]
        public Task<IActionResult> GetPopular() =>
            ExecuteQueryAsync(async () => await _supplierService.GetPopularAsync());
    }
}
