using Core.DTOs;

namespace Business.Services
{
    public interface ITranslationService
    {
        Task<IEnumerable<TranslationDto>> GetAllAsync();
        Task<TranslationDto> GetByIdAsync(Guid id);
        Task<IEnumerable<TranslationDto>> GetByUserIdAsync(Guid userId);
        Task<TranslationDto> CreateAsync(CreateTranslationDto createTranslationDto);
        Task<TranslationDto> UpdateAsync(UpdateTranslationDto updateTranslationDto);
        Task<bool> DeleteAsync(Guid id);
    }
} 