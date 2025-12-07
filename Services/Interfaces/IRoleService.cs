using BookApi.Data.Dtos;
using BookApi.Data.Entities;
using BookApi.Data.Models;

namespace BookApi.Services.Interfaces
{
    public interface IRoleService : IGenericService<Role, Guid>
    {

        Task<RoleDetailView> GetRoleWithAuthorities(Guid id);
        Task<Role> CreateRole(RoleDto dto);
        Task<Role> UpdateRole(Guid id, RoleDto dto);
    }
}
