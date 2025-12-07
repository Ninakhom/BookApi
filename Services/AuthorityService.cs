using BookApi.Data.DatabaseContext;
using BookApi.Data.Dtos;
using BookApi.Data.Entities;
using BookApi.Exceptions;
using BookApi.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace BookApi.Services
{
    public class AuthorityService(DatabaseContext context) : GenericService<Authority, Guid>(context), IAuthorityService
    {
        public async Task<Authority> CreateAuthority(AuthorityDto dto)
        {
            var existing = await db.Authorities.FirstOrDefaultAsync(a => a.Key == dto.Key);
            if (existing != null)
                throw new BadRequestException($"Authority with key '{dto.Key}' already exists");

            var authority = new Authority
            {
                Id = Guid.NewGuid(),
                Key = dto.Key,
                Description = dto.Description
            };

            await db.Authorities.AddAsync(authority);
            await db.SaveChangesAsync();

            return authority;
        }
        public async Task<Authority> UpdateAuthority(Guid id, AuthorityDto dto)
        {
            var authority = await db.Authorities.FindAsync(id);
            if (authority == null)
                throw new NotFoundException($"Authority with ID {id} not found");
            var existing = await db.Authorities.FirstOrDefaultAsync(a => a.Key == dto.Key && a.Id != id);
            if (existing != null)
                throw new BadRequestException($"Authority with key '{dto.Key}' already exists");

            authority.Key = dto.Key;
            authority.Description = dto.Description;
            await db.SaveChangesAsync();

            return authority;
        }
    }
}
