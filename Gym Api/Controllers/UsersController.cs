using Microsoft.AspNetCore.Mvc;

namespace Gym_Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class UsersController : ControllerBase
    {
        [HttpGet]
        public IActionResult GetUsers()
        {
            var users = new[] { "Ali", "Reza", "Maryam" };
            return Ok(users);
        }
    }
}
