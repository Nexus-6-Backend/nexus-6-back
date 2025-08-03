using Core.DTOs;

namespace Business.Services
{
    public interface IExerciseService
    {
        Task<IEnumerable<ExerciseDto>> GetAllAsync();
        Task<ExerciseDto> GetByIdAsync(Guid id);
        Task<IEnumerable<ExerciseDto>> GetByUserIdAsync(Guid userId);
        Task<IEnumerable<ExerciseDto>> GetByExerciseTypeAsync(string exerciseType);
        Task<ExerciseDto> CreateAsync(CreateExerciseDto createExerciseDto);
        Task<ExerciseDto> UpdateAsync(UpdateExerciseDto updateExerciseDto);
        Task<bool> DeleteAsync(Guid id);
    }
} 