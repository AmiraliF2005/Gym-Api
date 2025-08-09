using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using Domain.Entities;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories
{
    public class ClassRepository : IClassRepository
    {
        private readonly AppDbContext _context;
        public ClassRepository(AppDbContext context)
        {
            _context = context;
        }
        public async Task AddAsync(Class entity)
        {
            await _context.Classes.AddAsync(entity);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var classEntity = await _context.Classes.FindAsync(id);
            if (classEntity == null)
            {
                throw new KeyNotFoundException($"Class with ID {id} not found.");
            }
            _context.Classes.Remove(classEntity);
            await _context.SaveChangesAsync();
        }

        public async Task<List<Class>> GatAllAsync()
        {
            return await _context.Classes.Include(c => c.Trainer).ToListAsync();
        }

        public async Task<Class> GetByIdAsync(int id)
        {
            return await _context.Classes.Include(c => c.Trainer).FirstOrDefaultAsync(c => c.Id == id);
        }

        public async Task UpdateAsync(Class entity)
        {
            _context.Classes.Update(entity);
            await _context.SaveChangesAsync();
        }
    }

    public interface IClassRepository
    {
        Task<List<Class>> GatAllAsync();
        Task<Class> GetByIdAsync(int id);
        Task AddAsync(Class entity);
        Task UpdateAsync (Class entity);
        Task DeleteAsync (int id);
    }
}
