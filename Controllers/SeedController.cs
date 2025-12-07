using BookApi.Data.DatabaseContext;
using BookApi.Data.Dtos;
using BookApi.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using BookApi.Configurations;
using BookApi.Data.Entities;

namespace BookApi.Controllers
{
    [Route("seed")]
    [ApiController]
    public class SeedController(DatabaseContext db) : ControllerBase
    {
        /// <summary>
        /// Seed ข้อมูล Authority ทั้งหมดเข้าฐานข้อมูล
        /// </summary>
        [HttpPost("authorities")]
        [AllowAnonymous] // เปิดให้ใช้ได้ตอน Dev (ควรลบหรือเพิ่ม Authorization ใน Production)
        public async Task<IActionResult> SeedAuthorities()
        {
            var existingKeys = await db.Authorities.Select(a => a.Key).ToListAsync();
            var newAuthorities = new List<Authority>();

            foreach (var (key, description) in AuthorityKeys.AllAuthorities)
            {
                if (!existingKeys.Contains(key))
                {
                    newAuthorities.Add(new Authority
                    {
                        Id = Guid.NewGuid(),
                        Key = key,
                        Description = description
                    });
                }
            }

            if (newAuthorities.Count > 0)
            {
                await db.Authorities.AddRangeAsync(newAuthorities);
                await db.SaveChangesAsync();
            }

            return Ok(new
            {
                message = "Authorities seeded successfully",
                added = newAuthorities.Count,
                total = AuthorityKeys.AllAuthorities.Length
            });
        }

        [HttpPost("admin-role")]
        [AllowAnonymous] // เปิดให้ใช้ได้ตอน Dev (ควรลบหรือเพิ่ม Authorization ใน Production)
        public async Task<IActionResult> SeedAdminRole()
        {
            // สร้างหรือหา Role Admin
            var adminRole = await db.Roles.FirstOrDefaultAsync(r => r.Name == "Admin");
            if (adminRole == null)
            {
                adminRole = new Role
                {
                    Id = Guid.NewGuid(),
                    Name = "Admin"
                };
                await db.Roles.AddAsync(adminRole);
                await db.SaveChangesAsync();
            }

            // ดึง Authority ทั้งหมด
            var allAuthorities = await db.Authorities.ToListAsync();
            var existingAssignments = await db.RoleAuthorities
                .Where(ra => ra.RoleId == adminRole.Id)
                .Select(ra => ra.AuthorityId)
                .ToListAsync();

            // กำหนด Authority ที่ยังไม่มี
            var newAssignments = new List<RoleAuthority>();
            foreach (var authority in allAuthorities)
            {
                if (!existingAssignments.Contains(authority.Id))
                {
                    newAssignments.Add(new RoleAuthority
                    {
                        RoleId = adminRole.Id,
                        AuthorityId = authority.Id
                    });
                }
            }

            if (newAssignments.Count > 0)
            {
                await db.RoleAuthorities.AddRangeAsync(newAssignments);
                await db.SaveChangesAsync();
            }

            return Ok(new
            {
                message = "Admin role seeded with all authorities",
                roleId = adminRole.Id,
                assignedAuthorities = newAssignments.Count,
                totalAuthorities = allAuthorities.Count
            });
        }
    }
}
