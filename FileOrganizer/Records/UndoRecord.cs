namespace FileOrganizer.Records;

public record UndoRecord(string FileName, string OldPath, string NewPath);