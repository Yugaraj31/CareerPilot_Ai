using System.ComponentModel.DataAnnotations;

namespace CareerPilot.API.Models;

public sealed class UploadResumeForm
{
    [Required]
    public IFormFile File { get; set; } = null!;

    [MaxLength(150)]
    public string? Title { get; set; }

    public bool SetAsPrimary { get; set; } = true;
}