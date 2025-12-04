using DocumentReader.Editors;

namespace DocumentReader.Services;

/// <summary>
/// Фабрика редакторов документов.
/// </summary>
public class EditorFactoryService : IEditorFactoryService
{
    public IEditor Create(string format)
    {
        if (format is null)
            throw new ArgumentNullException(nameof(format));
        // затычка вместо полноценного DI/сбора по аттрибутам
        switch (format.ToLowerInvariant())
        {
            case "fm1":
                return new Fm1DocumentEditor();
            case "fm2":
                return new Fm2DocumentEditor();
            default:
                throw new NotSupportedException($"Формат документа '{format}' не поддерживается.");
        }
    }
}
