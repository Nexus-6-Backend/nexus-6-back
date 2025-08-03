using AutoMapper;
using Core.DTOs;
using Core.Entities;
using DataAccess.Repositories;

namespace Business.Services
{
    public class BookmarkService : IBookmarkService
    {
        private readonly IGenericRepository<Bookmark> _bookmarkRepository;
        private readonly IMapper _mapper;

        public BookmarkService(IGenericRepository<Bookmark> bookmarkRepository, IMapper mapper)
        {
            _bookmarkRepository = bookmarkRepository;
            _mapper = mapper;
        }

        public async Task<IEnumerable<BookmarkDto>> GetAllAsync()
        {
            var bookmarks = await _bookmarkRepository.GetAllAsync(null);
            return _mapper.Map<IEnumerable<BookmarkDto>>(bookmarks);
        }

        public async Task<BookmarkDto> GetByIdAsync(Guid id)
        {
            var bookmark = await _bookmarkRepository.GetByIdAsync(id);
            return _mapper.Map<BookmarkDto>(bookmark);
        }

        public async Task<IEnumerable<BookmarkDto>> GetByUserIdAsync(Guid userId)
        {
            var bookmarks = await _bookmarkRepository.GetAllAsync(b => b.UserId == userId);
            return _mapper.Map<IEnumerable<BookmarkDto>>(bookmarks);
        }

        public async Task<BookmarkDto> GetByUserAndBookAsync(Guid userId, Guid bookId)
        {
            var bookmarks = await _bookmarkRepository.GetAllAsync(b => b.UserId == userId && b.BookId == bookId);
            var bookmark = bookmarks.FirstOrDefault();
            return _mapper.Map<BookmarkDto>(bookmark);
        }

        public async Task<BookmarkDto> CreateAsync(CreateBookmarkDto createBookmarkDto)
        {
            var bookmark = _mapper.Map<Bookmark>(createBookmarkDto);
            bookmark.CreatedDate = DateTime.UtcNow;
            bookmark.LastReadDate = DateTime.UtcNow;
            
            var createdBookmark = await _bookmarkRepository.AddAsync(bookmark);
            return _mapper.Map<BookmarkDto>(createdBookmark);
        }

        public async Task<BookmarkDto> UpdateAsync(UpdateBookmarkDto updateBookmarkDto)
        {
            var existingBookmark = await _bookmarkRepository.GetByIdAsync(updateBookmarkDto.Id);
            if (existingBookmark == null)
                throw new ArgumentException("Bookmark not found");

            _mapper.Map(updateBookmarkDto, existingBookmark);
            existingBookmark.UpdatedDate = DateTime.UtcNow;
            existingBookmark.LastReadDate = DateTime.UtcNow;

            var updatedBookmark = await _bookmarkRepository.UpdateAsync(existingBookmark);
            return _mapper.Map<BookmarkDto>(updatedBookmark);
        }

        public async Task<bool> DeleteAsync(Guid id)
        {
            var bookmark = await _bookmarkRepository.GetByIdAsync(id);
            if (bookmark == null)
                return false;

            await _bookmarkRepository.DeleteAsync(bookmark);
            return true;
        }
    }
} 