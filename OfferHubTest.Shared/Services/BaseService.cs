using AutoMapper;
using Microsoft.Extensions.Logging;
using OfferHubTest.Shared.Responses;

namespace OfferHubTest.Shared.Services
{
    /// <summary>
    /// Базовый сервис, предоставляющий безопасное выполнение операций с обработкой исключений и логированием.
    /// </summary>
    /// <typeparam name="TResult">Тип возвращаемого результата</typeparam>
    public abstract class BaseService<T>
    {
        protected readonly ILogger<T> _logger;
        protected IMapper _mapper;

        protected BaseService(ILogger<T> logger, IMapper mapper)
        {
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
            _mapper = mapper ?? throw new ArgumentNullException(nameof(mapper));
        }

        /// <summary>
        /// Асинхронно выполняет переданную функцию и возвращает результат в обёртке BaseResponse.
        /// </summary>
        /// <param name="action">Делегат с основной логикой операции</param>
        /// <param name="operation">Описание операции</param>
        /// <param name="method">Название метода, для логирования</param>
        /// <returns>Объект BaseResponse с результатом или сообщением об ошибке</returns>
        protected async Task<BaseResponse<TResult>> ExecuteSafeAsync<TResult>(Func<Task<TResult>> action, string operation, string method) { 
            try {
                return BaseResponse<TResult>.OK(
                    await action(),
                    $"{operation} успешно выполнено.");
            }
            catch(Exception ex) {
                _logger.LogError(ex, "[{Service}.{Method}] Ошибка: {Message}", typeof(TResult).Name, method, ex.Message);
                return BaseResponse<TResult>.Fail(
                    $"Произошла ошибка. Операция \"{operation}\" не выполнена.");
            }
        }
    }
}
