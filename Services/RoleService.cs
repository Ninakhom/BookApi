using BookApi.Data.DatabaseContext;
using BookApi.Data.Dtos;
using BookApi.Data.Entities;
using BookApi.Data.Models;
using BookApi.Exceptions;
using BookApi.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace BookApi.Services
{
    public class RoleService(DatabaseContext context) : GenericService<Role, Guid>(context), IRoleService
    {
        public async Task<RoleDetailView> GetRoleWithAuthorities(Guid id)
        {
            var role = await db.Roles
                .Include(r => r.RoleAuthorities)
                    .ThenInclude(ra => ra.Authority)
                .FirstOrDefaultAsync(r => r.Id == id);

            if (role == null)
                throw new NotFoundException($"Role with ID {id} not found");

            return new RoleDetailView
            {
                Id = role.Id,
                Name = role.Name,
                Authorities = role.RoleAuthorities.Select(ra => new AuthorityView
                {
                    Id = ra.Authority.Id,
                    Key = ra.Authority.Key,
                    Description = ra.Authority.Description
                }).ToList()
            };
        }
        public async Task<Role> CreateRole(RoleDto dto)
        {
            var existing = await db.Roles.FirstOrDefaultAsync(r => r.Name == dto.Name);
            if (existing != null)
                throw new BadRequestException($"Role with name '{dto.Name}' already exists");

            var role = new Role
            {
                Id = Guid.NewGuid(),
                Name = dto.Name
            };

            await db.Roles.AddAsync(role);
            await db.SaveChangesAsync();

            return role;
        }
        public async Task<Role> UpdateRole(Guid id, RoleDto dto)
        {
            var role = await db.Roles.FindAsync(id);
            if (role == null)
                throw new NotFoundException($"Role with ID {id} not found");
            var existing = await db.Roles.FirstOrDefaultAsync(r => r.Name == dto.Name && r.Id != id);
            if (existing != null)
                throw new BadRequestException($"Role with name '{dto.Name}' already exists");

            role.Name = dto.Name;
            await db.SaveChangesAsync();

            return role;
        }
    }
}
