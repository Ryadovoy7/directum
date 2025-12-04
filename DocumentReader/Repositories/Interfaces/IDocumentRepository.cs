using DocumentReader.Models;

namespace DocumentReader.Repositories;

/// <summary>
/// Репозиторий документов.
/// </summary>
public interface IDocumentRepository
{
    /// <summary>
    /// Сохранение документа.
    /// </summary>
    /// <param name="document">Документ для сохранения.</param>
    void Save(Document document);

    /// <summary>
    /// Получение документа.
    /// </summary>
    /// <param name="documentId">Идентификатор документа.</param>
    /// <returns>Документ.</returns>
    Document Get(int documentId);

    /// <summary>
    /// Удаление документа.
    /// </summary>
    /// <param name="documentId">Идентификатор документа.</param>
    void Delete(int documentId);
}
