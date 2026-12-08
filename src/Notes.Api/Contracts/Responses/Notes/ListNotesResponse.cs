namespace Notes.Api.Contracts.Responses.Notes
{
    public record ListNotesResponse(NoteResponse[] Items, int TotalCount);
}
