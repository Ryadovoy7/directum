using DocumentReader.Models;
using DocumentReader.Repositories;
using DocumentReader.Utilities;

namespace DocumentReader.Services;

/// <summary>
/// Сервис управления документами.
/// </summary>
public class DocumentService : IDocumentService
{
    /// <summary>
    /// Репозиторий документов.
    /// </summary>
    private readonly IDocumentRepository _repository;

    public DocumentService(IDocumentRepository repository)
    {
        _repository = repository ?? throw new ArgumentNullException(nameof(repository));
    }

    public Document GetDocument(int documentId)
    {
        var document = _repository.Get(documentId);
        SystemUtils.Log($"Документ с ID {documentId} получен из репозитория.");

        return document;
    }

    public void SaveDocument(Document document)
    {
        _repository.Save(document);
    }
}
