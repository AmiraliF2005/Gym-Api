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
    public class MemberRepository(AppDbContext context) : IMemberRepository
    {
        public async Task<List<Member>> GetAllAsync()
        {
            return await context.Members.ToListAsync();
        }

        public async Task<Member?> GetByIdAsync(int id)
        {
            return await context.Members.FindAsync(id);
        }

        public async Task AddAsync(Member member)
        {
            await context.Members.AddAsync(member);
            await context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var member = await GetByIdAsync(id);
            if (member != null)
            {
                context.Members.Remove(member);
                await context.SaveChangesAsync();
            }
        }

        public async Task UpdateAsync(Member member)
        {
            context.Members.Update(member);
            await context.SaveChangesAsync();
        }

        public async Task<List<Class>> GetMemberClassesAsync(int memberId)
        {
            return await context.Members
                .Where(m => m.Id == memberId)
                .SelectMany(m => m.Classes)
                .ToListAsync();
        }
    }
}
