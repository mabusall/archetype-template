namespace Archetype.Shared.Configuration;

public class KeycloakOptions
{
    public static string ConfigurationKey => "Keycloak";

    public required string AddressUri { get; set; }
    public required string HealthCheckAddressUri { get; set; }
    public required string Audience { get; set; }
    public string? AdminClientKey { get; set; }
    public string? CustomClientKey { get; set; }
    public required KeycloakEndPoints EndPoints { get; set; }
    public Dictionary<string, Realm> Realms { get; set; } = [];
    public RealmRole Roles { get; set; } = new();

    // Helper methods to get specific realm clients
    public RealmClient GetBuiltInClient(string? clientName = null)
        => ResolveClient(GetBuiltInRealm(), "BuiltIn", clientName, AdminClientKey);

    public RealmClient GetCustomClient(string? clientName = null)
        => ResolveClient(GetCustomRealm(), "Custom", clientName, CustomClientKey);

    public Realm GetBuiltInRealm()
    {
        if (!Realms.TryGetValue("BuiltIn", out Realm? realm))
            throw new InvalidOperationException("BuiltIn realm not found in Keycloak configuration.");

        return realm;
    }

    public Realm GetCustomRealm()
    {
        if (!Realms.TryGetValue("Custom", out Realm? realm))
            throw new InvalidOperationException("Custom realm not found in Keycloak configuration.");

        return realm;
    }

    private static RealmClient ResolveClient(Realm realm,
                                             string realmKey,
                                             string? explicitClientName,
                                             string? configuredClientKey)
    {
        string? effectiveKey = !string.IsNullOrWhiteSpace(explicitClientName)
            ? explicitClientName.Trim()
            : (!string.IsNullOrWhiteSpace(configuredClientKey) ? configuredClientKey.Trim() : null);

        if (!string.IsNullOrWhiteSpace(effectiveKey))
        {
            if (!realm.Clients.TryGetValue(effectiveKey, out RealmClient? client))
                throw new InvalidOperationException($"{effectiveKey} client not found in {realmKey} realm.");

            return client;
        }

        if (realm.Clients.Count == 1)
            return realm.Clients.Values.First();

        throw new InvalidOperationException($"No default client key configured for {realmKey} realm in Keycloak configuration.");
    }
}

public class Realm
{
    public required string Name { get; set; }
    public Dictionary<string, RealmClient> Clients { get; set; } = [];
}

public class RealmRole
{
    public string MinistryAdminRole { get; set; } = "MinistryAdmin";
    public string HajjCompanyAdminRole { get; set; } = "HajjCompanyAdmin";
    public string OperationUserRole { get; set; } = "OperationUser";
    public string AdminRole { get; set; } = "Admin";
    public string FinancialUserRole { get; set; } = "FinancialUser";
}

public class RealmClient
{
    public required Guid Id { get; set; }
    public required string Name { get; set; }
    public required string ClientId { get; set; }
    public string? UserName { get; set; }
    public string? Password { get; set; }
    public string? Scopes { get; set; }
    public string? Secret { get; set; }
}

public class KeycloakEndPoints
{
    public required string Metadata { get; set; }
    public required string TokenExchange { get; set; }
    public required string CreateUpdateUser { get; set; }
    public required string LogoutUser { get; set; }
    public required string UserInfo { get; set; }
    public required string Introspect { get; set; }
    public required string Keys { get; set; }
    public required string Issuer { get; set; }
}