using DocumentReader.Repositories;
using DocumentReader.Services;

namespace DocumentReader;

public static class Program
{
    public static async Task Main(string[] args)
    {
        await RunApplicationAsync();
    }

    /// <summary>
    /// Запуск основного цикла приложения.
    /// </summary>
    private static async Task RunApplicationAsync()
    {
        // "Регистрируем" сервисы
        var repository = new DocumentSqlServerRepository();
        var documentService = new DocumentService(repository);
        var documentCachedService = new DocumentCachedService(documentService);
        var editorFactory = new EditorFactoryService();
        var editorService = new EditorService(documentCachedService, editorFactory);
        var menu = new ApplicationMenu(editorService);

        await menu.RunAsync();
    }
}
