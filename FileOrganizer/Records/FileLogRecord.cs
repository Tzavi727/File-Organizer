namespace FileOrganizer.Records;

public record FileLogRecord
{
    public required string FileName { get; set; }
    public required string OldPath { get; set; }
    public required string NewPath { get; set; }
}