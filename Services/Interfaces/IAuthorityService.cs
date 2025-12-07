using BookApi.Data.Dtos;
using BookApi.Data.Entities;

namespace BookApi.Services.Interfaces
{
    public interface IAuthorityService : IGenericService<Authority, Guid>
    {
        Task<Authority> CreateAuthority(AuthorityDto dto);
        Task<Authority> UpdateAuthority(Guid id, AuthorityDto dto);
    }
}
