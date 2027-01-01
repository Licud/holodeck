using Holodeck.Application.Platforms.Dtos;
using Holodeck.Application.Platforms.Services;
using Holodeck.Contracts.Platforms;
using Microsoft.AspNetCore.Mvc;

namespace Holodeck.Api.Platforms.Controllers;

[ApiController]
[Route("platforms")]
public class PlatformsController(IPlatformService platformService) : ControllerBase
{
    [HttpGet]
    public IEnumerable<PlatformViewModel> Get() => platformService.GetPlatforms().Select(ToViewModel);

    [HttpPost]
    public ActionResult<PlatformViewModel> Add(NewPlatformViewModel newPlatform)
    {
        var platform = platformService.AddPlatform(new NewPlatformDto { Name = newPlatform.Name });

        return Created($"/platforms/{platform.Id}", ToViewModel(platform));
    }

    private static PlatformViewModel ToViewModel(PlatformDto platform) =>
        new() { Id = platform.Id, Name = platform.Name };
}
