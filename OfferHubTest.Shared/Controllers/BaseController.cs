using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using OfferHubTest.Shared.Responses;

namespace OfferHubTest.Shared.Controllers
{
    /// <summary>
    /// Абстрактный базовый контроллер, предоставляющий обёртку для безопасного выполнения запросов.
    /// </summary>
    /// <typeparam name="T">Тип модели, с которой ассоциирован контроллер</typeparam>
    public abstract class BaseController<T> : ControllerBase
    {
        private readonly ILogger<T> _logger;

        protected BaseController(ILogger<T> logger) {
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        }

        /// <summary>
        /// Обёртка для безопасного выполнения асинхронных операций в контроллерах.
        /// Возвращает статус 200 (OK), если операция выполнена успешно,
        /// статус 400 (BadRequest) с сообщением — если операция завершилась с ошибкой,
        /// либо статус 500 (Internal Server Error) при исключениях.
        /// </summary>
        /// <typeparam name="TResponse">Тип возвращаемых данных</typeparam>
        /// <param name="query">Асинхронный делегат с логикой обработки</param>
        /// <returns>Результат IActionResult с сериализованным BaseResponse</returns>
        protected async Task<IActionResult> ExecuteQueryAsync<TResponse>(Func<Task<BaseResponse<TResponse>>> query)
        {
            try {
                var response = await query();

                if (!response.Success)
                    return BadRequest(response.Message);

                return Ok(response);
            }
            catch(Exception ex) {
                _logger.LogError(ex, "[{Controller}] Ошибка при выполнении запроса: {Message}", typeof(T).Name, ex.Message);
                return StatusCode(500, $"Внутренняя ошибка: {ex.Message}.");
            }
        }
    }
}
