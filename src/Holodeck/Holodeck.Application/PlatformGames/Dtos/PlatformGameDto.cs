namespace Holodeck.Application.PlatformGames.Dtos;

using System;

public class PlatformGameDto
{
    public Guid GameId { get; init; }

    public Guid PlatformId { get; init; }

    public string GameTitle { get; init; }

    public string GameDescription { get; init; }

    public string PlatformName { get; init; }
}
