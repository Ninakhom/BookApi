using BookApi.Configurations;
using BookApi.Data.Dtos;
using BookApi.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BookApi.Controllers
{
    [Route("roleauthorities")]
    [ApiController]
    [Authorize]
    public class RoleAuthorityController(IRoleAuthorityService roleAuthorityService) : ControllerBase
    {
        [HttpPost]
        [RequireAuthority("RoleAuthority:Assign")]
        public async Task<IActionResult> AssignAuthority([FromBody] AssignAuthorityDto dto)
        {
            await roleAuthorityService.AssignAuthority(dto);
            return Ok(new { message = "Authority assigned successfully" });
        }

        [HttpDelete]
        [RequireAuthority("RoleAuthority:Remove")]
        public async Task<IActionResult> RemoveAuthority([FromBody] AssignAuthorityDto dto)
        {
            await roleAuthorityService.RemoveAuthority(dto);
            return Ok(new { message = "Authority removed successfully" });
        }

        [HttpGet("{roleId}")]
        [RequireAuthority("RoleAuthority:Read")]
        public async Task<IActionResult> GetAuthoritiesByRole(Guid roleId)
            => Ok(await roleAuthorityService.GetAuthoritiesByRole(roleId));
    }
}
