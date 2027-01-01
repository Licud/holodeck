using Holodeck.Application.Platforms.Dtos;

namespace Holodeck.Application.Platforms.Services;

public interface IPlatformService
{
    PlatformDto AddPlatform(NewPlatformDto newPlatform);

    IReadOnlyList<PlatformDto> GetPlatforms();
}
