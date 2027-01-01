using Holodeck.Contracts.Platforms;

namespace Holodeck.Ui.Blazor.Platforms.Clients;

public interface IPlatformClient
{
    Task<PlatformViewModel[]> GetPlatformsAsync();

    Task AddPlatformAsync(NewPlatformViewModel newPlatform);
}
