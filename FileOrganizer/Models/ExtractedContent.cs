using System;
using System.Collections.Generic;
using System.Text;
namespace FileOrganizerApp.Models
{
    public class ExtractedContent
    {
        public bool HasText { get; set; }
        public string ExtractedText { get; set; } = string.Empty;
        public string ExtractionMethod { get; set; } = string.Empty;
    }
}
