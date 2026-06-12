using Microsoft.Extensions.Configuration;
using Microsoft.Identity.Client;
using System.Threading.Tasks;
using Azure.Security.KeyVault.Secrets;
using Azure.Identity;


public class AuthService
{
    private readonly IConfiguration _config;

    public AuthService(IConfiguration config)
    {
        _config = config;
    }

    public async Task<string> GetAccessTokenAsync()
    {
        string vaultUrl = _config["KeyVault:Url"];
        string kvTenantId = _config["KeyVault:TenantId"];
        string kvClientId = _config["KeyVault:ClientId"];
        string kvClientSecret = _config["KeyVault:ClientSecret"];
        string secretName = _config["KeyVault:SecretName"];

        
        var credential = new ClientSecretCredential(kvTenantId, kvClientId, kvClientSecret);
        var client = new SecretClient(new Uri(vaultUrl), credential);

        KeyVaultSecret secret = client.GetSecret(secretName);

        string tenantId = _config["AzureAd:TenantId"];
        string clientId = _config["AzureAd:ClientId"];
        string clientSecret = secret.Value;
        string scope = _config["AzureAd:Scope"];

        var app = ConfidentialClientApplicationBuilder
            .Create(clientId)
            .WithClientSecret(clientSecret)
            .WithAuthority($"https://login.microsoftonline.com/{tenantId}")
            .Build();

        var result = await app
            .AcquireTokenForClient(new[] { scope })
            .ExecuteAsync();

        return result.AccessToken;
    }
}
