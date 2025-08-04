using Microsoft.AspNetCore.Mvc;
using OfferHubTest.BLL.Interfaces;
using OfferHubTest.DTO.DTOs;
using OfferHubTest.Shared.Controllers;

namespace OfferHubTest.API.Controllers
{
    /// <summary>
    /// Контроллер для управления офферами (предложениями).
    /// Предоставляет API-методы для создания, поиска и получения офферов.
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    public class OfferController : BaseController<OfferController>
    {
        private readonly IOfferService _offerService;

        public OfferController(ILogger<OfferController> logger, IOfferService offerService) : base (logger)
        {
            _offerService = offerService ?? throw new ArgumentException(nameof(offerService));
        }

        /// <summary>
        /// Возвращает список всех офферов.
        /// </summary>
        /// <returns>Коллекция офферов с их полями и привязанным поставщиком</returns>
        [HttpGet("get-all-offers")]
        public Task<IActionResult> GetAll() =>
            ExecuteQueryAsync(async () => await _offerService.GetAllAsync());

        /// <summary>
        /// Выполняет поиск офферов по заданным фильтрам: марка, модель, поставщик.
        /// </summary>
        /// <param name="filter">Фильтр для поиска офферов</param>
        /// <returns>Список отфильтрованных офферов</returns>
        [HttpGet("search-offer")]
        public Task<IActionResult> Search([FromQuery] OfferSearchFilter filter) =>
            ExecuteQueryAsync(async () => await _offerService.SearchAsync(filter));

        /// <summary>
        /// Создаёт новый оффер.
        /// </summary>
        /// <param name="dto">DTO с данными для создания оффера</param>
        /// <returns>Созданный оффер с результатом выполнения</returns>
        [HttpPost("create-offer")]
        public Task<IActionResult> Create([FromBody] OfferDTO.Create dto) =>
            ExecuteQueryAsync(async () => await _offerService.AddAsync(dto));
    }
}
