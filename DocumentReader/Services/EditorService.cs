using DocumentReader.Models;
using DocumentReader.Utilities;

namespace DocumentReader.Services;

/// <summary>
/// Сервис редактора документов.
/// </summary>
public class EditorService : IEditorService
{
    /// <summary>
    /// Сервис управления документами.
    /// </summary>
    private readonly IDocumentService _documentService;

    /// <summary>
    /// Фабрика редакторов документов.
    /// </summary>
    private readonly IEditorFactoryService _editorFactory;

    public EditorService(IDocumentService documentService, IEditorFactoryService editorFactory)
    {
        _documentService =
            documentService ?? throw new ArgumentNullException(nameof(documentService));
        _editorFactory = editorFactory ?? throw new ArgumentNullException(nameof(editorFactory));
    }

    public async Task EditDocumentAsync(int documentId)
    {
        var document = _documentService.GetDocument(documentId);
        var fileName = GetFileName(document);
        var tempPath = SystemUtils.SaveToTempFile(document.Content, fileName);

        try
        {
            var editor = _editorFactory.Create(document.Format);
            await editor.EditDocument(tempPath);
            document.Content = SystemUtils.LoadFromTempFile(tempPath);
            _documentService.SaveDocument(document);
        }
        finally
        {
            SystemUtils.DeleteTempFile(tempPath);
        }
    }

    /// <summary>
    /// Получение имени файла для документа.
    /// </summary>
    /// <param name="document">Документ.</param>
    /// <returns>Имя файла.</returns>
    private static string GetFileName(Document document)
    {
        return $"{document.Name}.{document.Format}";
    }
}
