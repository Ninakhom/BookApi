using BookApi.Configurations;
using BookApi.Data.Dtos;
using BookApi.Data.Models;
using BookApi.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BookApi.Controllers
{
    [Route("roles")]
    [ApiController]
    [Authorize]
    public class RoleController(IRoleService roleService) : ControllerBase
    {
        [HttpGet]
        [RequireAuthority("Role:Read")]
        public async Task<IActionResult> GetAll([FromQuery] Filter filter)
            => Ok(await roleService.GetAllAsync(filter));

        [HttpGet("{id}")]
        [RequireAuthority("Role:Read")]
        public async Task<IActionResult> GetById(Guid id)
            => Ok(await roleService.GetRoleWithAuthorities(id));

        [HttpPost]
        [RequireAuthority("Role:Create")]
        public async Task<IActionResult> Create([FromBody] RoleDto dto)
        {
            var role = await roleService.CreateRole(dto);
            return Created($"/roles/{role.Id}", role);
        }

        [HttpPut("{id}")]
        [RequireAuthority("Role:Update")]
        public async Task<IActionResult> Update(Guid id, [FromBody] RoleDto dto)
        {
            var role = await roleService.UpdateRole(id, dto);
            return Ok(role);
        }

        [HttpDelete("{id}")]
        [RequireAuthority("Role:Delete")]
        public async Task<IActionResult> Delete(Guid id)
        {
            await roleService.DeleteByIdAsync(id);
            return NoContent();
        }
    }
}
