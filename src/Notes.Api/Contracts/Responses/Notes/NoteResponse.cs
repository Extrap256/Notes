namespace Notes.Api.Contracts.Responses.Notes
{
    public record NoteResponse(
        Guid Id,
        string Title,
        string Content,
        bool IsDeleted,
        DateTime CreatedAt,
        DateTime UpdatedAt,
        int Version);
}
