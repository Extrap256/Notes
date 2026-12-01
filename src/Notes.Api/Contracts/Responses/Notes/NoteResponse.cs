namespace Notes.Api.Contracts.Responses.Notes
{
    public record NoteResponse(
        Guid Id,
        string Title,
        string Content,
        bool isDeleted,
        DateTime CreatedAt,
        DateTime UpdatedAt,
        int Version);
}
