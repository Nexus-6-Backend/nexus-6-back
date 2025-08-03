using AutoMapper;
using Core.DTOs;
using Core.Entities;
using DataAccess.Repositories;

namespace Business.Services
{
    public class RoleService : IRoleService
    {
        private readonly IGenericRepository<Role> _roleRepository;
        private readonly IMapper _mapper;

        public RoleService(IGenericRepository<Role> roleRepository, IMapper mapper)
        {
            _roleRepository = roleRepository;
            _mapper = mapper;
        }

        public async Task<List<RoleDto>> GetAllAsync()
        {
            var roles = await _roleRepository.GetAllAsync();
            return _mapper.Map<List<RoleDto>>(roles);
        }

        public async Task<RoleDto> GetByIdAsync(Guid id)
        {
            var role = await _roleRepository.GetAsync(x => x.Id == id);
            return _mapper.Map<RoleDto>(role);
        }

        public async Task<RoleDto> CreateAsync(CreateRoleDto createRoleDto)
        {
            var role = _mapper.Map<Role>(createRoleDto);
            role.CreatedDate = DateTime.UtcNow;
            
            var createdRole = await _roleRepository.AddAsync(role);
            return _mapper.Map<RoleDto>(createdRole);
        }

        public async Task<RoleDto> UpdateAsync(UpdateRoleDto updateRoleDto)
        {
            var existingRole = await _roleRepository.GetAsync(x => x.Id == updateRoleDto.Id);
            if (existingRole == null)
                throw new ArgumentException("Role not found");

            _mapper.Map(updateRoleDto, existingRole);
            existingRole.UpdatedDate = DateTime.UtcNow;

            var updatedRole = await _roleRepository.UpdateAsync(existingRole);
            return _mapper.Map<RoleDto>(updatedRole);
        }

        public async Task DeleteAsync(Guid id)
        {
            var role = await _roleRepository.GetAsync(x => x.Id == id);
            if (role == null)
                throw new ArgumentException("Role not found");

            await _roleRepository.DeleteAsync(role);
        }
    }
} 