using System.Net.Http.Json;
using Holodeck.Contracts.Platforms;

namespace Holodeck.Ui.Blazor.Platforms.Clients;

internal class PlatformClient(HttpClient http) : IPlatformClient
{
    public async Task<PlatformViewModel[]> GetPlatformsAsync() =>
        await http.GetFromJsonAsync<PlatformViewModel[]>("platforms") ?? [];

    public async Task AddPlatformAsync(NewPlatformViewModel newPlatform)
    {
        using var response = await http.PostAsJsonAsync("platforms", newPlatform);

        response.EnsureSuccessStatusCode();
    }
}
