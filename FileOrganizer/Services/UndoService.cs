using System.Collections.Generic;
using System.IO;
using System.Linq;
using FileOrganizer.Interfaces;

namespace FileOrganizer.Services;

internal class UndoService : IUndoService
{
    private record UndoRecord(string FileName, string OldPath, string NewPath);

    private readonly List<UndoRecord> _currentAction = new();

    private readonly Stack<List<UndoRecord>> _undoStack = new();

    public void AddToCurrentAction(string fileName, string oldPath, string newPath)
    {
        _currentAction.Add(new UndoRecord(fileName, oldPath, newPath));
    }

    public void CommitLastAction()
    {
        if (_currentAction.Count <= 0) return;
        _undoStack.Push(new List<UndoRecord>(_currentAction));
        ClearCurrentActionList();
    }

    public void ClearCurrentActionList()
    {
        _currentAction.Clear();
    }

    public void ExecuteUndo()
    {
        if (_undoStack.Count <= 0) return;
        
        var lastMovedFiles = _undoStack.Pop();
        
        foreach (var file in lastMovedFiles.Where(file => File.Exists(file.NewPath)))
        {
            File.Move(file.NewPath, file.OldPath, overwrite: true);
        }
    }
}