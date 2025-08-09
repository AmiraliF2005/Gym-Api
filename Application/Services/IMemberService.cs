using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Application.Dtos;

namespace Application.Services
{
    public interface IMemberService
    {
        Task<List<MemberDto>> GetAllMembersAsync();
        Task<MemberDto> GetMemberByIdAsync(int id);
        Task AddMemberAsync(MemberDto memberDto);
        Task UpdateMemberAsync(MemberDto memberDto);
        Task DeleteMemberAsync(int id);
    }
}
