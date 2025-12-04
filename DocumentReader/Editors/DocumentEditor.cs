namespace DocumentReader.Editors;

public abstract class DocumentEditor : IEditor
{
    public abstract void OpenDocument(string filePath);

    public abstract Task WaitForEditorClose();

    public async Task EditDocument(string filePath)
    {
        OpenDocument(filePath);
        await WaitForEditorClose();
    }
}
