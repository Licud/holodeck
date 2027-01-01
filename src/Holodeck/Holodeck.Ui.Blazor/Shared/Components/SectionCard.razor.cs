using Microsoft.AspNetCore.Components;

namespace Holodeck.Ui.Blazor.Shared.Components;

public partial class SectionCard
{
    [Parameter, EditorRequired]
    public string Title { get; set; } = string.Empty;

    [Parameter]
    public RenderFragment? ChildContent { get; set; }
}
