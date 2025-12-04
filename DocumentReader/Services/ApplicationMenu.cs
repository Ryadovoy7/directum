using DocumentReader.Utilities;

namespace DocumentReader.Services;

/// <summary>
/// Меню приложения.
/// </summary>
public class ApplicationMenu
{
    /// <summary>
    /// Сервис редактора документов.
    /// </summary>
    private readonly IEditorService _editorService;

    public ApplicationMenu(IEditorService editorService)
    {
        _editorService = editorService ?? throw new ArgumentNullException(nameof(editorService));
    }

    public async Task RunAsync()
    {
        bool quit = false;
        while (!quit)
        {
            DisplayMainMenu();
            var input = Console.ReadLine();

            quit = await ProcessCommandAsync(input);

            if (!quit)
            {
                Console.WriteLine("Нажмите Enter, чтобы продолжить...");
                Console.ReadLine();
            }
        }
    }

    /// <summary>
    /// Отображение главного меню.
    /// </summary>
    private static void DisplayMainMenu()
    {
        Console.WriteLine(
            @"Введите команду:
            1 - Редактировать документ №1 (fm1)
            2 - Редактировать документ №2 (fm2)
            q - Выйти из приложения"
        );
    }

    /// <summary>
    /// Обработка команды пользователя.
    /// </summary>
    /// <param name="input">Ввод пользователя.</param>
    /// <returns>Возвращает true, если нужно выйти из приложения.</returns>
    private async Task<bool> ProcessCommandAsync(string? input)
    {
        switch (input)
        {
            case "1":
                await HandleEditDocument(1);
                break;
            case "2":
                await HandleEditDocument(2);
                break;
            case "q":
                return true;
            default:
                SystemUtils.Log("Неизвестная команда");
                break;
        }

        return false;
    }

    /// <summary>
    /// Обработка команды редактирования документа.
    /// </summary>
    /// <param name="documentId">Идентификатор документа.</param>
    private async Task HandleEditDocument(int documentId)
    {
        try
        {
            await _editorService.EditDocumentAsync(documentId);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Ошибка при редактировании документа: {ex.Message}");
        }
    }
}
