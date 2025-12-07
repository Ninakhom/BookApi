using BookApi.Data.DatabaseContext;
using BookApi.Exceptions;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.EntityFrameworkCore;

namespace BookApi.Configurations
{

    [AttributeUsage(AttributeTargets.Class | AttributeTargets.Method, AllowMultiple = true)]
    public class RequireAuthorityAttribute : Attribute, IAsyncAuthorizationFilter
    {
        private readonly string _requiredAuthority;

        public RequireAuthorityAttribute(string requiredAuthority)
        {
            _requiredAuthority = requiredAuthority;
        }

        public async Task OnAuthorizationAsync(AuthorizationFilterContext context)
        {
            // ตรวจสอบว่า User Authenticated หรือยัง
            if (!context.HttpContext.User.Identity?.IsAuthenticated ?? true)
            {
                context.Result = new ObjectResult(new ErrorResponse
                {
                    Code = StatusCodes.Status401Unauthorized,
                    Message = "Unauthorized"
                })
                {
                    StatusCode = StatusCodes.Status401Unauthorized
                };
                return;
            }

            // ดึง roleId จาก JWT claims
            var roleClaim = context.HttpContext.User.FindFirst("role");
            if (roleClaim == null || !Guid.TryParse(roleClaim.Value, out Guid roleId))
            {
                context.Result = new ObjectResult(new ErrorResponse
                {
                    Code = StatusCodes.Status403Forbidden,
                    Message = "Invalid role claim"
                })
                {
                    StatusCode = StatusCodes.Status403Forbidden
                };
                return;
            }

            // ดึง DatabaseContext จาก DI
            var db = context.HttpContext.RequestServices.GetRequiredService<DatabaseContext>();

            // ตรวจสอบว่า Role มี Authority ที่ต้องการหรือไม่
            var hasAuthority = await db.RoleAuthorities
                .Include(ra => ra.Authority)
                .AnyAsync(ra => ra.RoleId == roleId && ra.Authority.Key == _requiredAuthority);

            if (!hasAuthority)
            {
                context.Result = new ObjectResult(new ErrorResponse
                {
                    Code = StatusCodes.Status403Forbidden,
                    Message = $"Access denied. Required authority: {_requiredAuthority}"
                })
                {
                    StatusCode = StatusCodes.Status403Forbidden
                };
                return;
            }
        }
    }
}
