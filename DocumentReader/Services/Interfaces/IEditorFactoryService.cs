using DocumentReader.Editors;

namespace DocumentReader.Services;

/// <summary>
/// Интерфейс фабрики редакторов документов.
/// </summary>
public interface IEditorFactoryService
{
    /// <summary>
    /// Создание редактора для указанного формата.
    /// </summary>
    /// <param name="format">Формат документа.</param>
    /// <returns>Редактор документа.</returns>
    IEditor Create(string format);
}
