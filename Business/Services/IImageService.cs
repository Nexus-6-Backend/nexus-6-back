using Core.DTOs;

namespace Business.Services
{
    public interface IImageService
    {
        Task<List<ImageDto>> GetAllAsync();
        Task<ImageDto> GetByIdAsync(Guid id);
        Task<List<ImageDto>> GetByTypeAsync(int type);
        Task<ImageDto> CreateAsync(CreateImageDto createImageDto);
        Task<ImageDto> UpdateAsync(UpdateImageDto updateImageDto);
        Task DeleteAsync(Guid id);
    }
} 