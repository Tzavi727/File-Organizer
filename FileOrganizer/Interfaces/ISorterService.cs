using System.Collections.Generic;
using FileOrganizer.Records;

namespace FileOrganizer.Interfaces;

public interface ISorterService
{
    List<FileRecord> ExecuteOrganization(string path);
    List<FileRecord> ExecuteOrganizationByExtension(string path, string extension, string destination);
}