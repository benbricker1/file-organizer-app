using System;
using System.Collections.Generic;
using System.Text;
using FileOrganizerApp.Models;

namespace FileOrganizerApp.Interfaces
{
    public interface IContentExtractor
    {
        ExtractedContent Extract(FileItem file);
    }
}
