using FileOrganizer.Services;

namespace FileOrganizer.Tests;

public class SorterServiceTests
{
    [Fact]
    public void ExecuteOrganization_WhenFileRuleIsNotFound_ReturnsEmptyList()
    {
        var ruleService = new RuleService();
        var sorter = new SorterService(ruleService);

        string fakePath = Path.Combine(Path.GetTempPath(), Path.GetRandomFileName());
        string fakeFileName = "FileRuleThatIsNotRegistered.test";
        string fakeFile = Path.Combine(fakePath, fakeFileName);

        Directory.CreateDirectory(fakePath);
        File.WriteAllText(fakeFile, string.Empty);

        try
        {
            var movedFiles = sorter.ExecuteOrganization(fakePath);
            Assert.Empty(movedFiles);
            Assert.True(File.Exists(fakeFile));
        }
        finally
        {
            Directory.Delete(fakePath, true);
        }
    }

    [Fact]
    public void ExecuteOrganization_WhenFileRuleExists_ReturnsMovedFileRecord()
    {
        var ruleService = new RuleService();
        var sorter = new SorterService(ruleService);

        ruleService.SetNewRule("txt", "documents");

        string fakePath = Path.Combine(Path.GetTempPath(), Path.GetRandomFileName());
        const string fakeFileName = "FileRuleThatIsRegistered.txt";
        string fakeFile = Path.Combine(fakePath, fakeFileName);

        Directory.CreateDirectory(fakePath);
        File.WriteAllText(fakeFile, string.Empty);

        try
        {
            var movedFiles = sorter.ExecuteOrganization(fakePath);
            Assert.Single(movedFiles);
            Assert.False(File.Exists(fakeFile));
            Assert.True(File.Exists(Path.Combine(fakePath, "documents", fakeFileName)));
            Assert.Equal(fakeFileName, movedFiles[0].FileName);
        }
        finally
        {
            Directory.Delete(fakePath, true);
        }
    }

    [Fact]
    public void ExecuteOrganizationByExtension_MultipleExtensions_MovesOnlyMatchingExtension()
    {
        var ruleService = new RuleService();
        var sorter = new SorterService(ruleService);

        string fakePath = Path.Combine(Path.GetTempPath(), Path.GetRandomFileName());
        const string fakeFileNameDotTxt = "FileRuleThatIsRegistered.txt";
        const string fakeFileNameDotTest = "FileRuleThatIsNotRegistered.test";
        string fakeFileTxt = Path.Combine(fakePath, fakeFileNameDotTxt);
        string fakeFileTest = Path.Combine(fakePath, fakeFileNameDotTest);

        Directory.CreateDirectory(fakePath);
        File.WriteAllText(fakeFileTxt, string.Empty);
        File.WriteAllText(fakeFileTest, string.Empty);

        try
        {
            var movedFiles = sorter.ExecuteOrganizationByExtension(fakePath, "txt", "documents");
            Assert.Single(movedFiles);
            Assert.False(File.Exists(fakeFileTxt));
            Assert.True(File.Exists(Path.Combine(fakePath, "documents", fakeFileNameDotTxt)));
            Assert.True(File.Exists(fakeFileTest));
            Assert.Equal(fakeFileNameDotTxt, movedFiles[0].FileName);
        }
        finally
        {
            Directory.Delete(fakePath, true);
        }
    }

    [Fact]
    public void ExecuteOrganization_MultipleExtensions_MovesAllMatchingExtensions()
    {
        var ruleService = new RuleService();
        var sorter = new SorterService(ruleService);

        ruleService.SetNewRule("txt", "documents");
        ruleService.SetNewRule("png", "images");

        string fakePath = Path.Combine(Path.GetTempPath(), Path.GetRandomFileName());
        const string fakeFileNameDotTxt = "PlaceholderText.txt";
        const string fakeFileNameDotPng = "PlaceholderTexture.png";
        string fakeFileTxt = Path.Combine(fakePath, fakeFileNameDotTxt);
        string fakeFilePng = Path.Combine(fakePath, fakeFileNameDotPng);

        Directory.CreateDirectory(fakePath);
        File.WriteAllText(fakeFileTxt, string.Empty);
        File.WriteAllText(fakeFilePng, string.Empty);

        try
        {
            var movedFiles = sorter.ExecuteOrganization(fakePath);
            Assert.False(File.Exists(fakeFileTxt));
            Assert.False(File.Exists(fakeFilePng));
            Assert.True(File.Exists(Path.Combine(fakePath, "documents", fakeFileNameDotTxt)));
            Assert.True(File.Exists(Path.Combine(fakePath, "images", fakeFileNameDotPng)));
            Assert.Equal(2, movedFiles.Count);
            Assert.Contains(movedFiles, f => f.FileName == fakeFileNameDotTxt);
            Assert.Contains(movedFiles, f => f.FileName == fakeFileNameDotPng);
        }
        finally
        {
            Directory.Delete(fakePath, true);
        }
    }
}