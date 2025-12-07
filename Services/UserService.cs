using BookApi.Data.DatabaseContext;
using BookApi.Data.Dtos;
using BookApi.Data.Entities;
using BookApi.Data.Models;
using BookApi.Exceptions;
using BookApi.Services.Interfaces;
using BC = BCrypt.Net;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace BookApi.Services
{
    public class UserService(IOptions<JwtSettings> jwtSettingOption, DatabaseContext db, IHttpContextAccessor httpContext) : IUserService
    {
        public async Task<User> GetUser(string username)
        {
            // ดึงเฉพาะข้อมูลพื้นฐาน ไม่ต้อง include relations ทุกครั้ง
            var user = await db.Users
                .Include(x => x.Role)
                .FirstOrDefaultAsync(x => x.Username.Equals(username));

            if (user == null) throw new NotFoundException("User not found");

            return user;
        }

        public async Task<User> CurrentUser()
        {
            string username = CurrentUsername();

            var user = await GetUser(username);

            return user;

        }
        public string CurrentUsername()
        {
            var context = httpContext.HttpContext;
            if (context is null) throw new UnauthorizedAccessException("Invalid Context");

            // หา claim "sub" โดยตรง (JWT standard)
            var claim = context.User.FindFirst("sub")
                        ?? context.User.FindFirst(JwtRegisteredClaimNames.Sub)
                        ?? context.User.FindFirst(ClaimTypes.NameIdentifier)
                        ?? context.User.FindFirst(ClaimTypes.Name);

            if (claim is null)
            {
                // Debug: แสดง claims ทั้งหมดที่มี
                var availableClaims = string.Join(", ", context.User.Claims.Select(c => $"{c.Type}={c.Value}"));
                throw new UnauthorizedAccessException("Invalid claims");
            }

            return claim.Value;
        }

        public string GenerateJwtToken(User userAccount)
        {
            var jwtSettings = jwtSettingOption.Value;

            var claims = new List<Claim>();

            // ส่ง username และ userId
            claims.Add(new Claim(JwtRegisteredClaimNames.Sub, userAccount.Username));
            claims.Add(new Claim("userId", userAccount.Id.ToString()));

            // ส่ง Role แทน Authorities (JWT จะเล็กลง)
            var role = db.Roles.FirstOrDefault(x => x.Id == userAccount.RoleId);
            if (role != null)
            {
                claims.Add(new Claim("role", role.Id.ToString()));
            }

            // Security: ลด lifetime เหลือ 2 ชั่วโมง (จาก 24 ชม)
            var expires = DateTime.UtcNow.AddHours(2);
            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtSettings.Key));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var token = new JwtSecurityToken(
                issuer: jwtSettings.Issuer,
                audience: jwtSettings.Audience,
                claims: claims,
                expires: expires,
                signingCredentials: creds
            );

            return new JwtSecurityTokenHandler().WriteToken(token);

        }

        public async Task<Guid> GenerateRefreshToken(User user, string device)
        {
            var refreshToken = Guid.NewGuid();
            var t = new UserToken();
            t.Refresh_Token = refreshToken.ToString();
            t.Device = device;
            t.Expire_Date = new DateTime(DateTime.Now.Year, DateTime.Now.Month, DateTime.Now.Day, 23, 59, 59, DateTimeKind.Local).AddDays(30);
            t.ID = Guid.NewGuid();
            t.IP_Address = "";
            t.Login_Date = DateTime.Now;
            t.User_ID = user.Id;

            await db.UserTokens.AddAsync(t);

            await db.SaveChangesAsync();

            return refreshToken;

        }
        private string PasswordEncrypt(string plain)
        {
            return BC.BCrypt.EnhancedHashPassword(plain);
        }

        private bool PasswordVerify(string plain, string encypted)
        {
            return BC.BCrypt.EnhancedVerify(plain, encypted);
        }
        public async Task<User> GetUserToken(Guid refreshToken)
        {
            var q = from t in db.UserTokens
                    where t.Refresh_Token.ToUpper().Equals(refreshToken.ToString().ToUpper()) && t.Expire_Date > DateTime.Now && t.Active
                    select t.User_ID;

            if (!await q.AnyAsync()) throw new BadCredentialException("Invalid Token");

            return await GetUser(q.First());
        }



        public async Task<User> Login(Login loginUser)
        {
            User user = await GetUser(loginUser.Username);

        

            await db.SaveChangesAsync();

            if (!PasswordVerify(loginUser.Password, user.Password)) throw new BadRequestException("Invalid Credential");

            return user;
        }


        public async Task<User> refresh(Guid refreshToken)
        {
            return await GetUserToken(refreshToken);
        }

        public async Task<User> GetUser(Guid id)
        {
            var q = from t in db.Users
                    where t.Id.Equals(id)
                    select t;

            if (!await q.AnyAsync()) throw new NotFoundException("User not found");

            return await q
                .Include(x => x.Role)
                .FirstAsync();
        }
        public async Task<User> Register(UserDto dto)
        {
            // ตรวจสอบว่า username ซ้ำหรือไม่
            var existingUser = await db.Users.FirstOrDefaultAsync(x => x.Username == dto.Username);
            if (existingUser != null)
            {
                throw new BadRequestException("Username already exists");
            }

            // หา Role เริ่มต้น (ถ้าไม่ระบุ)
            var role = await db.Roles.FirstOrDefaultAsync(x => x.Name == "User");
            if (role == null && dto.RoleId == null)
            {
                throw new BadRequestException("Default role not found. Please specify RoleId.");
            }

            var user = new User
            {
                Id = Guid.NewGuid(),
                Username = dto.Username,
                Password = PasswordEncrypt(dto.Password),
                RoleId = dto.RoleId ?? role!.Id,
                IsActive = true
            };

            await db.Users.AddAsync(user);
            await db.SaveChangesAsync();

            // โหลด Role สำหรับ response
            await db.Entry(user).Reference(x => x.Role).LoadAsync();

            return user;
        }
    }
}
