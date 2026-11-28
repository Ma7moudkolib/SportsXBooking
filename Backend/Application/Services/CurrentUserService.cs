using Application.ServiceInterfaces;
using Microsoft.AspNetCore.Http;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;

namespace Application.Services
{
    public sealed class CurrentUserService : ICurrentUserService
    {
        private readonly IHttpContextAccessor _httpContextAccessor;

        public CurrentUserService(IHttpContextAccessor httpContextAccessor)
        {
            _httpContextAccessor = httpContextAccessor;
        }

        private ClaimsPrincipal? User => _httpContextAccessor.HttpContext?.User;

        public bool IsAuthenticated => User?.Identity?.IsAuthenticated == true;

        public int? UserId
        {
            get
            {
                if (!IsAuthenticated || User is null)
                    return null;

                string? rawUserId =
                    User.FindFirstValue(ClaimTypes.NameIdentifier) ??
                    User.FindFirstValue(JwtRegisteredClaimNames.Sub);

                if (string.IsNullOrWhiteSpace(rawUserId))
                    return null;

                return int.TryParse(rawUserId, out int parsedUserId)
                    ? parsedUserId
                    : null;
            }
        }

        public int GetRequiredUserId()
        {
            return UserId ?? throw new UnauthorizedAccessException("Authenticated user ID claim is missing or invalid.");
        }
    }
}
