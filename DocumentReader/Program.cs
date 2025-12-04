using DocumentReader.Repositories;
using DocumentReader.Services;
using DocumentReader.Utilities;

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
        var cache = new DocumentCache();
        var repository = new DocumentSqlServerRepository();
        var documentService = new DocumentService(cache, repository);
        var editorFactory = new EditorFactoryService();
        var editorService = new EditorService(documentService, editorFactory);
        var menu = new ApplicationMenu(editorService);

        await menu.RunAsync();
    }
}
