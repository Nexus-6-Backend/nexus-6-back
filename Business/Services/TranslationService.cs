using AutoMapper;
using Core.DTOs;
using Core.Entities;
using DataAccess.Repositories;
using Microsoft.EntityFrameworkCore;

namespace Business.Services
{
    public class TranslationService : ITranslationService
    {
        private readonly IGenericRepository<Translation> _translationRepository;
        private readonly IMapper _mapper;

        public TranslationService(IGenericRepository<Translation> translationRepository, IMapper mapper)
        {
            _translationRepository = translationRepository;
            _mapper = mapper;
        }

        public async Task<IEnumerable<TranslationDto>> GetAllAsync()
        {
            var translations = await _translationRepository.GetAllAsync(null);
            return _mapper.Map<IEnumerable<TranslationDto>>(translations);
        }

        public async Task<TranslationDto> GetByIdAsync(Guid id)
        {
            var translation = await _translationRepository.GetByIdAsync(id);
            return _mapper.Map<TranslationDto>(translation);
        }

        public async Task<IEnumerable<TranslationDto>> GetByUserIdAsync(Guid userId)
        {
            var translations = await _translationRepository.GetAllAsync(t => t.UserId == userId);
            return _mapper.Map<IEnumerable<TranslationDto>>(translations);
        }

        public async Task<TranslationDto> CreateAsync(CreateTranslationDto createTranslationDto)
        {
            var translation = _mapper.Map<Translation>(createTranslationDto);
            translation.CreatedDate = DateTime.UtcNow;
            
            var createdTranslation = await _translationRepository.AddAsync(translation);
            return _mapper.Map<TranslationDto>(createdTranslation);
        }

        public async Task<TranslationDto> UpdateAsync(UpdateTranslationDto updateTranslationDto)
        {
            var existingTranslation = await _translationRepository.GetByIdAsync(updateTranslationDto.Id);
            if (existingTranslation == null)
                throw new ArgumentException("Translation not found");

            _mapper.Map(updateTranslationDto, existingTranslation);
            existingTranslation.UpdatedDate = DateTime.UtcNow;

            var updatedTranslation = await _translationRepository.UpdateAsync(existingTranslation);
            return _mapper.Map<TranslationDto>(updatedTranslation);
        }

        public async Task<bool> DeleteAsync(Guid id)
        {
            var translation = await _translationRepository.GetByIdAsync(id);
            if (translation == null)
                return false;

            await _translationRepository.DeleteAsync(translation);
            return true;
        }
    }
} 