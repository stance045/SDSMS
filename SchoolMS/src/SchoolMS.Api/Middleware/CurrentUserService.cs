using SchoolMS.Application.Common.Interfaces;
using System.Security.Claims;

namespace SchoolMS.Api.Middleware;

public class CurrentUserService : ICurrentUserService
{
    private readonly IHttpContextAccessor _accessor;

    public CurrentUserService(IHttpContextAccessor accessor) => _accessor = accessor;

    public int? UserId
    {
        get
        {
            var sub = _accessor.HttpContext?.User?.FindFirstValue(ClaimTypes.NameIdentifier)
                ?? _accessor.HttpContext?.User?.FindFirstValue("sub");
            return int.TryParse(sub, out var id) ? id : null;
        }
    }

    public string? Email => _accessor.HttpContext?.User?.FindFirstValue(ClaimTypes.Email)
        ?? _accessor.HttpContext?.User?.FindFirstValue("email");

    public IEnumerable<string> Permissions =>
        _accessor.HttpContext?.User?.Claims.Where(c => c.Type == "permission").Select(c => c.Value)
        ?? Enumerable.Empty<string>();

    public bool IsAuthenticated => _accessor.HttpContext?.User?.Identity?.IsAuthenticated ?? false;
}
