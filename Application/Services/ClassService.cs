using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Application.Dtos;
using Domain.Entities;
using Infrastructure.Data;
using Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;

namespace Application.Services
{
    public class ClassService : IClassService
    {
        private readonly IClassRepository _classRepository;
        private readonly AppDbContext _context;
        public ClassService(IClassRepository classRepository , AppDbContext context)
        {
            _classRepository = classRepository;
            _context = context;
        }
        public async Task AddAsync(ClassDto classDto)
        {
            if (string.IsNullOrWhiteSpace(classDto.Name))
            {
                throw new ArgumentException("Class name is required.");
            }
            if (classDto.TrainerId <= 0 || !await _context.Trainers.AnyAsync(t => t.Id == classDto.TrainerId))
            {
                throw new ArgumentException("Invalid TrainerId. Trainer does not exist.");
            }
            if (string.IsNullOrWhiteSpace(classDto.TrainerName))
            {
                throw new ArgumentException("Trainer name is required.");
            }
            if (classDto.StartTime >= classDto.EndTime)
            {
                throw new ArgumentException("End time must be after start time.");
            }
            if (classDto.Capacity <= 0)
            {
                throw new ArgumentException("Capacity must be greater than zero.");
            }
            if (classDto.Price <= 0)
            {
                throw new ArgumentException("Price must be greater than zero.");
            }

            var classEntity = new Class
            {
                Name = classDto.Name,
                TrainerId = classDto.TrainerId,
                StartTime = classDto.StartTime,
                EndTime = classDto.EndTime,
                Capacity = classDto.Capacity,
                Price = (int)classDto.Price
            };
            await _classRepository.AddAsync(classEntity);
            classDto.Id = classEntity.Id;
        }

        public async Task DeleteAsync(int id)
        {
            var classEntity = await _classRepository.GetByIdAsync(id);
            if (classEntity == null)
            {
                throw new KeyNotFoundException($"Class with ID {id} not found.");
            }
            await _classRepository.DeleteAsync(id);
        }

        public async Task<List<ClassDto>> GetAllAsync()
        {
            var classes = await _classRepository.GatAllAsync();
            return classes.Select(c => new ClassDto
            {
                Id = c.Id,
                Name = c.Name,
                TrainerName = c.Trainer?.Name ?? "Unknown",
                StartTime = c.StartTime,
                EndTime = c.EndTime,
                Capacity = c.Capacity,
                Price = (int)c.Price
            }).ToList();
        }

        public async Task<ClassDto> GetByIdAsync(int id)
        {
            var classEntity = await _classRepository.GetByIdAsync(id);
            if (classEntity == null) return null;
            return new ClassDto
            {
                Id = classEntity.Id,
                Name = classEntity.Name,
                TrainerName = classEntity.Trainer?.Name ?? "Unknown",
                StartTime = classEntity.StartTime,
                EndTime = classEntity.EndTime,
                Capacity = classEntity.Capacity,
                Price = (int)classEntity.Price
            };
        }

        public async Task UpdateAsync(ClassDto classDto)
        {
            if (classDto.Id == null)
            {
                throw new ArgumentException("Class ID is required.");
            }
            if (string.IsNullOrWhiteSpace(classDto.Name))
            {
                throw new ArgumentException("Class name is required.");
            }
            if (classDto.TrainerId <= 0 || !await _context.Trainers.AnyAsync(t => t.Id == classDto.TrainerId))
            {
                throw new ArgumentException("Invalid TrainerId. Trainer does not exist.");
            }
            if (classDto.StartTime >= classDto.EndTime)
            {
                throw new ArgumentException("End time must be after start time.");
            }
            if (classDto.Capacity <= 0)
            {
                throw new ArgumentException("Capacity must be greater than zero.");
            }
            if (classDto.Price <= 0)
            {
                throw new ArgumentException("Price must be greater than zero.");
            }

            var classEntity = await _classRepository.GetByIdAsync(classDto.Id.Value);
            if (classEntity == null)
            {
                throw new KeyNotFoundException($"Class with ID {classDto.Id} not found.");
            }

            classEntity.Name = classDto.Name;
            classEntity.TrainerId = classDto.TrainerId;
            classEntity.StartTime = classDto.StartTime;
            classEntity.EndTime = classDto.EndTime;
            classEntity.Capacity = classDto.Capacity;
            classEntity.Price = Convert.ToDecimal(classDto.Price); 

            await _classRepository.UpdateAsync(classEntity);
        }
    }   

    public interface IClassService
    {
        Task<List<ClassDto>> GetAllAsync();
        Task<ClassDto> GetByIdAsync(int id);
        Task AddAsync(ClassDto classDto);
        Task DeleteAsync(int id);
        Task UpdateAsync(ClassDto classDto);
    }
}
