using DocumentReader.Models;

namespace DocumentReader.Services;

/// <summary>
/// Интерфейс сервиса управления документами.
/// </summary>
public interface IDocumentService
{
    /// <summary>
    /// Получение документа по идентификатору.
    /// </summary>
    /// <param name="documentId">Идентификатор документа.</param>
    /// <returns>Документ.</returns>
    Document GetDocument(int documentId);

    /// <summary>
    /// Сохранение документа.
    /// </summary>
    /// <param name="document">Документ для сохранения.</param>
    void SaveDocument(Document document);
}
