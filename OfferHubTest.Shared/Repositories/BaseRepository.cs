using Microsoft.EntityFrameworkCore;
using OfferHubTest.Entities.Interfaces;
using OfferHubTest.Shared.Interfaces;
using AutoMapper.QueryableExtensions;
using AutoMapper;

namespace OfferHubTest.Shared.Repositories
{
    /// <summary>
    /// Базовый репозиторий, реализующий общие CRUD-операции с маппингом сущностей в DTO через AutoMapper.
    /// </summary>
    /// <typeparam name="T">Тип сущности базы данных</typeparam>
    public abstract class BaseRepository<T> : IBaseRepository<T> where T : class
    {
        protected readonly IOfferDbContext _offerDbContext;
        private readonly IMapper _mapper;
        private readonly DbSet<T> _dbSet;

        protected BaseRepository(IOfferDbContext offerDbContext, IMapper mapper)
        {
            _offerDbContext = offerDbContext ?? throw new ArgumentNullException(nameof(offerDbContext));
            _mapper = mapper ?? throw new ArgumentNullException(nameof(mapper));
            _dbSet = _offerDbContext.Set<T>();
        }

        /// <summary>
        /// Асинхронно добавляет сущность в контекст.
        /// </summary>
        /// <param name="item">Добавляемая сущность</param>
        public async Task AddAsync(T item) =>
            await _dbSet.AddAsync(item);

        /// <summary>
        /// Асинхронно получает все записи, автоматически отображая их в указанную DTO-модель.
        /// </summary>
        /// <typeparam name="TDto">Тип целевого DTO</typeparam>
        /// <returns>Список DTO, соответствующих сущностям</returns>
        public async Task<IEnumerable<TDto>> GetAllAsync<TDto>() =>
            await _dbSet
            .ProjectTo<TDto>(_mapper.ConfigurationProvider)
            .ToListAsync();

        /// <summary>
        /// Асинхронно получает запись по идентификатору с проекцией в указанный тип DTO.
        /// </summary>
        /// <typeparam name="TDto">Тип DTO, в который будет преобразована сущность</typeparam>
        /// <param name="id">Идентификатор записи</param>
        /// <returns>DTO или null, если запись не найдена</returns>
        public async Task<TDto?> GetByIdAsync<TDto>(int id) =>
            await _dbSet
            .Where(e => EF.Property<int>(e, "Id") == id)
            .ProjectTo<TDto>(_mapper.ConfigurationProvider)
            .FirstOrDefaultAsync();

        /// <summary>
        /// Асинхронно сохраняет изменения в базе данных.
        /// </summary>
        /// <returns>Количество затронутых записей</returns>
        public async Task<int> SaveChangesAsync() =>
            await _offerDbContext.SaveChangesAsync();
    }
}
