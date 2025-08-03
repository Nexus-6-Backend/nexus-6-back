using Core.DTOs;

namespace Business.Services
{
    public interface IBookService
    {
        Task<IEnumerable<BookDto>> GetAllAsync();
        Task<BookDto> GetByIdAsync(Guid id);
        Task<IEnumerable<BookDto>> GetByLanguageAsync(string language);
        Task<BookDto> CreateAsync(CreateBookDto createBookDto);
        Task<BookDto> UpdateAsync(UpdateBookDto updateBookDto);
        Task<bool> DeleteAsync(Guid id);
    }
} 