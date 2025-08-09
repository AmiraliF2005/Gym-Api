using System.Security.Claims;
using Domain.Entities;
using Infrastructure.Data;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Gym_Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ClassRegistrationController : ControllerBase
    {
        private readonly AppDbContext _context;

        public ClassRegistrationController(AppDbContext context)
        {
            _context = context;
        }

        [HttpPost]
        public async Task<IActionResult> RegisterForClass(int classId)
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (userIdClaim == null || !int.TryParse(userIdClaim, out int userId))
            {
                return Unauthorized("کاربر معتبر نیست.");
            }

            var classExists = await _context.Classes.AnyAsync(c => c.Id == classId);
            if (!classExists)
            {
                return BadRequest("دوره موردنظر وجود ندارد.");
            }

            var classEntity = await _context.Classes.FindAsync(classId);
            var currentRegistrations = await _context.ClassRegistrations.CountAsync(r => r.ClassId == classId);
            if (currentRegistrations >= classEntity.Capacity)
            {
                return BadRequest("ظرفیت دوره تکمیل شده است.");
            }

            var alreadyRegistered = await _context.ClassRegistrations
                .AnyAsync(r => r.UserId == userId && r.ClassId == classId);
            if (alreadyRegistered)
            {
                return BadRequest("شما قبلاً در این دوره ثبت‌نام کرده‌اید.");
            }

            var registration = new ClassRegisteration
            {
                UserId = userId,
                ClassId = classId,
                RegisterationDate = DateTime.UtcNow
            };

            _context.ClassRegistrations.Add(registration);
            await _context.SaveChangesAsync();

            return Ok(new { Message = $"ثبت‌نام در دوره با شناسه {classId} با موفقیت انجام شد." });
        }
    }
}
