using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Application.Dtos;
using AutoMapper;
using Domain.Entities;

namespace Application.Mapping
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            CreateMap<TrainerDto, Trainer>();
            CreateMap<Trainer, TrainerDto>();
            CreateMap<Member, MemberDto>().ReverseMap();
            CreateMap<ClassDto, Class>()
                .ForMember(dest => dest.Trainer, opt => opt.Ignore());
        }
    }
}
