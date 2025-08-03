using AutoMapper;
using Core.DTOs;
using Core.Entities;
using DataAccess.Repositories;

namespace Business.Services
{
    public class ImageService : IImageService
    {
        private readonly IGenericRepository<Image> _imageRepository;
        private readonly IMapper _mapper;

        public ImageService(IGenericRepository<Image> imageRepository, IMapper mapper)
        {
            _imageRepository = imageRepository;
            _mapper = mapper;
        }

        public async Task<List<ImageDto>> GetAllAsync()
        {
            var images = await _imageRepository.GetAllAsync();
            return _mapper.Map<List<ImageDto>>(images);
        }

        public async Task<ImageDto> GetByIdAsync(Guid id)
        {
            var image = await _imageRepository.GetAsync(x => x.Id == id);
            return _mapper.Map<ImageDto>(image);
        }

        public async Task<List<ImageDto>> GetByTypeAsync(int type)
        {
            var images = await _imageRepository.GetAllAsync(x => x.Type == type);
            return _mapper.Map<List<ImageDto>>(images);
        }

        public async Task<ImageDto> CreateAsync(CreateImageDto createImageDto)
        {
            var image = _mapper.Map<Image>(createImageDto);
            image.CreatedDate = DateTime.UtcNow;
            
            var createdImage = await _imageRepository.AddAsync(image);
            return _mapper.Map<ImageDto>(createdImage);
        }

        public async Task<ImageDto> UpdateAsync(UpdateImageDto updateImageDto)
        {
            var existingImage = await _imageRepository.GetAsync(x => x.Id == updateImageDto.Id);
            if (existingImage == null)
                throw new ArgumentException("Image not found");

            _mapper.Map(updateImageDto, existingImage);
            existingImage.UpdatedDate = DateTime.UtcNow;

            var updatedImage = await _imageRepository.UpdateAsync(existingImage);
            return _mapper.Map<ImageDto>(updatedImage);
        }

        public async Task DeleteAsync(Guid id)
        {
            var image = await _imageRepository.GetAsync(x => x.Id == id);
            if (image == null)
                throw new ArgumentException("Image not found");

            await _imageRepository.DeleteAsync(image);
        }
    }
} 