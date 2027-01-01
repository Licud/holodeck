using Holodeck.Application.Platforms.Dtos;
using Holodeck.Application.Platforms.Repositories;
using Holodeck.Persistence.Sql.Platforms.Entities;

namespace Holodeck.Persistence.Sql.Platforms.Repositories;

internal class InMemoryPlatformRepository : IPlatformRepository
{
    private readonly List<PlatformEntity> platforms = [];
    private readonly Lock gate = new();

    public void Add(PlatformDto platform)
    {
        lock (gate)
        {
            platforms.Add(new PlatformEntity { Id = platform.Id, Name = platform.Name });
        }
    }

    public IReadOnlyList<PlatformDto> GetAll()
    {
        lock (gate)
        {
            return [.. platforms.Select(platform => new PlatformDto { Id = platform.Id, Name = platform.Name })];
        }
    }
}
