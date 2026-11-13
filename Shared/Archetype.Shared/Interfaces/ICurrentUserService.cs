namespace Archetype.Shared.Interfaces;

public interface ICurrentUserService
{
    ClaimsPrincipal User { get; }
    string UserId { get; }
    string UserName { get; }
}
