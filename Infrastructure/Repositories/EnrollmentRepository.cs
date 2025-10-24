using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Application.Dtos;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories
{
    public interface IEnrollmentRepository
    {
        Task AddAsync(Enrollment enrollment);
        Task<List<Enrollment>> GetEnrollmentsByClassAsync(int classId);
    }
    public class EnrollmentRepository : IEnrollmentRepository
    {
        private readonly AppDbContext _context;

        public EnrollmentRepository(AppDbContext context) => _context = context;

        public async Task AddAsync(Enrollment enrollment)
        {
            _context.Enrollments.Add(enrollment);
            await _context.SaveChangesAsync();
        }   

        public async Task<List<Enrollment>> GetEnrollmentsByClassAsync(int classId)
        {
            return await _context.Enrollments
                .Where(e => e.ClassId == classId)
                .ToListAsync();
        }
    }
}
