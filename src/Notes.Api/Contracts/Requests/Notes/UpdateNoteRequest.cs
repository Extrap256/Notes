using System.ComponentModel.DataAnnotations;

namespace Notes.Api.Contracts.Requests.Notes
{
    public class UpdateNoteRequest
    {
        [Required]
        [MinLength(1)]
        [MaxLength(200)]
        public string Title { get; set; } = string.Empty;

        [MaxLength(100_000)]
        public string? Content { get; set; } = string.Empty;

        [Required]
        [Range(1, int.MaxValue)]
        public int Version { get; set; } = 0;
    }
}
