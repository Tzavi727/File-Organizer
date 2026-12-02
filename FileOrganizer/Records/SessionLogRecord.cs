using System.Collections.Generic;

namespace FileOrganizer.Records;

public record SessionLog
{
    public required string SessionId { get; set; }
    public required string Timestamp { get; set; }
    public required List<FileLogRecord> FilesMoved { get; set; }
}