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
    public class TrainerService : ITrainerService
    {
        private readonly ITrainerRepository _repository;
        private readonly IMapper _mapper;

        public TrainerService(ITrainerRepository repository, IMapper mapper)
        {
            _repository = repository ?? throw new ArgumentNullException(nameof(repository));
            _mapper = mapper ?? throw new ArgumentNullException(nameof(mapper));
        }
        public async Task<List<TrainerDto>> GetAllTrainerAsync()
        {
            var trainers = await _repository.GetAllAsync();
            return _mapper.Map<List<TrainerDto>>(trainers);
        }

        public async Task<TrainerDto> GetTrainerByIdAsync(int id)
        {
            var trainer = await _repository.GetByIdAsync(id);
            return _mapper.Map<TrainerDto>(trainer);
        }

        public async Task AddTrainerAsync(TrainerDto trainerDto)
        {
            var trainer = _mapper.Map<Trainer>(trainerDto);
            await _repository.AddAsync(trainer);
        }

        public async Task DeleteTrainerAsync(int id)
        {
            await _repository.DeleteAsync(id);
        }

        public async Task UpdateTrainerAsync(int id, TrainerDto trainerDto)
        {
            var trainer = await _repository.GetByIdAsync(id);
            _mapper.Map(trainerDto , trainer);
            await _repository.UpdateAsync(trainer);
        }
    }
}
