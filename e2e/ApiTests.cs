using System.Net;
using System.Net.Http.Json;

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
    public async Task Create_with_priority_and_filter()
    {
        using var http = new HttpClient { BaseAddress = BaseUrl, Timeout = TimeSpan.FromSeconds(5) };
        (await GetWhenReady(http, "/api/health")).EnsureSuccessStatusCode();

        var high = await Create(http, new { title = "e2e alta", priority = "alta" });
        var low = await Create(http, new { title = "e2e bassa", priority = "bassa" });

        var filtered = await http.GetFromJsonAsync<List<TodoDto>>("/api/todos?priority=alta");
        Assert.Contains(high, filtered!);
        Assert.DoesNotContain(low, filtered!);
        Assert.All(filtered!, t => Assert.Equal("alta", t.Priority));
    }

    [Fact]
    public async Task Update_priority_endpoint()
    {
        using var http = new HttpClient { BaseAddress = BaseUrl, Timeout = TimeSpan.FromSeconds(5) };
        (await GetWhenReady(http, "/api/health")).EnsureSuccessStatusCode();

        var todo = await Create(http, new { title = "e2e da cambiare" });
        Assert.Equal("media", todo.Priority);

        var response = await http.PutAsJsonAsync($"/api/todos/{todo.Id}/priority", new { priority = "alta" });
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var read = await http.GetFromJsonAsync<TodoDto>($"/api/todos/{todo.Id}");
        Assert.Equal("alta", read!.Priority);
    }

    [Fact]
    public async Task Create_with_invalid_priority_is_rejected()
    {
        using var http = new HttpClient { BaseAddress = BaseUrl, Timeout = TimeSpan.FromSeconds(5) };
        (await GetWhenReady(http, "/api/health")).EnsureSuccessStatusCode();
        var title = Guid.NewGuid().ToString();

        var response = await http.PostAsJsonAsync("/api/todos", new { title, priority = "urgente" });
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);

        var all = await http.GetFromJsonAsync<List<TodoDto>>("/api/todos");
        Assert.DoesNotContain(all!, t => t.Title == title);
    }

    private sealed record TodoDto(int Id, string Title, bool Done, string Priority);

    private static async Task<TodoDto> Create(HttpClient http, object body)
    {
        var response = await http.PostAsJsonAsync("/api/todos", body);
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        return (await response.Content.ReadFromJsonAsync<TodoDto>())!;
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
