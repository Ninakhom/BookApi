using BookApi.Data.Dtos;
using BookApi.Data.Entities;
using BookApi.Data.Models;
using BookApi.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BookApi.Controllers
{
    [Route("account")]
    [ApiController]
    public class UserAccountController(IUserService userService) : ControllerBase
    {
        [AllowAnonymous]
        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] Login loginUser)
        {
            User? user = await userService.Login(loginUser);

            if (user is null) return Unauthorized("Invalid username or password");

            string jwtToken = userService.GenerateJwtToken(user);

            Guid refreshToken = await userService.GenerateRefreshToken(user, "");

            Response.Headers.Append("Jwt-Token", jwtToken);
            Response.Headers.Append("Refresh-Token", refreshToken.ToString());
            return Ok(user);

        }

        /// <summary>
        /// สมัครสมาชิกใหม่
        /// </summary>
        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] UserDto dto)
        {
            var result = await userService.Register(dto);
            return Created($"/users/{result.Id}", result);
        }


        [HttpGet("refresh/{refreshToken}")]
        public async Task<IActionResult> Refresh([FromRoute] Guid refreshToken)
        {
            User? user = await userService.refresh(refreshToken);

            if (user is null) return Unauthorized();

            string jwtToken = userService.GenerateJwtToken(user);
            Response.Headers.Append("Jwt-Token", jwtToken);
            Response.Headers.Append("Refresh-Token", refreshToken.ToString());
            return Ok(user);
        }
        /// <summary>
        /// ดูข้อมูลผู้ใช้ปัจจุบัน
        /// </summary>
        [Authorize]
        [HttpGet("me")]
        public async Task<IActionResult> Me()
        {
            var user = await userService.CurrentUser();

            return Ok(user);
        }
    }
}
