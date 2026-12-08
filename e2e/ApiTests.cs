using System.Net;

namespace E2e;

public class ApiTests
{
    private static readonly Uri BaseUrl =
        new(Environment.GetEnvironmentVariable("E2E_BASE_URL") ?? "http://localhost:8080");

    [Fact]
    public async Task Health_answers_200()
    {
        using var http = new HttpClient { BaseAddress = BaseUrl, Timeout = TimeSpan.FromSeconds(5) };
        var response = await GetWhenReady(http, "/api/health");
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    [Fact]
    public async Task Reverse_returns_reversed_text()
    {
        using var http = new HttpClient { BaseAddress = BaseUrl, Timeout = TimeSpan.FromSeconds(5) };
        var response = await GetWhenReady(http, "/api/reverse/ljuasdztv5w8");
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal("8w5vtzdsaujl", await response.Content.ReadAsStringAsync());
    }

    // L'api non ha healthcheck nel compose: aspetta fino a un minuto che risponda.
    private static async Task<HttpResponseMessage> GetWhenReady(HttpClient http, string path)
    {
        var deadline = DateTime.UtcNow.AddSeconds(60);
        while (true)
        {
            try
            {
                return await http.GetAsync(path);
            }
            catch (Exception e) when (e is HttpRequestException or TaskCanceledException)
            {
                if (DateTime.UtcNow > deadline)
                {
                    throw;
                }

                await Task.Delay(1000);
            }
        }
    }
}
