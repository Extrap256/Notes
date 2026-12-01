using System.ComponentModel.DataAnnotations;

namespace Notes.Api.Contracts.Requests.Notes
{
    public class CreateNoteRequest
    {
        [Required]
        [MinLength(1)]
        [MaxLength(200)]
        string Title { get; set; } = string.Empty;

        [Required]
        [MaxLength(100_000)]
        string? Content { get; set; } = string.Empty;
    }
}
