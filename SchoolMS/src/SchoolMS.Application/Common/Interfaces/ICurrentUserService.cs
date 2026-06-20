namespace SchoolMS.Application.Common.Interfaces;

public interface ICurrentUserService
{
    int? UserId { get; }
    string? Email { get; }
    IEnumerable<string> Permissions { get; }
    bool IsAuthenticated { get; }
}
