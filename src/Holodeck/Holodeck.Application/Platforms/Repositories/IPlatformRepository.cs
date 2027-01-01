using Holodeck.Application.Platforms.Dtos;

namespace Holodeck.Application.Platforms.Repositories;

public interface IPlatformRepository
{
    void Add(PlatformDto platform);

    IReadOnlyList<PlatformDto> GetAll();
}
