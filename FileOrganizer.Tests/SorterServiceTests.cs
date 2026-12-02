using FileOrganizer.Services;

namespace FileOrganizer.Tests;

public class SorterServiceTests
{
    [Fact]
    public void ExecuteOrganization_WhenFileRuleIsNotFound_ReturnsEmptyList()
    {
        var ruleService = new RuleService();
        var sorter = new SorterService(ruleService);

        string tempDirectory = Path.Combine(Path.GetTempPath(), Path.GetRandomFileName());
        const string fileName = "FileRuleThatIsNotRegistered.test";
        string filePath = Path.Combine(tempDirectory, fileName);

        Directory.CreateDirectory(tempDirectory);
        File.WriteAllText(filePath, string.Empty);

        try
        {
            var movedFiles = sorter.ExecuteOrganization(tempDirectory);
            Assert.Empty(movedFiles);
            Assert.True(File.Exists(filePath));
        }
        finally
        {
            Directory.Delete(tempDirectory, true);
        }
    }

    [Fact]
    public void ExecuteOrganization_WhenFileRuleExists_ReturnsMovedFileRecord()
    {
        var ruleService = new RuleService();
        var sorter = new SorterService(ruleService);

        ruleService.SetNewRule("txt", "documents");

        string tempDirectory = Path.Combine(Path.GetTempPath(), Path.GetRandomFileName());
        const string fileName = "FileRuleThatIsRegistered.txt";
        string filePath = Path.Combine(tempDirectory, fileName);

        Directory.CreateDirectory(tempDirectory);
        File.WriteAllText(filePath, string.Empty);

        try
        {
            var movedFiles = sorter.ExecuteOrganization(tempDirectory);
            Assert.Single(movedFiles);
            Assert.False(File.Exists(filePath));
            Assert.True(File.Exists(Path.Combine(tempDirectory, "documents", fileName)));
            Assert.Equal(fileName, movedFiles[0].FileName);
        }
        finally
        {
            Directory.Delete(tempDirectory, true);
        }
    }

    [Fact]
    public void ExecuteOrganizationByExtension_MultipleExtensions_MovesOnlyMatchingExtension()
    {
        var ruleService = new RuleService();
        var sorter = new SorterService(ruleService);

        string tempDirectory = Path.Combine(Path.GetTempPath(), Path.GetRandomFileName());
        const string textFileName = "FileRuleThatIsRegistered.txt";
        const string videoFileName = "FileRuleThatIsNotRegistered.mp4";
        string textFilePath = Path.Combine(tempDirectory, textFileName);
        string videoFilePath = Path.Combine(tempDirectory, videoFileName);

        Directory.CreateDirectory(tempDirectory);
        File.WriteAllText(textFilePath, string.Empty);
        File.WriteAllText(videoFilePath, string.Empty);

        try
        {
            var movedFiles = sorter.ExecuteOrganizationByExtension(tempDirectory, "txt", "documents");
            Assert.Single(movedFiles);
            Assert.False(File.Exists(textFilePath));
            Assert.True(File.Exists(Path.Combine(tempDirectory, "documents", textFileName)));
            Assert.True(File.Exists(videoFilePath));
            Assert.Equal(textFileName, movedFiles[0].FileName);
        }
        finally
        {
            Directory.Delete(tempDirectory, true);
        }
    }

    [Fact]
    public void ExecuteOrganization_MultipleExtensions_MovesAllMatchingExtensions()
    {
        var ruleService = new RuleService();
        var sorter = new SorterService(ruleService);

        ruleService.SetNewRule("txt", "documents");
        ruleService.SetNewRule("png", "images");

        string tempDirectory = Path.Combine(Path.GetTempPath(), Path.GetRandomFileName());
        const string textFileName = "PlaceholderText.txt";
        const string imageFileName = "PlaceholderTexture.png";
        string textFilePath = Path.Combine(tempDirectory, textFileName);
        string imageFilePath = Path.Combine(tempDirectory, imageFileName);

        Directory.CreateDirectory(tempDirectory);
        File.WriteAllText(textFilePath, string.Empty);
        File.WriteAllText(imageFilePath, string.Empty);

        try
        {
            var movedFiles = sorter.ExecuteOrganization(tempDirectory);
            Assert.False(File.Exists(textFilePath));
            Assert.False(File.Exists(imageFilePath));
            Assert.True(File.Exists(Path.Combine(tempDirectory, "documents", textFileName)));
            Assert.True(File.Exists(Path.Combine(tempDirectory, "images", imageFileName)));
            Assert.Equal(2, movedFiles.Count);
            Assert.Contains(movedFiles, f => f.FileName == textFileName);
            Assert.Contains(movedFiles, f => f.FileName == imageFileName);
        }
        finally
        {
            Directory.Delete(tempDirectory, true);
        }
    }
}