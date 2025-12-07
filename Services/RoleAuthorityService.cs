using BookApi.Data.DatabaseContext;
using BookApi.Data.Dtos;
using BookApi.Data.Entities;
using BookApi.Exceptions;
using BookApi.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace BookApi.Services
{
    public class RoleAuthorityService(DatabaseContext context) : IRoleAuthorityService
    {
        private readonly DatabaseContext db = context;
        public async Task<bool> AssignAuthority(AssignAuthorityDto dto)
        {
            var role = await db.Roles.FindAsync(dto.RoleId);
            if (role == null)
                throw new NotFoundException($"Role with ID {dto.RoleId} not found");

            // ตรวจสอบว่า Authority มีอยู่จริง
            var authority = await db.Authorities.FindAsync(dto.AuthorityId);
            if (authority == null)
                throw new NotFoundException($"Authority with ID {dto.AuthorityId} not found");

            // ตรวจสอบว่า mapping มีอยู่แล้วหรือไม่
            var existing = await db.RoleAuthorities
                .FirstOrDefaultAsync(ra => ra.RoleId == dto.RoleId && ra.AuthorityId == dto.AuthorityId);

            if (existing != null)
                throw new BadRequestException("Authority is already assigned to this role");

            var roleAuthority = new RoleAuthority
            {
                RoleId = dto.RoleId,
                AuthorityId = dto.AuthorityId
            };

            await db.RoleAuthorities.AddAsync(roleAuthority);
            await db.SaveChangesAsync();

            return true;
        }
        public async Task<bool> RemoveAuthority(AssignAuthorityDto dto)
        {
            var roleAuthority = await db.RoleAuthorities
                .FirstOrDefaultAsync(ra => ra.RoleId == dto.RoleId && ra.AuthorityId == dto.AuthorityId);

            if (roleAuthority == null)
                throw new NotFoundException("Role-Authority mapping not found");

            db.RoleAuthorities.Remove(roleAuthority);
            await db.SaveChangesAsync();

            return true;
        }
        public async Task<List<Authority>> GetAuthoritiesByRole(Guid roleId)
        {
            var role = await db.Roles.FindAsync(roleId);
            if (role == null)
                throw new NotFoundException($"Role with ID {roleId} not found");

            return await db.RoleAuthorities
                .Where(ra => ra.RoleId == roleId)
                .Include(ra => ra.Authority)
                .Select(ra => ra.Authority)
                .ToListAsync();
        }
    }
}
