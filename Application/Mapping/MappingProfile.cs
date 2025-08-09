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
            // اگر لازم داری، برعکسش هم تعریف کن:
            CreateMap<Trainer, TrainerDto>();
            CreateMap<ClassDto, Class>()
                .ForMember(dest => dest.Trainer, opt => opt.Ignore());
        }
    }
}
