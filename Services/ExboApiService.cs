using System.Net.Http;
using Microsoft.Extensions.Configuration;

namespace STMarket.Server.Services;

public class ExboApiService
{
    private readonly HttpClient _httpClient;

    public ExboApiService(
        HttpClient httpClient,
        IConfiguration configuration)
    {
        _httpClient = httpClient;

        string clientId =
            configuration["EXBO_CLIENT_ID"]
            ?? throw new InvalidOperationException("EXBO_CLIENT_ID is missing");

        string clientSecret =
            configuration["EXBO_CLIENT_SECRET"]
            ?? throw new InvalidOperationException("EXBO_CLIENT_SECRET is missing");

        _httpClient.BaseAddress =
            new Uri("https://eapi.stalzone.com/");

        _httpClient.DefaultRequestHeaders.Add(
            "Client-Id", clientId);

        _httpClient.DefaultRequestHeaders.Add(
            "Client-Secret", clientSecret);
    }

    public async Task<string> GetAsync(string endpoint)
    {
        var response = await _httpClient.GetAsync(endpoint);

        response.EnsureSuccessStatusCode();

        return await response.Content.ReadAsStringAsync();
    }
}
