using DocumentReader.Models;
using DocumentReader.Utilities;

namespace DocumentReader.Repositories;

public sealed class DocumentSqlServerRepository : IDocumentRepository
{
    public void Delete(int documentId)
    {
        SystemUtils.Log($"Документ с ID {documentId} удален из SQL Server.");
    }

    public Document Get(int documentId)
    {
        SystemUtils.Log($"Документ с ID {documentId} получен из SQL Server.");

        switch (documentId)
        {
            case 1:
                return new Document(documentId, "DocOne", "fm1", null);
            case 2:
                return new Document(documentId, "DocTwo", "fm2", null);
            default:
                throw new Exception("Документ не найден.");
        }
    }

    public void Save(Document document)
    {
        SystemUtils.Log($"Документ с ID {document.Id} сохранен в SQL Server.");
    }
}
