using CuidapetApp.Data.Context;
using CuidapetApp.Data.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace CuidapetApp.Data.Repositories
{
    public class GenericRepository<Entity, TKey> : IGenericRepository<Entity, TKey> where Entity : class
    {
        protected readonly CuidapetContext _context;

        public GenericRepository(CuidapetContext context)
        {
            _context = context;
        }

        public virtual async Task<Entity?> AddAsync(Entity entity)
        {
            await _context.Set<Entity>().AddAsync(entity);
            await _context.SaveChangesAsync();
            return entity;
        }

        public virtual async Task<List<Entity>?> AddRangeAsync(List<Entity> entities)
        {
            await _context.Set<Entity>().AddRangeAsync(entities);
            await _context.SaveChangesAsync();
            return entities;
        }

        public virtual async Task<Entity?> GetById(TKey id)
        {
            return await _context.Set<Entity>().FindAsync(id);
        }

        public virtual async Task<List<Entity>> GetAllList()
        {
            return await _context.Set<Entity>().ToListAsync();
        }

        public virtual IQueryable<Entity> GetAllQuery()
        {
            return _context.Set<Entity>().AsQueryable();
        }

        public virtual async Task<Entity?> UpdateAsync(TKey id, Entity entity)
        {
            var entry = await _context.Set<Entity>().FindAsync(id);
            if (entry is null) return null;

            _context.Entry(entry).CurrentValues.SetValues(entity);
            await _context.SaveChangesAsync();
            return entry;
        }

        public virtual async Task DeleteAsync(TKey id)
        {
            var entity = await _context.Set<Entity>().FindAsync(id);
            if (entity is null) return;

            _context.Set<Entity>().Remove(entity);
            await _context.SaveChangesAsync();
        }
    }
}
