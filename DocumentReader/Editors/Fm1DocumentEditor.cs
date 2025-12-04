using DocumentReader.Utilities;

namespace DocumentReader.Editors;

public sealed class Fm1DocumentEditor : DocumentEditor, IEditor
{
    public override async Task WaitForEditorClose()
    {
        for (int i = 0; i < 5; i++)
        {
            SystemUtils.Log("Ожидание завершения работы приложения Fm1Editor...");
            await Task.Delay(1000);
        }
    }

    public override void OpenDocument(string filePath)
    {
        SystemUtils.Log($"Файл {filePath} открыт в Fm1Editor.");
    }
}
