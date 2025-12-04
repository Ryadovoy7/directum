namespace DocumentReader.Editors;

/// <summary>
/// Интерфейс редактора документов.
/// </summary>
public interface IEditor
{
    /// <summary>
    /// Открытие документа.
    /// </summary>
    /// <param name="filePath">Путь к файлу документа.</param>
    void OpenDocument(string filePath);

    /// <summary>
    /// Ожидание закрытия программы редактора.
    /// </summary>
    Task WaitForEditorClose();

    /// <summary>
    /// Редактирование документа.
    /// </summary>
    /// <param name="filePath">Путь к файлу документа.</param>
    Task EditDocument(string filePath);
}
