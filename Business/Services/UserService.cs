using AutoMapper;
using Core.DTOs;
using Core.Entities;
using DataAccess.Repositories;
using Microsoft.EntityFrameworkCore;

namespace Business.Services
{
    public class UserService : IUserService
    {
        private readonly IGenericRepository<User> _userRepository;
        private readonly IMapper _mapper;

        public UserService(IGenericRepository<User> userRepository, IMapper mapper)
        {
            _userRepository = userRepository;
            _mapper = mapper;
        }

        public async Task<List<UserDto>> GetAllAsync()
        {
            var users = await _userRepository.GetAllAsync();
            return _mapper.Map<List<UserDto>>(users);
        }

        public async Task<UserDto> GetByIdAsync(Guid id)
        {
            var user = await _userRepository.GetAsync(x => x.Id == id);
            return _mapper.Map<UserDto>(user);
        }

        public async Task<UserDto> CreateAsync(CreateUserDto createUserDto)
        {
            var user = _mapper.Map<User>(createUserDto);
            user.CreatedDate = DateTime.UtcNow;
            user.IsActive = true;
            
            var createdUser = await _userRepository.AddAsync(user);
            return _mapper.Map<UserDto>(createdUser);
        }

        public async Task<UserDto> UpdateAsync(UpdateUserDto updateUserDto)
        {
            var existingUser = await _userRepository.GetAsync(x => x.Id == updateUserDto.Id);
            if (existingUser == null)
                throw new ArgumentException("User not found");

            _mapper.Map(updateUserDto, existingUser);
            existingUser.UpdatedDate = DateTime.UtcNow;

            var updatedUser = await _userRepository.UpdateAsync(existingUser);
            return _mapper.Map<UserDto>(updatedUser);
        }

        public async Task DeleteAsync(Guid id)
        {
            var user = await _userRepository.GetAsync(x => x.Id == id);
            if (user == null)
                throw new ArgumentException("User not found");

            await _userRepository.DeleteAsync(user);
        }
    }
} 