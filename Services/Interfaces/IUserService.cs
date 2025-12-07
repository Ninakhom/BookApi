using BookApi.Data.Dtos;
using BookApi.Data.Entities;
using BookApi.Data.Models;

namespace BookApi.Services.Interfaces
{
    public interface IUserService
    {
        Task<User> Login(Login loginUser);
        string GenerateJwtToken(User userAccount);
        Task<Guid> GenerateRefreshToken(User user, string device);
        Task<User> refresh(Guid refreshToken);
        Task<User> GetUserToken(Guid refreshToken);
        Task<User> CurrentUser();
        Task<User> GetUser(string username);
        string CurrentUsername();
        Task<User> GetUser(Guid id);
        
        /// <summary>
        /// สมัครสมาชิกใหม่
        /// </summary>
        Task<User> Register(UserDto dto);
    }
}
