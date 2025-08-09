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
    public class TrainerProfile: Profile
    {
        public TrainerProfile()
        {
            CreateMap<TrainerDto, Trainer>()
                .ForMember(dest => dest.Id, opt => opt.Ignore()) // معمولاً Id توسط دیتابیس تولید می‌شود
                .ReverseMap(); // اگر نیاز به مپ معکوس دارید
        }
    }
}
