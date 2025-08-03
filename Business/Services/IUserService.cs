using Core.DTOs;

namespace Business.Services
{
    public interface IUserService
    {
        Task<List<UserDto>> GetAllAsync();
        Task<UserDto> GetByIdAsync(Guid id);
        Task<UserDto> CreateAsync(CreateUserDto createUserDto);
        Task<UserDto> UpdateAsync(UpdateUserDto updateUserDto);
        Task<UserDto?> LoginAsync(string email, string password);
        Task DeleteAsync(Guid id);
    }
} 