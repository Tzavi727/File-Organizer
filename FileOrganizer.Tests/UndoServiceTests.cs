namespace FileOrganizer.Services;

public class UndoServiceTests
{
    [Fact]
    public void ExecuteUndo_WhenActionIsCommitted_ShouldRestoreFileToOriginalPath()
    {
        var undoService = new UndoService();

        string tempDir = Path.Combine(Path.GetTempPath(), Path.GetRandomFileName());
        string docDir = Path.Combine(tempDir, "documents");
        const string fileName = "File.txt";
        string fileOldPath = Path.Combine(tempDir, fileName);
        string fileNewPath = Path.Combine(docDir, fileName);

        Directory.CreateDirectory(docDir);
        File.WriteAllText(fileNewPath, string.Empty);

        try
        {
            undoService.AddToCurrentAction(fileName, fileOldPath, fileNewPath);
            undoService.CommitLastAction();
            undoService.ExecuteUndo();
            Assert.True(File.Exists(fileOldPath));
            Assert.False(File.Exists(fileNewPath));
        }
        finally
        {
            Directory.Delete(tempDir, true);
        }
    }

    [Fact]
    public void ExecuteUndo_WhenCurrentActionIsEmpty_ShouldDoNothing()
    {
        var undoService = new UndoService();

        var exception = Record.Exception(() =>
        {
            undoService.CommitLastAction();
            undoService.ExecuteUndo();
        });

        Assert.Null(exception);
    }

    [Fact]
    public void ExecuteUndo_WhenCurrentActionHasMultipleActions_ShouldRestoreAllFilesToOriginalPath()
    {
        var undoService = new UndoService();

        string tempDir = Path.Combine(Path.GetTempPath(), Path.GetRandomFileName());
        string documentDirectory = Path.Combine(tempDir, "documents");
        string videoDirectory = Path.Combine(tempDir, "videos");
        const string textFileName = "textFile.txt";
        const string videoFileName = "videoFile.mp4";
        string videoFileOldPath = Path.Combine(tempDir, videoFileName);
        string videoFileNewPath = Path.Combine(videoDirectory, videoFileName);
        string textFileOldPath = Path.Combine(tempDir, textFileName);
        string textFileNewPath = Path.Combine(documentDirectory, textFileName);

        Directory.CreateDirectory(documentDirectory);
        Directory.CreateDirectory(videoDirectory);
        File.WriteAllText(textFileNewPath, string.Empty);
        File.WriteAllText(videoFileNewPath, string.Empty);

        try
        {
            undoService.AddToCurrentAction(textFileName, textFileOldPath, textFileNewPath);
            undoService.AddToCurrentAction(videoFileName, videoFileOldPath, videoFileNewPath);
            undoService.CommitLastAction();
            undoService.ExecuteUndo();
            Assert.True(File.Exists(textFileOldPath));
            Assert.True(File.Exists(videoFileOldPath));
            Assert.False(File.Exists(textFileNewPath));
            Assert.False(File.Exists(videoFileNewPath));
        }
        finally
        {
            Directory.Delete(tempDir, true);
        }
    }

    [Fact]
    public void ExecuteUndo_WhenStackHasMultipleActions_ShouldRestoreInOrder()
    {
        var undoService = new UndoService();

        string tempDir = Path.Combine(Path.GetTempPath(), Path.GetRandomFileName());
        string documentDirectory = Path.Combine(tempDir, "documents");
        string videoDirectory = Path.Combine(tempDir, "videos");
        const string textFileName = "textFile.txt";
        const string videoFileName = "videoFile.mp4";
        string videoFileOldPath = Path.Combine(tempDir, videoFileName);
        string videoFileNewPath = Path.Combine(videoDirectory, videoFileName);
        string textFileOldPath = Path.Combine(tempDir, textFileName);
        string textFileNewPath = Path.Combine(documentDirectory, textFileName);

        Directory.CreateDirectory(documentDirectory);
        Directory.CreateDirectory(videoDirectory);
        File.WriteAllText(textFileNewPath, string.Empty);
        File.WriteAllText(videoFileNewPath, string.Empty);

        try
        {
            undoService.AddToCurrentAction(textFileName, textFileOldPath, textFileNewPath);
            undoService.CommitLastAction();
            undoService.AddToCurrentAction(videoFileName, videoFileOldPath, videoFileNewPath);
            undoService.CommitLastAction();
            
            undoService.ExecuteUndo();
            Assert.True(File.Exists(videoFileOldPath));
            Assert.False(File.Exists(videoFileNewPath));
            Assert.False(File.Exists(textFileOldPath));
            Assert.True(File.Exists(textFileNewPath));
            
            undoService.ExecuteUndo();
            Assert.True(File.Exists(textFileOldPath));
            Assert.False(File.Exists(textFileNewPath));
        }
        finally
        {
            Directory.Delete(tempDir, true);
        }
    }

    [Fact]
    public void ExecuteUndo_WhenFilePathChangedOrFileDeleted_ShouldContinue()
    {
        var undoService = new UndoService();

        string tempDir = Path.Combine(Path.GetTempPath(), Path.GetRandomFileName());
        string documentDirectory = Path.Combine(tempDir, "documents");
        string videoDirectory = Path.Combine(tempDir, "videos");
        const string textFileName = "textFile.txt";
        const string videoFileName = "videoFile.mp4";
        string videoFileOldPath = Path.Combine(tempDir, videoFileName);
        string videoFileNewPath = Path.Combine(videoDirectory, videoFileName);
        string textFileOldPath = Path.Combine(tempDir, textFileName);
        string textFileNewPath = Path.Combine(documentDirectory, textFileName);

        Directory.CreateDirectory(documentDirectory);
        Directory.CreateDirectory(videoDirectory);
        File.WriteAllText(textFileNewPath, string.Empty);
        File.WriteAllText(videoFileNewPath, string.Empty);

        try
        {
            undoService.AddToCurrentAction(textFileName, textFileOldPath, textFileNewPath);
            undoService.AddToCurrentAction(videoFileName, videoFileOldPath, videoFileNewPath);
            undoService.CommitLastAction();
            
            File.Delete(videoFileNewPath);
            
            var exception = Record.Exception(undoService.ExecuteUndo);
            Assert.Null(exception);
            Assert.True(File.Exists(textFileOldPath));
            Assert.False(File.Exists(textFileNewPath));
            Assert.False(File.Exists(videoFileOldPath));
            Assert.False(File.Exists(videoFileNewPath));
        }
        finally
        {
            Directory.Delete(tempDir, true);
        }
    }
}