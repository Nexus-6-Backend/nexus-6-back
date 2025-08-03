using AutoMapper;
using Core.DTOs;
using Core.Entities;
using DataAccess.Repositories;

namespace Business.Services
{
    public class BookService : IBookService
    {
        private readonly IGenericRepository<Book> _bookRepository;
        private readonly IMapper _mapper;

        public BookService(IGenericRepository<Book> bookRepository, IMapper mapper)
        {
            _bookRepository = bookRepository;
            _mapper = mapper;
        }

        public async Task<IEnumerable<BookDto>> GetAllAsync()
        {
            var books = await _bookRepository.GetAllAsync(null);
            return _mapper.Map<IEnumerable<BookDto>>(books);
        }

        public async Task<BookDto> GetByIdAsync(Guid id)
        {
            var book = await _bookRepository.GetByIdAsync(id);
            return _mapper.Map<BookDto>(book);
        }

        public async Task<IEnumerable<BookDto>> GetByLanguageAsync(string language)
        {
            var books = await _bookRepository.GetAllAsync(b => b.Language.Equals(language, StringComparison.OrdinalIgnoreCase));
            return _mapper.Map<IEnumerable<BookDto>>(books);
        }

        public async Task<BookDto> CreateAsync(CreateBookDto createBookDto)
        {
            var book = _mapper.Map<Book>(createBookDto);
            book.CreatedDate = DateTime.UtcNow;
            
            var createdBook = await _bookRepository.AddAsync(book);
            return _mapper.Map<BookDto>(createdBook);
        }

        public async Task<BookDto> UpdateAsync(UpdateBookDto updateBookDto)
        {
            var existingBook = await _bookRepository.GetByIdAsync(updateBookDto.Id);
            if (existingBook == null)
                throw new ArgumentException("Book not found");

            _mapper.Map(updateBookDto, existingBook);
            existingBook.UpdatedDate = DateTime.UtcNow;

            var updatedBook = await _bookRepository.UpdateAsync(existingBook);
            return _mapper.Map<BookDto>(updatedBook);
        }

        public async Task<bool> DeleteAsync(Guid id)
        {
            var book = await _bookRepository.GetByIdAsync(id);
            if (book == null)
                return false;

            await _bookRepository.DeleteAsync(book);
            return true;
        }
    }
} 