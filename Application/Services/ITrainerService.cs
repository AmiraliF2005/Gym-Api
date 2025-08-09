using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Application.Dtos;

namespace Application.Services
{
    public interface ITrainerService
    {
        Task<List<TrainerDto>> GetAllTrainerAsync();
        Task<TrainerDto> GetTrainerByIdAsync(int id);
        Task AddTrainerAsync(TrainerDto trainer);
        Task DeleteTrainerAsync(int id);
        Task UpdateTrainerAsync(int id ,TrainerDto trainerDto);
    }
}
