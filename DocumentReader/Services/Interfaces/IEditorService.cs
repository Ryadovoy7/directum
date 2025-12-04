namespace DocumentReader.Services;

/// <summary>
/// Интерфейс сервиса редактирования документов.
/// </summary>
public interface IEditorService
{
    /// <summary>
    /// Редактирование документа.
    /// </summary>
    /// <param name="documentId">Идентификатор документа.</param>
    Task EditDocumentAsync(int documentId);
}
