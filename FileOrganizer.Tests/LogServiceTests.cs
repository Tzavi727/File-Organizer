using System.Text.Json;
using FileOrganizer.Services;

namespace FileOrganizer.Tests;

public class LogServiceTests
{
    [Fact]
    public void CommitSession_WhenSessionFinished_ShouldWriteLogFile()
    {
        string tempDir = Path.Combine(Path.GetTempPath(), Path.GetRandomFileName());
        Directory.CreateDirectory(tempDir);
        string logPath = Path.Combine(tempDir, "log.json");
        
        var logService = new LogService(logPath);

        try
        {
            logService.RecordMove("doc.txt", "/temp/a/doc.txt", "/temp/b/doc.txt");
            logService.FinalizeSession();
            
            Assert.True(File.Exists(logPath));
            
            string json = File.ReadAllText(logPath);
            var sessions = JsonSerializer.Deserialize<List<LogService.SessionLog>>(json);
            
            Assert.NotNull(sessions);
            Assert.Single(sessions);
            Assert.Single(sessions[0].FilesMoved);
            Assert.Equal("doc.txt", sessions[0].FilesMoved[0].FileName);
        }
        finally
        {
            Directory.Delete(tempDir, true);
        }
    }

    [Fact]
    public void FinalizeSession_WhenNoMovesRecorded_WritesEmptySessionList()
    {
        string tempDir = Path.Combine(Path.GetTempPath(), Path.GetRandomFileName());
        Directory.CreateDirectory(tempDir);
        string logPath = Path.Combine(tempDir, "log.json");
        
        var logService = new LogService(logPath);

        try
        {
            logService.FinalizeSession();
            
            string json = File.ReadAllText(logPath);
            var sessions = JsonSerializer.Deserialize<List<LogService.SessionLog>>(json);
            
            Assert.NotNull(sessions);
            Assert.Empty(sessions);
        }
        finally
        {
            Directory.Delete(tempDir, true);
        }
    }
}