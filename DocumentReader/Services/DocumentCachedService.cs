using DocumentReader.Models;
using DocumentReader.Utilities;

namespace DocumentReader.Services;

/// <summary>
/// Обертка над сервисом документов с использованием кэша.
/// </summary>
public class DocumentCachedService : IDocumentService
{
    /// <summary>
    /// Сервис документов.
    /// </summary>
    private readonly IDocumentService _documentService;

    public DocumentCachedService(IDocumentService documentService)
    {
        _documentService = documentService ?? throw new ArgumentNullException(nameof(documentService));
    }

    public Document GetDocument(int documentId)
    {
        var cachedDocument = DocumentCache.Get(documentId);
        if (cachedDocument is not null)
        {
            SystemUtils.Log($"Документ с ID {documentId} получен из кэша.");
            return cachedDocument;
        }

        var document = _documentService.GetDocument(documentId);
        DocumentCache.AddOrUpdate(document);

        return document;
    }

    public void SaveDocument(Document document)
    {
        _documentService.SaveDocument(document);
        DocumentCache.AddOrUpdate(document);
    }
}
