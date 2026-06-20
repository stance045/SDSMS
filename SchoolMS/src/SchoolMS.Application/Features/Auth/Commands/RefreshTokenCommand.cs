using MediatR;
using Microsoft.EntityFrameworkCore;
using SchoolMS.Application.Common.Interfaces;
using SchoolMS.Application.Features.Auth.DTOs;

namespace SchoolMS.Application.Features.Auth.Commands;

public record RefreshTokenCommand(string Token) : IRequest<AuthResponse>;

public class RefreshTokenCommandHandler : IRequestHandler<RefreshTokenCommand, AuthResponse>
{
    private readonly IApplicationDbContext _db;
    private readonly ITokenService _tokenService;

    public RefreshTokenCommandHandler(IApplicationDbContext db, ITokenService tokenService)
    {
        _db = db;
        _tokenService = tokenService;
    }

    public async Task<AuthResponse> Handle(RefreshTokenCommand request, CancellationToken ct)
    {
        var token = await _db.RefreshTokens
            .Include(rt => rt.User)
                .ThenInclude(u => u.UserRoles)
                    .ThenInclude(ur => ur.Role)
                        .ThenInclude(r => r.RolePermissions)
                            .ThenInclude(rp => rp.Permission)
            .FirstOrDefaultAsync(rt => rt.Token == request.Token, ct)
            ?? throw new UnauthorizedAccessException("Invalid refresh token.");

        if (!token.IsActive)
            throw new UnauthorizedAccessException("Refresh token is expired or revoked.");

        var permissions = token.User.UserRoles
            .SelectMany(ur => ur.Role.RolePermissions)
            .Select(rp => rp.Permission.Name)
            .Distinct()
            .ToList();

        var roles = token.User.UserRoles.Select(ur => ur.Role.Name).ToList();

        var newRefreshToken = _tokenService.GenerateRefreshToken();
        token.IsRevoked = true;
        token.ReplacedByToken = newRefreshToken;

        var newToken = new Domain.Entities.Auth.RefreshToken
        {
            UserId = token.UserId,
            Token = newRefreshToken,
            ExpiresAt = DateTime.UtcNow.AddDays(7)
        };
        _db.RefreshTokens.Add(newToken);
        await _db.SaveChangesAsync(ct);

        var accessToken = _tokenService.GenerateAccessToken(token.User, permissions);
        return new AuthResponse(
            accessToken,
            newRefreshToken,
            DateTime.UtcNow.AddMinutes(60),
            new UserDto(token.User.Id, token.User.Email, token.User.FullName, roles, permissions)
        );
    }
}
