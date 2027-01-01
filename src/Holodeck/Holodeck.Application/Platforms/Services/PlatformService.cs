using Holodeck.Application.Platforms.Dtos;
using Holodeck.Application.Platforms.Repositories;

namespace Holodeck.Application.Platforms.Services;

internal class PlatformService(IPlatformRepository repository) : IPlatformService
{
    public PlatformDto AddPlatform(NewPlatformDto newPlatform)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(newPlatform.Name);

        var platform = new PlatformDto { Id = Guid.CreateVersion7(), Name = newPlatform.Name.Trim() };

        repository.Add(platform);

        return platform;
    }

    public IReadOnlyList<PlatformDto> GetPlatforms() => repository.GetAll();
}
