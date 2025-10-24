using Application.Dtos;
using Application.Services;
using Microsoft.AspNetCore.Mvc;

namespace Gym_Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ClassController : ControllerBase
    {
        private readonly ClassService _classService;

        public ClassController(ClassService classService)
        {
            _classService = classService;
        }

        [HttpGet]
        public async Task<ActionResult<List<ClassDto>>> GetAll()
        {
            return await _classService.GetAllAsync();
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<ClassDto>> GetById(int id)
        {
            var classDto = await _classService.GetByIdAsync(id);
            if (classDto == null) return NotFound();
            return classDto;
        }

        [HttpPost]
        public async Task<ActionResult> Create(ClassDto classDto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            await _classService.AddAsync(classDto);
            return CreatedAtAction(nameof(GetById), new { id = classDto.Id }, classDto);
        }
        [HttpPut("{id:int}")]
        public async Task<ActionResult> Update(int id, [FromBody] ClassDto classDto)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }
                classDto.Id = id;
                await _classService.UpdateAsync(classDto);
                return NoContent();
            }
            catch (KeyNotFoundException)
            {
                return NotFound();
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { error = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = $"Internal server error: {ex.Message}" });
            }
        }
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                await _classService.DeleteAsync(id);
                return NoContent(); // کد 204 برای حذف موفق
            }
            catch (KeyNotFoundException)
            {
                return NotFound(); 
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}"); // کد 500 برای خطاهای غیرمنتظره
            }
        }

        [HttpPost("check-availability")]
        public async Task<IActionResult> CheckAvailability([FromBody] ClassAvailabilityRequest request)
        {
            var isAvailable = await _classService.CheckClassAvailabilityAsync(request);
            return Ok(isAvailable);
        }

        [HttpPost("enroll")]
        public async Task<IActionResult> Enroll([FromBody] EnrollmentRequestDto request)
        {
            await _classService.EnrollMemberAsync(request);
            return Ok();
        }
    }
}
