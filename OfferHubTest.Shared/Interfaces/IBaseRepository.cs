namespace OfferHubTest.Shared.Interfaces
{
    public interface IBaseRepository<T>
    {
        /// <summary>
        /// Асинхронно получает все сущности и отображает их в указанный тип DTO.
        /// </summary>
        /// <typeparam name="TDto">Тип DTO, в который маппятся сущности</typeparam>
        /// <returns>Список DTO</returns>
        Task<IEnumerable<TDto>> GetAllAsync<TDto>();

        /// <summary>
        /// Асинхронно получает сущность по идентификатору и отображает её в указанный тип DTO.
        /// </summary>
        /// <typeparam name="TDto">Тип DTO</typeparam>
        /// <param name="id">Идентификатор сущности</param>
        /// <returns>DTO сущности или null</returns>
        Task<TDto?> GetByIdAsync<TDto>(int id);

        /// <summary>
        /// Асинхронно добавляет сущность в контекст.
        /// </summary>
        /// <param name="item">Сущность для добавления</param>
        Task AddAsync(T item);

        /// <summary>
        /// Асинхронно сохраняет изменения в базе данных.
        /// </summary>
        /// <returns>Количество затронутых записей</returns>
        Task<int> SaveChangesAsync();
    }
}
