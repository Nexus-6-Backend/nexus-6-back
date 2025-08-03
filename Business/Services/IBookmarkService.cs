using Core.DTOs;

namespace Business.Services
{
    public interface IBookmarkService
    {
        Task<IEnumerable<BookmarkDto>> GetAllAsync();
        Task<BookmarkDto> GetByIdAsync(Guid id);
        Task<IEnumerable<BookmarkDto>> GetByUserIdAsync(Guid userId);
        Task<BookmarkDto> GetByUserAndBookAsync(Guid userId, Guid bookId);
        Task<BookmarkDto> CreateAsync(CreateBookmarkDto createBookmarkDto);
        Task<BookmarkDto> UpdateAsync(UpdateBookmarkDto updateBookmarkDto);
        Task<bool> DeleteAsync(Guid id);
    }
} 