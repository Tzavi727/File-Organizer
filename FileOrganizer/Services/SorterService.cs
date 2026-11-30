using System.Collections.Generic;
using System.IO;
using FileOrganizer.Interfaces;
using FileOrganizer.Records;

namespace FileOrganizer.Services;

public class SorterService : ISorterService
{
    private readonly RuleService _ruleService;

    public SorterService(RuleService ruleService)
    {
        _ruleService = ruleService;
    }

    private FileRecord MoveFile(string file, string destinationFolder, string path)
    {
        string targetFolder = Path.Combine(path, destinationFolder);
        Directory.CreateDirectory(targetFolder);
        string fileName = Path.GetFileName(file);
        string finalPath = Path.Combine(targetFolder, fileName);
        File.Move(file, finalPath, true);

        return new FileRecord(fileName, file, finalPath);
    }

    public List<FileRecord> ExecuteOrganization(string path)
    {
        var movedFiles = new List<FileRecord>();
        if (string.IsNullOrWhiteSpace(path) || !Path.Exists(path))
        {
            return movedFiles;
        }

        string[] files = Directory.GetFiles(path);
        foreach (string file in files)
        {
            string extension = Path.GetExtension(file).TrimStart('.');

            if (!_ruleService.ContainsRule(extension))
                continue;

            if (!_ruleService.TryGetExtensionFolder(extension, out string destinationFolder))
            {
                continue;
            }
            movedFiles.Add(MoveFile(file, destinationFolder, path));
        }
        return movedFiles;
    }

    public List<FileRecord> ExecuteOrganizationByExtension(string path, string extension, string destinationFolder)
    {
        var movedFiles = new List<FileRecord>();
        if (string.IsNullOrWhiteSpace(path) || !Path.Exists(path))
        {
            return movedFiles;
        }

        string normalizedTargetExt = extension.TrimStart('.').ToLowerInvariant();

        string[] files = Directory.GetFiles(path);
        foreach (var file in files)
        {
            string fileExt = Path.GetExtension(file).TrimStart('.').ToLowerInvariant();
            if (fileExt == normalizedTargetExt)
            {
                movedFiles.Add(MoveFile(file, destinationFolder, path));
            }
        }
        return movedFiles;
    }
}