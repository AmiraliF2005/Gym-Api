using Application.Dtos;
using Application.Services;
using Microsoft.AspNetCore.Mvc;


namespace Gym_Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class MembersController : ControllerBase
    {
        private readonly IMemberService _memberService;

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var members = await _memberService.GetAllMembersAsync();
            return Ok(members);
        }

        [HttpPost]
        public async Task<IActionResult> Add(MemberDto memberDto)
        {
            await _memberService.AddMemberAsync(memberDto);
            return CreatedAtAction(nameof(GetAll), null);
        }

        public MembersController(IMemberService memberService)
        {
            _memberService = memberService;
        }
    }
}
