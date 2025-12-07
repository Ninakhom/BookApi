using BookApi.Data.Dtos;
using BookApi.Data.Entities;

namespace BookApi.Services.Interfaces
{
    public interface IRoleAuthorityService
    {
        Task<bool> AssignAuthority(AssignAuthorityDto dto);
        Task<bool> RemoveAuthority(AssignAuthorityDto dto);
        Task<List<Authority>> GetAuthoritiesByRole(Guid roleId);
    }
}
