using SchoolMS.Domain.Entities.Auth;

namespace SchoolMS.Application.Common.Interfaces;

public interface ITokenService
{
    string GenerateAccessToken(User user, IEnumerable<string> permissions);
    string GenerateRefreshToken();
}
