using BookApi.Configurations;
using BookApi.Data.Models;
using BookApi.Services.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace BookApi.Controllers
{
    [Route("authors")]
    [ApiController]
    public class AuthorController (IAuthorService authorService): ControllerBase
    {
        [RequireAuthority("Author:Read")]
        [HttpGet]
        public async Task<IActionResult> GetAll([FromQuery] Filter filter)=>Ok(await authorService.GetAllAsync(filter));
        [RequireAuthority("Author:Read")]
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id) => Ok(await authorService.GetByIdAsync(id));
    }
}
