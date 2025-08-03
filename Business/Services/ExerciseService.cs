using AutoMapper;
using Core.DTOs;
using Core.Entities;
using DataAccess.Repositories;

namespace Business.Services
{
    public class ExerciseService : IExerciseService
    {
        private readonly IGenericRepository<Exercise> _exerciseRepository;
        private readonly IMapper _mapper;

        public ExerciseService(IGenericRepository<Exercise> exerciseRepository, IMapper mapper)
        {
            _exerciseRepository = exerciseRepository;
            _mapper = mapper;
        }

        public async Task<IEnumerable<ExerciseDto>> GetAllAsync()
        {
            var exercises = await _exerciseRepository.GetAllAsync(null);
            return _mapper.Map<IEnumerable<ExerciseDto>>(exercises);
        }

        public async Task<ExerciseDto> GetByIdAsync(Guid id)
        {
            var exercise = await _exerciseRepository.GetByIdAsync(id);
            return _mapper.Map<ExerciseDto>(exercise);
        }

        public async Task<IEnumerable<ExerciseDto>> GetByUserIdAsync(Guid userId)
        {
            var exercises = await _exerciseRepository.GetAllAsync(e => e.UserId == userId);
            return _mapper.Map<IEnumerable<ExerciseDto>>(exercises);
        }

        public async Task<IEnumerable<ExerciseDto>> GetByExerciseTypeAsync(string exerciseType)
        {
            var exercises = await _exerciseRepository.GetAllAsync(e => e.ExerciseType.Equals(exerciseType, StringComparison.OrdinalIgnoreCase));
            return _mapper.Map<IEnumerable<ExerciseDto>>(exercises);
        }

        public async Task<ExerciseDto> CreateAsync(CreateExerciseDto createExerciseDto)
        {
            var exercise = _mapper.Map<Exercise>(createExerciseDto);
            exercise.CreatedDate = DateTime.UtcNow;
            
            var createdExercise = await _exerciseRepository.AddAsync(exercise);
            return _mapper.Map<ExerciseDto>(createdExercise);
        }

        public async Task<ExerciseDto> UpdateAsync(UpdateExerciseDto updateExerciseDto)
        {
            var existingExercise = await _exerciseRepository.GetByIdAsync(updateExerciseDto.Id);
            if (existingExercise == null)
                throw new ArgumentException("Exercise not found");

            _mapper.Map(updateExerciseDto, existingExercise);
            existingExercise.UpdatedDate = DateTime.UtcNow;

            var updatedExercise = await _exerciseRepository.UpdateAsync(existingExercise);
            return _mapper.Map<ExerciseDto>(updatedExercise);
        }

        public async Task<bool> DeleteAsync(Guid id)
        {
            var exercise = await _exerciseRepository.GetByIdAsync(id);
            if (exercise == null)
                return false;

            await _exerciseRepository.DeleteAsync(exercise);
            return true;
        }
    }
} 