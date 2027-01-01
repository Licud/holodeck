using System.ComponentModel.DataAnnotations;

namespace Holodeck.Contracts.Platforms;

public class NewPlatformViewModel
{
    [Required(ErrorMessage = "Enter a platform name.")]
    [StringLength(100, ErrorMessage = "Keep the name to 100 characters or fewer.")]
    public string Name { get; set; } = string.Empty;
}
