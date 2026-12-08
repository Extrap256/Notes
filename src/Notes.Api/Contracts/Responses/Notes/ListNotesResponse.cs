namespace Notes.Api.Contracts.Responses.Notes
{
    public record ListNotesResponse(NoteResponse[] items, int totalCount);
}
