using BookApi.Configurations;
using BookApi.Data.Dtos;
using BookApi.Data.Models;
using BookApi.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BookApi.Controllers
{
    [Route("authorities")]
    [ApiController]
    [Authorize]
    public class AuthorityController(IAuthorityService authorityService) : ControllerBase
    {
        [HttpGet]
        [RequireAuthority("Authority:Read")]
        public async Task<IActionResult> GetAll([FromQuery] Filter filter)
            => Ok(await authorityService.GetAllAsync(filter));

        [HttpGet("{id}")]
        [RequireAuthority("Authority:Read")]
        public async Task<IActionResult> GetById(Guid id)
            => Ok(await authorityService.GetByIdAsync(id));

        [HttpPost]
        [RequireAuthority("Authority:Create")]
        public async Task<IActionResult> Create([FromBody] AuthorityDto dto)
        {
            var authority = await authorityService.CreateAuthority(dto);
            return Created($"/authorities/{authority.Id}", authority);
        }

        [HttpPut("{id}")]
        [RequireAuthority("Authority:Update")]
        public async Task<IActionResult> Update(Guid id, [FromBody] AuthorityDto dto)
        {
            var authority = await authorityService.UpdateAuthority(id, dto);
            return Ok(authority);
        }

        [HttpDelete("{id}")]
        [RequireAuthority("Authority:Delete")]
        public async Task<IActionResult> Delete(Guid id)
        {
            await authorityService.DeleteByIdAsync(id);
            return NoContent();
        }
    }
}
