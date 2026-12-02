using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text.Json;
using FileOrganizer.Configuration;
using FileOrganizer.Interfaces;
using FileOrganizer.Records;

namespace FileOrganizer.Services;

public class LogService : ILogService
{
    private readonly string _logFilePath;

    public LogService(string logFilePath)
    {
        _logFilePath = logFilePath;
    }

    private readonly List<FileLogRecord> _sessionBuffer = new();
    private readonly List<SessionLog> _fullLog = new();

    public void RecordMove(string fileName, string oldPath, string newPath)
    {
        _sessionBuffer.Add(new FileLogRecord
        {
            FileName = fileName,
            OldPath = oldPath,
            NewPath = newPath
        });
    }

    public void CommitSession()
    {
        if (_sessionBuffer.Count == 0) return;

        _fullLog.Add(new SessionLog
        {
            SessionId = Guid.NewGuid().ToString().Substring(0, 8),
            Timestamp = DateTime.Now.ToString("g", CultureInfo.InvariantCulture),
            FilesMoved = new List<FileLogRecord>(_sessionBuffer)
        });

        _sessionBuffer.Clear();
    }


    public void SaveLog()
    {
        List<SessionLog> fullLog = new();

        if (File.Exists(_logFilePath))
        {
            try
            {
                string jsonText = File.ReadAllText(_logFilePath);
                fullLog = JsonSerializer.Deserialize<List<SessionLog>>(jsonText) ?? new List<SessionLog>();
            }
            catch (Exception)
            {
                fullLog = new List<SessionLog>();
            }
        }

        fullLog.AddRange(_fullLog);

        var options = new JsonSerializerOptions { WriteIndented = true };
        string newJson = JsonSerializer.Serialize(fullLog, options);
        AppPaths.EnsureParentDirectory(_logFilePath);
        File.WriteAllText(_logFilePath, newJson);

        _fullLog.Clear();
    }

    public void FinalizeSession()
    {
        CommitSession();
        SaveLog();
    }
}