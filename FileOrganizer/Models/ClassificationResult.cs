using System;
using System.Collections.Generic;
using System.Text;

namespace FileOrganizerApp.Models
{
    public class ClassificationResult
    {
        public string CategoryFolder { get; set; } = string.Empty;
        public string ClassificationMethod { get; set; } = string.Empty; //rule or AI
        public string Reason { get; set; } = string.Empty;
        public string SuggestedFileName { get; set; } = string.Empty;
    }
}
