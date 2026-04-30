using GroceryPlanningSystem.Data;
using GroceryPlanningSystem.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace GroceryPlanningSystem.Repositories.Implementations
{
    public class GenericRepository<T> : IGenericRepository<T> where T : class
    {
        protected readonly ApplicationDbContext _context;

        public GenericRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET ALL
        public async Task<IEnumerable<T>> GetAllAsync()
        {
            return await _context.Set<T>().ToListAsync();
        }

        // GET BY ID
        public async Task<T> GetByIdAsync(int id)
        {
            return await _context.Set<T>().FindAsync(id);
        }

        // ADD
        public async Task AddAsync(T entity)
        {
            await _context.Set<T>().AddAsync(entity);
        }

        // UPDATE
        public void Update(T entity)
        {
            _context.Set<T>().Update(entity);
        }

        // DELETE
        public void Delete(T entity)
        {
            _context.Set<T>().Remove(entity);
        }

        // SAVE
        public async Task SaveAsync()
        {
            await _context.SaveChangesAsync();
        }
    }
}