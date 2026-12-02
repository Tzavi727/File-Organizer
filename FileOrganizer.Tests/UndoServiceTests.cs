namespace FileOrganizer.Services;

public class UndoServiceTests
{
    [Fact]
    public void ExecuteUndo_WhenActionIsCommitted_ShouldRestoreFileToOriginalPath()
    {
        var undoService = new UndoService();

        string tempDirectory = Path.Combine(Path.GetTempPath(), Path.GetRandomFileName());
        string docDirectory = Path.Combine(tempDirectory, "documents");
        const string fileName = "File.txt";
        string fileOldPath = Path.Combine(tempDirectory, fileName);
        string fileNewPath = Path.Combine(docDirectory, fileName);

        Directory.CreateDirectory(docDirectory);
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
            Directory.Delete(tempDirectory, true);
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

        string tempDirectory = Path.Combine(Path.GetTempPath(), Path.GetRandomFileName());
        string documentDirectory = Path.Combine(tempDirectory, "documents");
        string videoDirectory = Path.Combine(tempDirectory, "videos");
        const string textFileName = "textFile.txt";
        const string videoFileName = "videoFile.mp4";
        string videoFileOldPath = Path.Combine(tempDirectory, videoFileName);
        string videoFileNewPath = Path.Combine(videoDirectory, videoFileName);
        string textFileOldPath = Path.Combine(tempDirectory, textFileName);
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
            Directory.Delete(tempDirectory, true);
        }
    }

    [Fact]
    public void ExecuteUndo_WhenStackHasMultipleActions_ShouldRestoreInOrder()
    {
        var undoService = new UndoService();

        string tempDirectory = Path.Combine(Path.GetTempPath(), Path.GetRandomFileName());
        string documentDirectory = Path.Combine(tempDirectory, "documents");
        string videoDirectory = Path.Combine(tempDirectory, "videos");
        const string textFileName = "textFile.txt";
        const string videoFileName = "videoFile.mp4";
        string videoFileOldPath = Path.Combine(tempDirectory, videoFileName);
        string videoFileNewPath = Path.Combine(videoDirectory, videoFileName);
        string textFileOldPath = Path.Combine(tempDirectory, textFileName);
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
            Directory.Delete(tempDirectory, true);
        }
    }

    [Fact]
    public void ExecuteUndo_WhenFilePathChangedOrFileDeleted_ShouldContinue()
    {
        var undoService = new UndoService();

        string tempDirectory = Path.Combine(Path.GetTempPath(), Path.GetRandomFileName());
        string documentDirectory = Path.Combine(tempDirectory, "documents");
        string videoDirectory = Path.Combine(tempDirectory, "videos");
        const string textFileName = "textFile.txt";
        const string videoFileName = "videoFile.mp4";
        string videoFileOldPath = Path.Combine(tempDirectory, videoFileName);
        string videoFileNewPath = Path.Combine(videoDirectory, videoFileName);
        string textFileOldPath = Path.Combine(tempDirectory, textFileName);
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
            Directory.Delete(tempDirectory, true);
        }
    }
}