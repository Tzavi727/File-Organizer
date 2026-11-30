using System.Collections.Generic;
using FileOrganizer.Interfaces;
using FileOrganizer.Records;

namespace FileOrganizer.Services;

public class TrackedSorterService : ISorterService
{
    private readonly ISorterService _innerSorter;
    private readonly ILogService _logService;
    private readonly IUndoService _undoService;

    public TrackedSorterService(ISorterService innerSorter, ILogService logService, IUndoService undoService)
    {
        _innerSorter = innerSorter;
        _logService = logService;
        _undoService = undoService;
    }

    public List<FileRecord> ExecuteOrganization(string path)
    {
        var movedFiles = _innerSorter.ExecuteOrganization(path);

        TrackMoves(movedFiles);

        _logService.FinalizeSession();
        _undoService.CommitLastAction();
        return movedFiles;
    }

    public List<FileRecord> ExecuteOrganizationByExtension(string path, string extension, string destination)
    {
        var movedFiles = _innerSorter.ExecuteOrganizationByExtension(path, extension, destination);

        TrackMoves(movedFiles);

        _logService.FinalizeSession();
        _undoService.CommitLastAction();
        return movedFiles;
    }

    private void TrackMoves(IList<FileRecord> movedFiles)
    {
        foreach (var move in movedFiles)
        {
            _undoService.AddToCurrentAction(move.FileName, move.SourcePath, move.DestinationPath);
            _logService.RecordMove(move.FileName, move.SourcePath, move.DestinationPath);
        }
    }
}