namespace FitnessDiaryAPI.Repositories;

public interface IRepository<T> where T : class
{
    //получение сущности по ID
    Task<T?> GetByIdAsync(int id);

    //получение всех сущностей
    Task<IEnumerable<T>> GetAllAsync();

    //добавление новой сущности
    Task AddAsync(T entity);

    //обновление данных существующей сущности
    Task UpdateAsync(T entity);

    //удаление сущности
    Task RemoveAsync(T entity);
}