using Notes.Application.Models;
using Notes.Domain.Entities;

namespace Notes.Application.Interfaces.Application
{
    public interface INoteSyncService
    {
        /// <summary>
        /// Создает новую заметку
        /// </summary>
        /// <param name="userId">Id пользователя</param>
        /// <param name="title">Заголовок</param>
        /// <param name="content">Содержание заметки</param>
        /// <returns>Объект созданной заметки</returns>
        public Task<Note> CreateNoteAsync(Guid userId, string title, string content, CancellationToken cancellationToken = default);

        /// <summary>
        /// Обновляет существующую заметку
        /// </summary>
        /// <param name="noteId">Id заметки</param>
        /// <param name="userId">Id пользователя</param>
        /// <param name="title">Новый заголовок</param>
        /// <param name="content">Новое содержание заметки</param>
        /// <param name="ExpectedVersion">Предполагаемая текущая версия заметки</param>
        /// <returns>Обновленный объект заметки. null, если такой заметки не существует</returns>
        public Task<UpdateNoteResult> UpdateNoteAsync(Guid userId, Guid noteId, string title, string content, int ExpectedVersion, CancellationToken cancellationToken = default);

        /// <summary>
        /// Возвращает список заметок пользователя
        /// </summary>
        /// <param name="userId">Id пользователя</param>
        /// <returns>Лист заметок пользователя или null, если пользователя не существует</returns>
        public Task<List<Note>?> GetAllNotesByUserAsync(Guid userId, CancellationToken cancellationToken = default);

        /// <summary>
        /// Возвращает список заметок пользователя
        /// </summary>
        /// <param name="userId">Id пользователя</param>
        /// <param name="Since">Фильтр для последнего обновления</param>
        /// <returns>Лист заметок пользователя или null, если пользователя не существует</returns>
        public Task<List<Note>?> GetAllNotesByUserAsync(Guid userId, DateTime since, CancellationToken cancellationToken = default);

        /// <summary>
        /// Выдает заметку по id
        /// </summary>
        /// <param name="noteId">Id заметки</param>
        /// <param name="userId">Id пользователя</param>
        /// <returns>Объект заметки или null, если заметки не существует</returns>
        public Task<Note?> GetNoteAsync(Guid userId, Guid noteId, CancellationToken cancellationToken = default);

        /// <summary>
        /// Удаляет заметку по id
        /// </summary>
        /// <param name="noteId">Id заметки</param>
        /// <param name="userId">Id пользователя</param>
        /// <returns>Удаленная заметка или null, если заметки не существует</returns>
        public Task<Note?> DeleteAsync(Guid userId, Guid noteId, CancellationToken cancellationToken = default);

        /// <summary>
        /// Возвращает список всех удаленных заметок пользователя
        /// </summary>
        /// <param name="userId">Id пользователя</param>
        /// <returns>Список заметок или null, если пользователь не найден</returns>
        public Task<List<Note>?> GetAllDeletedAsync(Guid userId, CancellationToken cancellationToken = default);

        /// <summary>
        /// Возвращает список всех удаленных заметок пользователя
        /// </summary>
        /// <param name="userId">Id пользователя</param>
        /// <param name="Since">Фильтр для последнего обновления</param>
        /// <returns>Список заметок или null, если пользователь не найден</returns>
        public Task<List<Note>?> GetAllDeletedAsync(Guid userId, DateTime since, CancellationToken cancellationToken = default);
    }
}
