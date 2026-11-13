namespace Archetype.Keycloak.Api.Features.Realm;

public record KeycloakRealmCreateUserCommand : ICommand<KeycloakSuccessStatusResult>
{
    public string UserName { get; set; } = default!;
    public string Email { get; set; } = default!;
    public string FirstName { get; set; } = default!;
    public string LastName { get; set; } = default!;
    public string? Password { get; set; } = null;
    public bool IsActive { get; set; }
    public string[]? Groups { get; set; }
}