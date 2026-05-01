using System;
using System.Collections.Generic;
using System.Text;

namespace FileOrganizerApp.Models
{
    public class FileItem
    {
        public string FileName { get; set; } = string.Empty;
        public string FullPath { get; set; } = string.Empty;
        public string Extension { get; set; } = string.Empty;
    }
}
