using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Application.Dtos;
using AutoMapper;
using Domain.Entities;
using Infrastructure.Repositories;

namespace Application.Services
{
    public class MemberServices : IMemberService
    {
        private readonly IMemberRepository _repository;
        private readonly IMapper _mapper;

        public MemberServices(IMemberRepository repository , IMapper mapper)
        {
            _repository = repository;
            _mapper = mapper;
        }
        public async Task<List<MemberDto>> GetAllMembersAsync()
        {
            var members = await _repository.GetAllAsync();
            return _mapper.Map<List<MemberDto>>(members);
        }
        public async Task<MemberDto> GetMemberByIdAsync(int id)
        {
            var member = await _repository.GetByIdAsync(id);
            return _mapper.Map<MemberDto>(member);
        }

        public async Task AddMemberAsync(MemberDto memberDto)
        {
            var member = _mapper.Map<Member>(memberDto);
            await _repository.AddAsync(member);
        }

        public Task UpdateMemberAsync(MemberDto memberDto)
        {
            throw new NotImplementedException();
        }

        public Task DeleteMemberAsync(int id)
        {
            throw new NotImplementedException();
        }
    }
}
