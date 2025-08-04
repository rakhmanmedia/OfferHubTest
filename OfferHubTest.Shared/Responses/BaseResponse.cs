namespace OfferHubTest.Shared.Responses
{
    /// <summary>
    /// Универсальный обёрточный класс для ответов API и сервисов.
    /// </summary>
    /// <typeparam name="T">Тип данных, возвращаемых в ответе</typeparam>
    public class BaseResponse<T>
    {
        public bool Success { get; set; }
        public T? Result { get; set; }
        public string? Message { get; set; }

        /// <summary>
        /// Статический метод для создания успешного ответа.
        /// </summary>
        /// <param name="result">Данные, возвращаемые в ответе</param>
        /// <param name="message">Сообщение об успешной операции</param>
        /// <returns>Экземпляр BaseResponse с флагом успеха</returns>
        public static BaseResponse<T> OK(T result, string message) =>
            new BaseResponse<T> { Result = result, Success = true, Message = message };

        /// <summary>
        /// Статический метод для создания неуспешного ответа.
        /// </summary>
        /// <param name="message">Сообщение об ошибке</param>
        /// <returns>Экземпляр BaseResponse с флагом ошибки</returns>
        public static BaseResponse<T> Fail(string message) =>
            new BaseResponse<T> { Success = false, Message = message };
    }
}
