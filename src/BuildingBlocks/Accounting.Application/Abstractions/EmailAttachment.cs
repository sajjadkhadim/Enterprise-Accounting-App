namespace Accounting.Application.Abstractions;

public sealed class EmailAttachment
{
    public string FileName { get; }
    public byte[] Content { get; }
    public string ContentType { get; }

    public EmailAttachment(
        string fileName,
        byte[] content,
        string contentType)
    {
        FileName = fileName;
        Content = content;
        ContentType = contentType;
    }
}