using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;
using UserManagement.Core.Interfaces;
using UserManagement.DataAccess.Data;

namespace UserManagement.DataAccess.Repositories
{
    public class GenericRepository<T> : IGenericRepository<T> where T : class
    {
        protected readonly AppDbContext _context;
        protected readonly DbSet<T> _dbSet;

        public GenericRepository(AppDbContext context)
        {
            _context = context;
            _dbSet = _context.Set<T>();
        }
        public async Task CreateAsync(T entity)
        {
            await _dbSet.AddAsync(entity);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(Guid id)
        {
            var existingEntity = await GetByIdAsync(id);
            if(existingEntity != null)
            {
                _dbSet.Remove(existingEntity);
                await _context.SaveChangesAsync();
            }
        }

        public async Task<IEnumerable<T>> GetAllAsync() => 
            await _dbSet.ToListAsync();


        public async Task<T?> GetByIdAsync(Guid id) => await _dbSet.FindAsync(id);


        public async Task UpdateAsync(Guid id, T entity)
        {
           _context.Entry(entity).State = EntityState.Modified;
            await _context.SaveChangesAsync();
        }
    }
}
