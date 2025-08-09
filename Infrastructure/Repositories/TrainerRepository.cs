using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Domain.Entities;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories
{
    public class TrainerRepository(AppDbContext context) : ITrainerRepository
    {
        public async Task<List<Trainer>> GetAllAsync()
        {
            return await context.Trainers.ToListAsync();
        }

        public async Task<Trainer?> GetByIdAsync(int id)
        {
            return await context.Trainers.FindAsync(id);
        }

        public async Task AddAsync(Trainer trainer)
        {
            await context.Trainers.AddAsync(trainer);
            await context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var trainer = await GetByIdAsync(id);
            if (trainer != null)
            {
                context.Trainers.Remove(trainer);
                await context.SaveChangesAsync();
            }
        }

        public async Task UpdateAsync(Trainer trainer)
        {
            context.Trainers.Update(trainer);
            await context.SaveChangesAsync();
        }
    }
}
