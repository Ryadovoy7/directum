namespace DocumentReader.Services;

/// <summary>
/// Интерфейс меню приложения.
/// </summary>
public interface IApplicationMenu
{
    /// <summary>
    /// Запуск основного цикла приложения.
    /// </summary>
    Task RunAsync();
}
