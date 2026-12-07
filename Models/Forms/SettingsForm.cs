using System.ComponentModel.DataAnnotations;

namespace Moviewrap.Models.Forms;

public class SettingsForm
{
    [Required(ErrorMessage = "Display name is required.")]
    [StringLength(50, MinimumLength = 2, ErrorMessage = "Display name must be 2–50 characters.")]
    public string DisplayName { get; set; } = string.Empty;

    [Required]
    public string DefaultSort { get; set; } = "popularity.desc";
}
