namespace CuidapetApp.Data.Interfaces
{
    public interface IGenericRepository<Entity, TKey>
    {
        Task<Entity?> AddAsync(Entity entity);
        Task<List<Entity>?> AddRangeAsync(List<Entity> entities);
        Task<Entity?> GetById(TKey id);
        Task<List<Entity>> GetAllList();
        IQueryable<Entity> GetAllQuery();
        Task<Entity?> UpdateAsync(TKey id, Entity entity);
        Task DeleteAsync(TKey id);
    }
}
