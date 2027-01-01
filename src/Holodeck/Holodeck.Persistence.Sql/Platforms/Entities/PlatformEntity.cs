namespace Holodeck.Persistence.Sql.Platforms.Entities;

internal class PlatformEntity
{
    public required Guid Id { get; init; }

    public required string Name { get; init; }
}
