using Application.Dtos;
using Application.Services;
using Microsoft.AspNetCore.Mvc;

namespace Gym_Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TrainersController(ITrainerService trainerService) : ControllerBase
    {
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var trainers = await trainerService.GetAllTrainerAsync();
            return Ok(trainers);
        }

        [HttpPost]
        public async Task<IActionResult> Add([FromBody] TrainerDto trainerDto)
        {
            await trainerService.AddTrainerAsync(trainerDto);
            return CreatedAtAction(nameof(GetAll), new {id = trainerDto.Id} , trainerDto);
        }

        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id)
        {
            var trainer = await trainerService.GetTrainerByIdAsync(id);
            return Ok(trainer);
        }

        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(int id , TrainerDto trainerDto)
        {
            await trainerService.UpdateTrainerAsync(id, trainerDto);
            return NoContent();
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            await trainerService.DeleteTrainerAsync(id);
            return NoContent();
        }
    }
}
