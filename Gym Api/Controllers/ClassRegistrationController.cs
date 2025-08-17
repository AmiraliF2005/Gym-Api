using System.Security.Claims;
using Domain.Entities;
using Infrastructure.Data;
using Microsoft.AspNetCore.Authorization;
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


        [HttpGet("user-registrations")]
        [Authorize]
        public async Task<IActionResult> GetUserRegistrations()
        {
            try
            {
                var userId = int.Parse(User.FindFirst("UserId")?.Value);
                var registrations = await (from r in _context.ClassRegistrations
                                           join c in _context.Classes on r.ClassId equals c.Id
                                           where r.UserId == userId
                                           select new
                                           {
                                               r.Id,
                                               r.ClassId,
                                               ClassName = c.Name,
                                               Price = c.Price
                                           }).ToListAsync();
                return Ok(registrations);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error in GetUserRegistrations: {ex.Message}");
                return StatusCode(500, new { Message = "خطا در دریافت ثبت‌نام‌ها", Error = ex.Message });
            }
        }

        [HttpDelete("{id}")]
        [Authorize]
        public async Task<IActionResult> DeleteRegistration(int id)
        {
            try
            {
                var userId = int.Parse(User.FindFirst("UserId")?.Value);
                var registration = await _context.ClassRegistrations
                    .FirstOrDefaultAsync(r => r.Id == id && r.UserId == userId);
                if (registration == null)
                {
                    return NotFound("ثبت‌نام یافت نشد.");
                }
                _context.ClassRegistrations.Remove(registration);
                await _context.SaveChangesAsync();
                return NoContent();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error in DeleteRegistration: {ex.Message}");
                return StatusCode(500, new { Message = "خطا در حذف ثبت‌نام", Error = ex.Message });
            }
        }

        [HttpPost("process-payment")]
        [Authorize]
        public async Task<IActionResult> ProcessPayment([FromBody] PaymentRequest request)
        {
            try
            {
                var userId = int.Parse(User.FindFirst("UserId")?.Value);
                var registrations = await _context.ClassRegistrations
                    .Where(r => r.UserId == userId)
                    .ToListAsync();
                var total = registrations.Sum(r => r.Price);

                // اینجا باید منطق درگاه پرداخت (مثل زرین‌پال یا Stripe) پیاده‌سازی بشه
                // فعلاً فرض می‌کنیم پرداخت موفق بوده
                _context.ClassRegistrations.RemoveRange(registrations); // حذف ثبت‌نام‌ها بعد از پرداخت
                await _context.SaveChangesAsync();
                return Ok(new { Message = "پرداخت با موفقیت انجام شد.", Total = total });
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error in ProcessPayment: {ex.Message}");
                return StatusCode(500, new { Message = "خطا در پردازش پرداخت", Error = ex.Message });
            }
        }

        [HttpPost]
        public async Task<IActionResult> RegisterForClass([FromBody]int classId)
        {
            
            var userIdClaim = User.FindFirst("UserId")?.Value;
            if (string.IsNullOrEmpty(userIdClaim) || !int.TryParse(userIdClaim, out int userId) || userId <= 0)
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
    public class PaymentRequest
    {
        public string CardNumber { get; set; }
        public string CardHolderName { get; set; }
        public string ExpiryDate { get; set; }
        public string Cvv { get; set; }
    }
}
