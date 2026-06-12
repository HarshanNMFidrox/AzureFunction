using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using System.Net.Http;
using System.Threading.Tasks;

public class ApiService
{
    private readonly IConfiguration _config;
    private readonly AuthService _auth;
    private readonly ILogger<ApiService> _log;

    public ApiService(IConfiguration config, AuthService auth, ILogger<ApiService> log)
    {
        _config = config;
        _auth = auth;
        _log = log;
    }

    public async Task ProcessStoredProcsAsync()
    {
        string apiUrl = _config["ApiSettings:baseURL"];
        var sections = _config.GetSection("spSetting").GetChildren();

        string token = await _auth.GetAccessTokenAsync();

        foreach (var sp in sections)
        {
            string endpoint = sp["endpoint"];
            if (string.IsNullOrWhiteSpace(endpoint))
            {
                _log.LogWarning($"Missing endpoint for: {sp.Key}");
                continue;
            }

            string callUrl = apiUrl.TrimEnd('/') + "/" + endpoint;

            _log.LogInformation($"Calling: {callUrl}");

            using HttpClient client = new HttpClient();
            client.DefaultRequestHeaders.Authorization =
                new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);

            var response = await client.GetAsync(callUrl);
            string result = await response.Content.ReadAsStringAsync();

            if (response.IsSuccessStatusCode)
                _log.LogInformation($"Success for {sp.Key}: {result}");
            else
                _log.LogError($"Failed ({sp.Key}) Status={response.StatusCode}, Response={result}");
        }
    }
}
