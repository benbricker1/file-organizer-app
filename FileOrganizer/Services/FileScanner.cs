using System;
using System.Collections.Generic;
using System.Text;

using FileOrganizerApp.Models;

namespace FileOrganizerApp.Services
{
    public class FileScanner
    {
        public List<FileItem> ScanFolder(string folderPath)
        {
            var files = new List<FileItem>();

            if (!Directory.Exists(folderPath))
            {
                throw new DirectoryNotFoundException($"Source folder not found: {folderPath}");
            }

            foreach (var file in Directory.GetFiles(folderPath)) 
            {
                var fileInfo = new FileInfo(file);

                files.Add(new FileItem
                {
                    FileName = fileInfo.Name,
                    FullPath = fileInfo.FullName,
                    Extension = fileInfo.Extension,
                });
            }

            return files;
        }
    }
}
