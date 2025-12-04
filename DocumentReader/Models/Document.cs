namespace DocumentReader.Models;

public class Document
{
    public int Id { get; set; }
    public string Name { get; set; }
    public string Format { get; set; }
    public byte[]? Content { get; set; }

    public Document(int id, string name, string format, byte[]? content)
    {
        Id = id;
        Name = name;
        Format = format;
        Content = content;
    }

    public void SetContent(byte[]? content)
    {
        Content = content;
    }
}
