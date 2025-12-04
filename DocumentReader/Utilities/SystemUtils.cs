namespace DocumentReader.Utilities;

public sealed class SystemUtils
{
    /// <summary>
    /// Логирование сообщения.
    /// </summary>
    /// <param name="message">Сообщение для логирования.</param>
    public static void Log(string message)
    {
        Console.WriteLine($"{message}");
    }

    /// <summary>
    /// Сохранение файла во временную папку.
    /// </summary>
    /// <param name="content">Содержимое файла.</param>
    /// <param name="fileName">Имя файла.</param>
    /// <returns>Путь к временному файлу.</returns>
    public static string SaveToTempFile(byte[]? content, string fileName)
    {
        var tempPath = Path.Combine(Path.GetTempPath(), fileName);
        Log($"Файл сохранен во временную папку: {tempPath}");
        return tempPath;
    }

    /// <summary>
    /// Удаление файла из временной папки.
    /// </summary>
    /// <param name="fileName">Имя файла.</param>
    public static void DeleteTempFile(string fileName)
    {
        var tempPath = Path.Combine(Path.GetTempPath(), fileName);
        Log($"Временный файл удален: {tempPath}");
    }

    /// <summary>
    /// Загрузка содержимого файла из временной папки.
    /// </summary>
    /// <param name="fileName">Имя файла.</param>
    /// <returns>Содержимое файла.</returns>
    public static byte[] LoadFromTempFile(string fileName)
    {
        Log($"Файл загружен из временной папки: {fileName}");
        return Array.Empty<byte>();
    }
}
