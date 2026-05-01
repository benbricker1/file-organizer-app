using System;
using System.Collections.Generic;
using System.Text;
using FileOrganizerApp.Models;
namespace FileOrganizerApp.Interfaces
{
    public interface IAiClassifier
    {
        Task<AiClassificationResult> ClassifyAsync(FileItem file, ExtractedContent content, AppConfig config);
    }
}
