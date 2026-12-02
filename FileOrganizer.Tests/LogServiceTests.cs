using System.Text.Json;
using FileOrganizer.Records;
using FileOrganizer.Services;

namespace FileOrganizer.Tests;

public class LogServiceTests
{
    [Fact]
    public void CommitSession_WhenSessionFinished_ShouldWriteLogFile()
    {
        string tempDirectory = Path.Combine(Path.GetTempPath(), Path.GetRandomFileName());
        Directory.CreateDirectory(tempDirectory);
        string logPath = Path.Combine(tempDirectory, "log.json");

        var logService = new LogService(logPath);

        try
        {
            logService.RecordMove("doc.txt", "/temp/a/doc.txt", "/temp/b/doc.txt");
            logService.FinalizeSession();

            Assert.True(File.Exists(logPath));

            string json = File.ReadAllText(logPath);
            var sessions = JsonSerializer.Deserialize<List<SessionLog>>(json);

            Assert.NotNull(sessions);
            Assert.Single(sessions);
            Assert.Single(sessions[0].FilesMoved);
            Assert.Equal("doc.txt", sessions[0].FilesMoved[0].FileName);
        }
        finally
        {
            Directory.Delete(tempDirectory, true);
        }
    }

    [Fact]
    public void FinalizeSession_WhenNoMovesRecorded_WritesEmptySessionList()
    {
        string tempDirectory = Path.Combine(Path.GetTempPath(), Path.GetRandomFileName());
        Directory.CreateDirectory(tempDirectory);
        string logPath = Path.Combine(tempDirectory, "log.json");

        var logService = new LogService(logPath);

        try
        {
            logService.FinalizeSession();

            string json = File.ReadAllText(logPath);
            var sessions = JsonSerializer.Deserialize<List<SessionLog>>(json);

            Assert.NotNull(sessions);
            Assert.Empty(sessions);
        }
        finally
        {
            Directory.Delete(tempDirectory, true);
        }
    }
}