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
    /// Кэш документов.
    /// </summary>
    private readonly DocumentCache _cache;

    /// <summary>
    /// Репозиторий документов.
    /// </summary>
    private readonly IDocumentRepository _repository;

    public DocumentService(DocumentCache cache, IDocumentRepository repository)
    {
        _cache = cache ?? throw new ArgumentNullException(nameof(cache));
        _repository = repository ?? throw new ArgumentNullException(nameof(repository));
    }

    public Document GetDocument(int documentId)
    {
        var cachedDocument = _cache.Get(documentId);
        if (cachedDocument is not null)
        {
            SystemUtils.Log($"Документ с ID {documentId} получен из кэша.");
            return cachedDocument;
        }

        var document = _repository.Get(documentId);
        SystemUtils.Log($"Документ с ID {documentId} получен из репозитория.");
        _cache.AddOrUpdate(document);

        return document;
    }

    public void SaveDocument(Document document)
    {
        _repository.Save(document);
        _cache.AddOrUpdate(document);
    }
}
