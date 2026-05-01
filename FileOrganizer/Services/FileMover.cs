using System;
using System.Collections.Generic;
using System.Text;

using FileOrganizerApp.Models;

namespace FileOrganizerApp.Services
{
    public class FileMover
    {
        public string BuildDestinationPath(AppConfig config, ClassificationResult result, FileItem file)
        {
            var targetFolder = Path.Combine(config.DestinationFolder, result.CategoryFolder);
            var finalFileName = string.IsNullOrWhiteSpace(result.SuggestedFileName)
                ? file.FileName
                : result.SuggestedFileName;

            return Path.Combine(targetFolder, finalFileName);
        }

        public void MoveFile(string sourcePath, string destinationPath)
        {
            var folder = Path.GetDirectoryName(destinationPath);

            if (!string.IsNullOrWhiteSpace(folder))
            {
                Directory.CreateDirectory(folder);
            }

            File.Move(sourcePath, destinationPath, true);
        }
    }
}