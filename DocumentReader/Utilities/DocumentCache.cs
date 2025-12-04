using DocumentReader.Models;

namespace DocumentReader.Utilities;

/// <summary>
/// Кэш документов.
/// </summary>
public sealed class DocumentCache
{
    private readonly Dictionary<int, Document> _cache = new();

    public void AddOrUpdate(Document document)
    {
        _cache[document.Id] = document;
    }

    public Document? Get(int documentId)
    {
        _cache.TryGetValue(documentId, out var document);
        return document;
    }

    public void Remove(int documentId)
    {
        _cache.Remove(documentId);
    }
}
