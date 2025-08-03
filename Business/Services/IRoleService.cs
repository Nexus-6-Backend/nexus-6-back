using Core.DTOs;

namespace Business.Services
{
    public interface IRoleService
    {
        Task<List<RoleDto>> GetAllAsync();
        Task<RoleDto> GetByIdAsync(Guid id);
        Task<RoleDto> CreateAsync(CreateRoleDto createRoleDto);
        Task<RoleDto> UpdateAsync(UpdateRoleDto updateRoleDto);
        Task DeleteAsync(Guid id);
    }
} 