namespace Firmeza.Domain.Entities;

public class ImportLog
{
    public int Id { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public string FileName { get; set; } = string.Empty;

    public int RowNumber { get; set; }

    public string Level { get; set; } = "Info";

    public string Message { get; set; } = string.Empty;
}
