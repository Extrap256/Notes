using Microsoft.AspNetCore.Mvc;
using Notes.Api.Contracts.Requests.Notes;
using Notes.Api.Contracts.Responses.Notes;
using Notes.Api.Extensions;
using Notes.Api.Filters;
using Notes.Api.Mapping;
using Notes.Application.Interfaces.Application;
using Notes.Domain.Entities;

namespace Notes.Api.Endpoints
{
    public static class NotesEndpoints
    {
        public static void MapNotesEndpoints(this IEndpointRouteBuilder app)
        {
            var notesGroup = app.MapGroup("/api/notes")
                .RequireAuthorization();

            notesGroup.MapPost("", CreateNoteAsync)
                .AddEndpointFilter<ValidationEndpointFilter<CreateNoteRequest>>();

            notesGroup.MapGet("", GetListNotesAsync);
        }

        private static async Task<IResult> CreateNoteAsync(
            CreateNoteRequest request,
            INoteSyncService noteSyncService,
            HttpContext context,
            CancellationToken ct)
        {
            Guid userId = context.User.GetUserId();
            var result = await noteSyncService.CreateNoteAsync(userId, request.Title, request.Content ?? "", ct);

            NoteResponse response = result.ToResponse();
            return Results.Created($"/api/notes/{result.Id}", response);
        }

        private static async Task<IResult> GetListNotesAsync(
            INoteSyncService noteSyncService,
            HttpContext context,
            [FromQuery] DateTime? since,
            CancellationToken ct)
        {
            Guid userId = context.User.GetUserId();

            List<Note>? result;

            if (since == null)
                result = await noteSyncService.GetAllNotesByUserAsync(userId, ct);
            else
                result = await noteSyncService.GetAllNotesByUserAsync(userId, since.Value, ct);

            // если пользователь не найден
            if (result == null)
                return Results.NotFound();

            var response = new ListNotesResponse(result.Select(x => x.ToResponse()).ToArray(), result.Count);
            return Results.Ok(response);
        }
    }
}
