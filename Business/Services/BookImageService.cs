using AutoMapper;
using Core.DTOs;
using Core.Entities;
using DataAccess.Repositories;

namespace Business.Services
{
    public class BookImageService : IBookImageService
    {
        private readonly IGenericRepository<BookImage> _bookImageRepository;
        private readonly IGenericRepository<Book> _bookRepository;
        private readonly IGenericRepository<Image> _imageRepository;
        private readonly IMapper _mapper;

        public BookImageService(
            IGenericRepository<BookImage> bookImageRepository,
            IGenericRepository<Book> bookRepository,
            IGenericRepository<Image> imageRepository,
            IMapper mapper)
        {
            _bookImageRepository = bookImageRepository;
            _bookRepository = bookRepository;
            _imageRepository = imageRepository;
            _mapper = mapper;
        }

        public async Task<IEnumerable<BookImageDto>> GetAllAsync()
        {
            var bookImages = await _bookImageRepository.GetAllAsync(null);
            var bookImageDtos = new List<BookImageDto>();

            foreach (var bookImage in bookImages)
            {
                var dto = _mapper.Map<BookImageDto>(bookImage);
                
                // Book bilgisini al
                var book = await _bookRepository.GetByIdAsync(bookImage.BookId);
                dto.BookTitle = book?.Title;
                
                // Image bilgisini al
                var image = await _imageRepository.GetByIdAsync(bookImage.ImageId);
                dto.ImageUrl = image?.Url;
                
                bookImageDtos.Add(dto);
            }

            return bookImageDtos;
        }

        public async Task<BookImageDto> GetByIdAsync(Guid id)
        {
            var bookImage = await _bookImageRepository.GetByIdAsync(id);
            var dto = _mapper.Map<BookImageDto>(bookImage);
            
            // Book bilgisini al
            var book = await _bookRepository.GetByIdAsync(bookImage.BookId);
            dto.BookTitle = book?.Title;
            
            // Image bilgisini al
            var image = await _imageRepository.GetByIdAsync(bookImage.ImageId);
            dto.ImageUrl = image?.Url;
            
            return dto;
        }

        public async Task<IEnumerable<BookImageDto>> GetByBookIdAsync(Guid bookId)
        {
            var bookImages = await _bookImageRepository.GetAllAsync(bi => bi.BookId == bookId);
            var bookImageDtos = new List<BookImageDto>();

            foreach (var bookImage in bookImages)
            {
                var dto = _mapper.Map<BookImageDto>(bookImage);
                
                // Book bilgisini al
                var book = await _bookRepository.GetByIdAsync(bookImage.BookId);
                dto.BookTitle = book?.Title;
                
                // Image bilgisini al
                var image = await _imageRepository.GetByIdAsync(bookImage.ImageId);
                dto.ImageUrl = image?.Url;
                
                bookImageDtos.Add(dto);
            }

            return bookImageDtos;
        }

        public async Task<IEnumerable<BookImageDto>> GetByImageIdAsync(Guid imageId)
        {
            var bookImages = await _bookImageRepository.GetAllAsync(bi => bi.ImageId == imageId);
            var bookImageDtos = new List<BookImageDto>();

            foreach (var bookImage in bookImages)
            {
                var dto = _mapper.Map<BookImageDto>(bookImage);
                
                // Book bilgisini al
                var book = await _bookRepository.GetByIdAsync(bookImage.BookId);
                dto.BookTitle = book?.Title;
                
                // Image bilgisini al
                var image = await _imageRepository.GetByIdAsync(bookImage.ImageId);
                dto.ImageUrl = image?.Url;
                
                bookImageDtos.Add(dto);
            }

            return bookImageDtos;
        }

        public async Task<BookImageDto> CreateAsync(CreateBookImageDto createBookImageDto)
        {
            var bookImage = _mapper.Map<BookImage>(createBookImageDto);
            bookImage.CreatedDate = DateTime.UtcNow;
            
            var createdBookImage = await _bookImageRepository.AddAsync(bookImage);
            var dto = _mapper.Map<BookImageDto>(createdBookImage);
            
            // Book bilgisini al
            var book = await _bookRepository.GetByIdAsync(createdBookImage.BookId);
            dto.BookTitle = book?.Title;
            
            // Image bilgisini al
            var image = await _imageRepository.GetByIdAsync(createdBookImage.ImageId);
            dto.ImageUrl = image?.Url;
            
            return dto;
        }

        public async Task<BookImageDto> UpdateAsync(UpdateBookImageDto updateBookImageDto)
        {
            var existingBookImage = await _bookImageRepository.GetByIdAsync(updateBookImageDto.Id);
            if (existingBookImage == null)
                throw new ArgumentException("BookImage not found");

            _mapper.Map(updateBookImageDto, existingBookImage);
            existingBookImage.UpdatedDate = DateTime.UtcNow;

            var updatedBookImage = await _bookImageRepository.UpdateAsync(existingBookImage);
            var dto = _mapper.Map<BookImageDto>(updatedBookImage);
            
            // Book bilgisini al
            var book = await _bookRepository.GetByIdAsync(updatedBookImage.BookId);
            dto.BookTitle = book?.Title;
            
            // Image bilgisini al
            var image = await _imageRepository.GetByIdAsync(updatedBookImage.ImageId);
            dto.ImageUrl = image?.Url;
            
            return dto;
        }

        public async Task<bool> DeleteAsync(Guid id)
        {
            var bookImage = await _bookImageRepository.GetByIdAsync(id);
            if (bookImage == null)
                return false;

            await _bookImageRepository.DeleteAsync(bookImage);
            return true;
        }
    }
} 