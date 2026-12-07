using System.ComponentModel.DataAnnotations;

namespace Moviewrap.Models.Forms;

public class ReviewForm
{
    [Range(1, 5, ErrorMessage = "Select a rating between 1 and 5 stars.")]
    public int Rating { get; set; } = 5;

    [Required(ErrorMessage = "Please write a brief critique or note.")]
    [StringLength(800, MinimumLength = 5, ErrorMessage = "Review must be between 5 and 800 characters.")]
    public string Comment { get; set; } = string.Empty;
}
