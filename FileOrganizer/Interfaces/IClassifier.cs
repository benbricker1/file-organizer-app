using FileOrganizerApp.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace FileOrganizerApp.Interfaces
{
    public interface IClassifier
    {
        Task<ClassificationResult> ClassifyAsync(FileItem file, AppConfig config);
    }
}
