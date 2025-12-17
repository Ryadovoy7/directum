using DocumentReader.Models;

namespace DocumentReader.Utilities;

/// <summary>
/// Кэш документов.
/// </summary>
public static class DocumentCache
{
    private static Dictionary<int, Document> _cache = new();

    public static void AddOrUpdate(Document document)
    {
        _cache[document.Id] = document;
    }

    public static Document? Get(int documentId)
    {
        _cache.TryGetValue(documentId, out var document);
        return document;
    }

    public static void Remove(int documentId)
    {
        _cache.Remove(documentId);
    }
}
