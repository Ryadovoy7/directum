using DocumentReader.Utilities;

namespace DocumentReader.Editors;

public sealed class Fm2DocumentEditor : DocumentEditor, IEditor
{
    public override async Task WaitForEditorClose()
    {
        for (int i = 0; i < 5; i++)
        {
            SystemUtils.Log("Ожидание завершения работы приложения Fm2Editor...");
            await Task.Delay(1000);
        }
    }

    public override void OpenDocument(string filePath)
    {
        SystemUtils.Log($"Файл {filePath} открыт в Fm2Editor.");
    }
}
