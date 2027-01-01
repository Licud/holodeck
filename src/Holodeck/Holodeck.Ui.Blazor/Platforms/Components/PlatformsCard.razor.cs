using System.Text.Json;
using Holodeck.Contracts.Platforms;
using Holodeck.Ui.Blazor.Platforms.Clients;

namespace Holodeck.Ui.Blazor.Platforms.Components;

public partial class PlatformsCard(IPlatformClient platformClient)
{
    private NewPlatformViewModel newPlatform = new();
    private PlatformViewModel[]? platforms;
    private string? errorMessage;
    private bool isSaving;

    protected override async Task OnInitializedAsync() => await LoadPlatformsAsync();

    private async Task AddPlatformAsync()
    {
        isSaving = true;
        errorMessage = null;

        try
        {
            await platformClient.AddPlatformAsync(newPlatform);
            newPlatform = new();
            await LoadPlatformsAsync();
        }
        catch (HttpRequestException)
        {
            errorMessage = "Couldn't add the platform.";
        }
        finally
        {
            isSaving = false;
        }
    }

    private async Task LoadPlatformsAsync()
    {
        try
        {
            platforms = await platformClient.GetPlatformsAsync();
        }
        catch (Exception exception) when (exception is HttpRequestException or JsonException)
        {
            errorMessage = "Couldn't load the platforms.";
        }
    }
}
