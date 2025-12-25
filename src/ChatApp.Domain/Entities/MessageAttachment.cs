namespace ChatApp.Domain.Entities;

public class MessageAttachment
{
    public Guid AttachmentId { get; set; }

    public Guid MessageId { get; set; }
    public Message Message { get; set; }

    // File metadata
    public string FileName { get; set; }
    public string FileUrl { get; set; }
    public string ContentType { get; set; } // image/png, application/pdf, etc
    public long FileSize { get; set; } // bytes

    // Optional extras
    public DateTime UploadedAt { get; set; }
}

public enum AttachmentType
{
    Audio,
    Video,
    Image,
    File
}