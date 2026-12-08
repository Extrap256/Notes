using System.Globalization;
using Microsoft.AspNetCore.Mvc;
using Notes.Api.Contracts.Requests.Notes;
using Notes.Api.Contracts.Responses.Notes;
using Notes.Api.Extensions;
using Notes.Api.Filters;
using Notes.Api.Mapping;
using Notes.Application.Interfaces.Application;
using Notes.Application.Models;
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
                .AddEndpointFilter<ValidationEndpointFilter<CreateNoteRequest>>()
                .WithMetadata(new ValidationMessageAttribute("Не удалось создать заметку"));

            notesGroup.MapGet("", GetListNotesAsync);

            notesGroup.MapGet("/deleted", GetListDeletedNotesAsync);

            notesGroup.MapGet("/{id:guid}", GetNoteAsync)
                .WithName("GetNoteById");

            notesGroup.MapPut("/{id:guid}", UpdateNoteAsync)
                .AddEndpointFilter<ValidationEndpointFilter<UpdateNoteRequest>>()
                .WithMetadata(new ValidationMessageAttribute("Не удалось обновить заметку"));

            notesGroup.MapDelete("/{id:guid}", DeleteNoteAsync);
        }


        private static async Task<IResult> CreateNoteAsync(
            CreateNoteRequest request,
            INoteSyncService noteSyncService,
            HttpContext context,
            CancellationToken ct)
        {
            Guid userId = context.User.GetUserId();
            var result = await noteSyncService.CreateNoteAsync(
                userId,
                request.Title,
                request.Content ?? "",
                ct);

            NoteResponse response = result.ToResponse();
            return Results.CreatedAtRoute(
                "GetNoteById",
                new {id = result.Id},
                response);
        }

        private static async Task<IResult> GetListNotesAsync(
            INoteSyncService noteSyncService,
            HttpContext context,
            [FromQuery] string? since,
            CancellationToken ct)
        {
            if (!TryParseSince(since, out var sinceUtc, out var error))
                return error!;

            Guid userId = context.User.GetUserId();

            List<Note>? result = since == null
                ? await noteSyncService.GetAllNotesByUserAsync(userId, ct)
                : await noteSyncService.GetAllNotesByUserAsync(userId, sinceUtc!.Value, ct);

            var items = result?.Select(x => x.ToResponse()).ToArray() ?? [];

            return Results.Ok(new ListNotesResponse(items, items.Length));
        }

        private static async Task<IResult> GetNoteAsync(
            INoteSyncService noteSyncService,
            HttpContext context,
            [FromRoute] Guid id,
            CancellationToken ct)
        {
            Guid userId = context.User.GetUserId();
            Note? result = await noteSyncService.GetNoteAsync(userId, id, ct);

            return result == null
                ? NoteNotFound()
                : Results.Ok(result.ToResponse());
        }

        private static async Task<IResult> UpdateNoteAsync(
            UpdateNoteRequest request,
            INoteSyncService noteSyncService,
            HttpContext context,
            [FromRoute] Guid id,
            CancellationToken ct)
        {
            Guid userId = context.User.GetUserId();

            var result = await noteSyncService.UpdateNoteAsync(
                userId,
                id,
                request.Title,
                request.Content ?? "",
                request.Version,
                ct);

            return result.verdict switch
            {
                UpdateNoteResult.Verdict.Success when result.Note != null => Results.Ok(result.Note.ToResponse()),
                Application.Models.UpdateNoteResult.Verdict.NotFound => NoteNotFound(),
                Application.Models.UpdateNoteResult.Verdict.VersionConflict => VersionConflict(result.Note?.Version),
                Application.Models.UpdateNoteResult.Verdict.AlreadyDeleted => NoteNotFound(),

                _ => Results.Problem(
                    statusCode: StatusCodes.Status500InternalServerError,
                    title: "Внутренняя ошибка сервера",
                    detail: "Неизвестный результат обновления заметки")
            };
        }

        private static async Task<IResult> DeleteNoteAsync(
            INoteSyncService noteSyncService,
            HttpContext context,
            [FromRoute] Guid id,
            CancellationToken ct)
        {
            Guid userId = context.User.GetUserId();

            var result = await noteSyncService.DeleteAsync(userId, id, ct);

            return result is null
                ? NoteNotFound()
                : Results.Ok(result.ToResponse());
        }
        private static async Task<IResult> GetListDeletedNotesAsync(
            INoteSyncService noteSyncService,
            HttpContext context,
            [FromQuery] string? since,
            CancellationToken ct)
        {
            if (!TryParseSince(since, out var sinceUtc, out var error))
                return error!;

            Guid userId = context.User.GetUserId();

            List<Note>? result = (since == null)
                ? await noteSyncService.GetAllDeletedAsync(userId, ct)
                : await noteSyncService.GetAllDeletedAsync(userId, sinceUtc!.Value, ct);

            var items = result?.Select(x => x.ToResponse()).ToArray()
                    ?? [];

            return Results.Ok(new ListNotesResponse(items, items.Length));
        }

        private static bool TryParseSince(
        string? since,
        out DateTime? utcSince,
        out IResult? error)
        {
            utcSince = null;
            error = null;

            if (string.IsNullOrWhiteSpace(since))
                return true;

            if (!DateTimeOffset.TryParse(
                    since,
                    CultureInfo.InvariantCulture,
                    DateTimeStyles.RoundtripKind,
                    out DateTimeOffset parsed) ||
                parsed.Offset != TimeSpan.Zero)
            {
                error = Results.Problem(
                    statusCode: StatusCodes.Status400BadRequest,
                    title: "Ошибка валидации",
                    detail: "Параметр since должен быть датой ISO 8601 UTC, например 2026-10-28T10:00:00Z.",
                    extensions: new Dictionary<string, object?>
                    {
                        ["errorCode"] = "ValidationError"
                    });

                return false;
            }

            utcSince = parsed.UtcDateTime;
            return true;
        }

        private static IResult NoteNotFound() =>
            Results.Problem(
                statusCode: StatusCodes.Status404NotFound,
                title: "Заметка не найдена",
                detail: "Заметка не существует или недоступна",
                extensions: new Dictionary<string, object?>
                {
                    ["errorCode"] = "NotFound"
                });

        private static IResult VersionConflict(int? currentVersion)
        {
            var extensions = new Dictionary<string, object?>
            {
                ["errorCode"] = "VersionConflict"
            };
            if (currentVersion.HasValue)
                extensions["currentVersion"] = currentVersion.Value;
            return Results.Problem(
                statusCode: StatusCodes.Status409Conflict,
                title: "Конфликт версий",
                detail: "Версия заметки изменилась. Получите актуальную заметку и повторите обновление",
                extensions: extensions);
        }
    }
}
