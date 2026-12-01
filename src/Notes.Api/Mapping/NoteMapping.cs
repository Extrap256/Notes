using Notes.Api.Contracts.Responses.Notes;
using Notes.Domain.Entities;

namespace Notes.Api.Mapping
{
    public static class NoteMapping
    {
        public static NoteResponse ToResponse(this Note note) => new(
            note.Id,
            note.Title,
            note.Content,
            note.IsDeleted,
            note.CreatedAt,
            note.UpdatedAt,
            note.Version);
    }
}
