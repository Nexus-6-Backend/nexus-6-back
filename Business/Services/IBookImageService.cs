using Core.DTOs;

namespace Business.Services
{
    public interface IBookImageService
    {
        Task<IEnumerable<BookImageDto>> GetAllAsync();
        Task<BookImageDto> GetByIdAsync(Guid id);
        Task<IEnumerable<BookImageDto>> GetByBookIdAsync(Guid bookId);
        Task<IEnumerable<BookImageDto>> GetByImageIdAsync(Guid imageId);
        Task<BookImageDto> CreateAsync(CreateBookImageDto createBookImageDto);
        Task<BookImageDto> UpdateAsync(UpdateBookImageDto updateBookImageDto);
        Task<bool> DeleteAsync(Guid id);
    }
} 