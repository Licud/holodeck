namespace Holodeck.Application.Platforms.Services;

using Holodeck.Application.Platforms.Dtos;

public interface IPlatformService
{
    PlatformDto AddPlatform(NewPlatformDto newPlatform);
}
